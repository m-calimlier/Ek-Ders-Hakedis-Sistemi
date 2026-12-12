using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
namespace Hakedis.Tests;
public sealed class NewWorkflowTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"HakedisTests",Guid.NewGuid().ToString("N"));
    private string Catalog=>Path.Combine(root,"ogretmenler.json");
    private TeacherRecord Teacher(string name="Örnek Öğretmen",ModuleId module=ModuleId.TemelEgitim)=>new(Guid.NewGuid(),name,"","TR330006100519786457841326","Eski Okul","2341.04",new DateTime(2026,9,1),new DateTime(2026,12,1),module);
    [Fact] public void Signature_default_is_unchecked_and_saved_choice_survives_reload()
    {var vm=new OutputsViewModel(root);Assert.False(vm.Details.UseArrangingOfficer);Assert.True(vm.Details.UseAuthorizingOfficer);vm.Details.UseArrangingOfficer=true;vm.SaveDetails();Assert.True(new OutputsViewModel(root).Details.UseArrangingOfficer);}
    [Fact] public void Reactivation_keeps_old_period_and_uses_new_school_module_dates()
    {
        var t=Teacher();var directory=new TeacherDirectory(Catalog);directory.Save(t);directory.Reactivate(t,ModuleId.DinOgretimi,"Yeni Okul",new DateTime(2027,9,3));
        Assert.Equal("Eski Okul",new TeacherDirectory(Catalog).ReadForPeriod(2026,10).Single().School);
        var current=new TeacherDirectory(Catalog,ModuleId.DinOgretimi).ReadForPeriod(2027,9).Single();Assert.Equal(t.Id,current.Id);Assert.Equal("Yeni Okul",current.School);Assert.Equal(new DateTime(2027,9,3),current.StartDate);
        Assert.Empty(new TeacherDirectory(Catalog).ReadForPeriod(2027,9));Assert.Empty(new TeacherDirectory(Catalog,ModuleId.DinOgretimi).ReadForPeriod(2026,10));Assert.Single(new TeacherPoolStore(root).History());
    }
    [Fact] public void Active_or_overlapping_employment_cannot_be_reactivated()
    {
        var t=Teacher() with {EndDate=null};var d=new TeacherDirectory(Catalog);d.Save(t);
        Assert.Throws<InvalidOperationException>(()=>d.Reactivate(t,ModuleId.DinOgretimi,"Yeni Okul",new DateTime(2027,9,1)));Assert.Equal(t,d.Read().Single());
        Assert.Throws<ArgumentException>(()=>d.Reactivate(t,ModuleId.DinOgretimi,"",new DateTime(2027,9,1)));
    }
    [Fact] public void Deleting_a_teacher_keeps_the_pool_record()
    {var t=Teacher();var d=new TeacherDirectory(Catalog);d.Save(t);d.Delete(t.Id);Assert.Empty(d.Read());Assert.Equal(t,new TeacherPoolStore(root).Read(Catalog).Single());}
    [Fact] public void Teacher_filters_support_all_modules_and_start_end_boundaries()
    {
        var a=Teacher();var b=Teacher("Kasım Öğretmeni",ModuleId.DinOgretimi) with {StartDate=new DateTime(2026,11,2)};new TeacherDirectory(Catalog).Save(a);new TeacherDirectory(Catalog,ModuleId.DinOgretimi).Save(b);
        var vm=new TeacherListViewModel(Catalog);vm.FilterModule=vm.FilterModules.Single(m=>m.Id is null);vm.FilterYear=2026;vm.FilterMonth=10;Assert.Equal(a.Id,vm.Records.Single().Id);
        vm.FilterMonth=11;Assert.Equal(2,vm.Records.Count);vm.FilterModule=vm.FilterModules.Single(m=>m.Id==ModuleId.DinOgretimi);Assert.Equal(b.Id,vm.Records.Single().Id);vm.FilterYear=2025;Assert.Empty(vm.Records);
        vm.FilterYear=0;vm.FilterMonth=0;Assert.Single(vm.Records);Assert.Contains(vm.Months,m=>m.Value==0);Assert.Contains(vm.Years,y=>y.Value==0);
    }
    [Fact] public void Confirmed_replacement_updates_the_single_active_payroll_and_checks_stale_version()
    {
        var t=Teacher();new TeacherDirectory(Catalog).Save(t);var shell=new ShellViewModel(Catalog);shell.Calculation.Year=2026;shell.Calculation.Month=10;shell.Calculation.Rows.Single().DayHours="40";shell.Calculation.CreatePayment();
        var archive=new PaymentArchiveStore(root).ReadAll().Single();var net=archive.Net;shell.Calculation.Rows.Single().DayHours="60";var preview=shell.Calculation.PreviewPayment();Assert.True(preview.Rows.Single().Result.Net>net);
        Assert.Throws<InvalidOperationException>(shell.Calculation.CreatePayment);Assert.Equal(net,new PaymentArchiveStore(root).ReadAll().Single().Net);
        shell.Calculation.CreatePayment(archive);var current=new PaymentArchiveStore(root).ReadAll().Single();Assert.True(current.Net>net);Assert.Equal(archive.Path,current.Path);Assert.NotEqual(archive.Version,current.Version);
        Assert.Throws<InvalidOperationException>(()=>shell.Calculation.CreatePayment(archive));
        var outputs=new OutputsViewModel(root);outputs.FilterMonth=11;Assert.Empty(outputs.Records);outputs.FilterMonth=10;outputs.FilterYear=2026;Assert.Single(outputs.Records);outputs.FilterYear=2025;Assert.Empty(outputs.Records);
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
