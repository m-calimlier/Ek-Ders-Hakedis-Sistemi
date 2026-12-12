using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
namespace Hakedis.Tests;
public sealed class RemainingAuditTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"HakedisTests",Guid.NewGuid().ToString("N"));
    private string Catalog=>Path.Combine(root,"ogretmenler.json");
    private TeacherRecord Add(string name="Örnek Öğretmen")
    {var t=new TeacherRecord(Guid.NewGuid(),name,"","","Okul","2341.04",null,null);new TeacherDirectory(Catalog).Save(t);return t;}
    [Fact] public void Teacher_drafts_survive_person_and_module_selection()
    {
        var a=Add();var b=Add("Diğer Öğretmen");var vm=new TeacherListViewModel(Catalog);
        vm.Selected=vm.Records.Single(t=>t.Id==a.Id);vm.Editor.School="Yeni Okul";
        vm.Selected=vm.Records.Single(t=>t.Id==b.Id);vm.SwitchModule(ModuleId.DinOgretimi);vm.SwitchModule(ModuleId.TemelEgitim);
        vm.Selected=vm.Records.Single(t=>t.Id==a.Id);Assert.Equal("Yeni Okul",vm.Editor.School);Assert.True(vm.HasChanges);
        vm.Save();Assert.False(vm.HasPendingDrafts);Assert.Equal("Yeni Okul",new TeacherDirectory(Catalog).Read().Single(t=>t.Id==a.Id).School);
    }
    [Fact] public void Restored_draft_cannot_overwrite_an_external_teacher_update()
    {
        var t=Add();var vm=new TeacherListViewModel(Catalog);vm.Selected=vm.Records.Single();vm.Editor.School="Taslak Okul";
        vm.Selected=null;new TeacherDirectory(Catalog).UpdateBatch([t],[t with {School="Başka Ekrandaki Okul"}]);vm.Reload();vm.Selected=vm.Records.Single();
        Assert.Equal("Taslak Okul",vm.Editor.School);Assert.Throws<InvalidOperationException>(vm.Save);
        Assert.Equal("Başka Ekrandaki Okul",new TeacherDirectory(Catalog).Read().Single().School);
    }
    [Fact] public void Module_correction_moves_multiple_months_without_overwriting_other_people()
    {
        var t=Add();var store=new MonthlyPayrollStore(root);var other=Guid.NewGuid();
        foreach(var month in new[]{10,11})
        {store.Save(ModuleId.TemelEgitim,new(2026,month,PeriodValues.Source,[new(t.Id,40,2,5)]));
         store.Save(ModuleId.DinOgretimi,new(2026,month,PeriodValues.Source,[new(other,8,0,0)]));}
        new TeacherDirectory(Catalog).MoveModule(t,t with {ModuleId=ModuleId.DinOgretimi},true);
        Assert.Empty(new TeacherDirectory(Catalog).Read());Assert.Single(new TeacherDirectory(Catalog,ModuleId.DinOgretimi).Read());
        foreach(var month in new[]{10,11})
        {Assert.Empty(store.Read(ModuleId.TemelEgitim,2026,month).Entries);var entries=store.Read(ModuleId.DinOgretimi,2026,month).Entries;
         Assert.Equal(2,entries.Length);Assert.Equal(new MonthlyInput(t.Id,40,2,5),entries.Single(e=>e.TeacherId==t.Id));}
    }
    [Fact] public void Destination_collision_rolls_back_catalog_and_all_months()
    {
        var t=Add();var store=new MonthlyPayrollStore(root);
        foreach(var month in new[]{10,11})store.Save(ModuleId.TemelEgitim,new(2026,month,PeriodValues.Source,[new(t.Id,40,0,0)]));
        store.Save(ModuleId.DinOgretimi,new(2026,11,PeriodValues.Source,[new(t.Id,8,0,0)]));
        var before=File.ReadAllBytes(Catalog);
        Assert.Throws<InvalidOperationException>(()=>new TeacherDirectory(Catalog).MoveModule(t,t with {ModuleId=ModuleId.DinOgretimi},true));
        Assert.Equal(before,File.ReadAllBytes(Catalog));Assert.Equal(40,store.Read(ModuleId.TemelEgitim,2026,10).Entries.Single().DayHours);
        Assert.Empty(store.Read(ModuleId.DinOgretimi,2026,10).Entries);
    }
    [Fact] public void Alternate_signatures_roundtrip_and_restore_standard_roles()
    {
        Directory.CreateDirectory(root);var editor=new ReportDetailsEditor{PreparedBy="Gerçekleştiren",AuthorizedBy="Yetkili",ArrangingBy="Düzenleyen",UseArrangingOfficer=true};
        Assert.False(editor.UseAuthorizingOfficer);var store=new ReportDetailsStore(root);store.Save(editor.Read());var saved=store.Read();
        Assert.Equal("Düzenleyen Görevli",saved.Signatures()[0].Item1);Assert.Equal("Gerçekleştirme Görevlisi",saved.Signatures()[1].Item1);
        var restored=ReportDetailsEditor.From(saved);restored.UseArrangingOfficer=false;Assert.True(restored.UseAuthorizingOfficer);
        Assert.Equal("Yetkili",restored.Read().Signatures()[1].Item2);
    }
    [Fact] public void Archived_month_stays_in_source_while_unarchived_hours_move()
    {
        var t=Add();var shell=new ShellViewModel(Catalog);shell.Calculation.Year=2026;shell.Calculation.Month=10;
        shell.Calculation.Rows.Single().Iban="TR330006100519786457841326";shell.Calculation.Rows.Single().DayHours="40";
        shell.Calculation.SaveHybridChanges();shell.Calculation.CreatePayment();var original=new PaymentArchiveStore(root).ReadAll().Single();var frozen=File.ReadAllBytes(original.Path);
        var current=new TeacherDirectory(Catalog).Read().Single();var store=new MonthlyPayrollStore(root);
        store.Save(ModuleId.TemelEgitim,new(2026,11,PeriodValues.Source,[new(t.Id,60,0,0)]));
        new TeacherDirectory(Catalog).MoveModule(current,current with {ModuleId=ModuleId.DinOgretimi},true);
        Assert.Equal(frozen,File.ReadAllBytes(original.Path));Assert.Equal(40,store.Read(ModuleId.TemelEgitim,2026,10).Entries.Single().DayHours);
        Assert.Empty(store.Read(ModuleId.DinOgretimi,2026,10).Entries);Assert.Equal(60,store.Read(ModuleId.DinOgretimi,2026,11).Entries.Single().DayHours);
    }
    [Theory][InlineData(false)][InlineData(true)] public void Multi_file_module_journal_recovers_both_directions(bool rollback)
    {
        Add();var before=File.ReadAllBytes(Catalog);var after=before.Concat(new byte[]{32}).ToArray();var store=new MonthlyPayrollStore(root);
        var files=new[]{new PayrollEditStore.FileChange(Catalog,before,after)}.Concat(new[]{10,11}.SelectMany(m=>new[]{ModuleId.TemelEgitim,ModuleId.DinOgretimi}.Select(module=>new PayrollEditStore.FileChange(store.FilePath(module,2026,m),null,[123,125])))).ToArray();
        File.WriteAllBytes(Catalog,after);File.WriteAllText(Path.Combine(root,"hibrit-islem.json"),System.Text.Json.JsonSerializer.Serialize(new PayrollEditStore.BatchJournal(rollback,files)));
        new PayrollEditStore(Catalog).Recover();Assert.Equal(rollback?before:after,File.ReadAllBytes(Catalog));
        foreach(var f in files.Skip(1))Assert.Equal(!rollback,File.Exists(f.Path));
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
