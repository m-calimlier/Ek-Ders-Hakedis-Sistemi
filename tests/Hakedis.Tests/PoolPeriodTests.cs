using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
namespace Hakedis.Tests;
public sealed class PoolPeriodTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"HakedisTests",Guid.NewGuid().ToString("N"));
    private string Catalog=>Path.Combine(root,"ogretmenler.json");
    private TeacherRecord Add(string name,ModuleId module,DateTime? end,string identity="")
    {var t=new TeacherRecord(Guid.NewGuid(),name,identity,"","Okul","2341.04",new DateTime(2026,9,1),end,module);new TeacherDirectory(Catalog,module).Save(t);return t;}
    [Fact] public void Teacher_stays_until_exit_month_ends_and_then_moves_to_pool_without_losing_history()
    {
        var date=new DateTime(2026,11,30);var ended=Add("Ayrılan Öğretmen",ModuleId.TemelEgitim,new DateTime(2026,11,4));var ongoing=Add("Devam Eden",ModuleId.TemelEgitim,null);
        var list=new TeacherListViewModel(Catalog,today:()=>date);Assert.Equal(2,list.Records.Count);Assert.Empty(new TeacherPoolViewModel(Catalog,()=>date).Records);
        date=new DateTime(2026,12,1);list.RefreshIfMonthChanged();Assert.Equal(ongoing.Id,list.Records.Single().Id);Assert.Equal(ended.Id,new TeacherPoolViewModel(Catalog,()=>date).Records.Single().Id);
        Assert.Equal(2,new TeacherDirectory(Catalog).ReadForPeriod(2026,11).Count);Assert.Single(new TeacherDirectory(Catalog).ReadForPeriod(2026,12));
        list.FilterYear=2026;list.FilterMonth=11;Assert.Equal(2,list.Records.Count);list.Reload();Assert.Single(new TeacherPoolStore(root).History());
    }
    [Fact] public void Pool_combines_module_year_identity_and_name_filters_with_all_options()
    {
        var a=Add("Ayşe Demir",ModuleId.TemelEgitim,new DateTime(2026,10,31),"10000000146");Add("Ali Kaya",ModuleId.DinOgretimi,new DateTime(2026,11,30),"10000000224");Add("Aktif Öğretmen",ModuleId.TemelEgitim,null,"10000000302");
        var pool=new TeacherPoolViewModel(Catalog,()=>new DateTime(2026,12,1));Assert.Equal(2,pool.Records.Count);
        pool.FilterModule=pool.FilterModules.Single(m=>m.Id==ModuleId.TemelEgitim);pool.FilterYear=2026;pool.IdentityFilter="00146";Assert.Equal(a.Id,pool.Records.Single().Id);
        pool.FilterYear=2025;Assert.Empty(pool.Records);pool.FilterYear=0;pool.FilterModule=pool.FilterModules.Single(m=>m.Id is null);pool.IdentityFilter="";Assert.Equal(2,pool.Records.Count);pool.Search="Ayşe";Assert.Equal(a.Id,pool.Records.Single().Id);
    }
    [Fact] public void Repeated_archiving_does_not_duplicate_assignment_history_records()
    {
        var t=Add("Görev Geçmişli",ModuleId.TemelEgitim,new DateTime(2026,11,30));var updated=t with {Assignments=new(ModuleId.TemelEgitim,t.School,[new(new DateTime(2026,10,1),ModuleId.TemelEgitim,t.School,ModuleId.TemelEgitim,"Yeni Okul")],[])};
        new TeacherDirectory(Catalog).UpdateBatch([t],[updated]);var pool=new TeacherPoolStore(root);pool.ArchiveCompleted(Catalog,new DateTime(2026,12,1));pool.ArchiveCompleted(Catalog,new DateTime(2026,12,2));Assert.Single(pool.History());
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
