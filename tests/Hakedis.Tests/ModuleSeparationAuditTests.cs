using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
using Hakedis.TemelEgitim.Core;
namespace Hakedis.Tests;
public sealed class ModuleSeparationAuditTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"HakedisTests",Guid.NewGuid().ToString("N"));
    private string Catalog=>Path.Combine(root,"ogretmenler.json");
    public static IEnumerable<object[]> Pairs()=>PayrollCores.Catalog.Where(m=>m.IsAvailable).SelectMany(a=>PayrollCores.Catalog.Where(b=>b.IsAvailable && b.Id!=a.Id).Select(b=>new object[]{a.Id,b.Id}));
    [Theory][MemberData(nameof(Pairs))]
    public void Every_ordered_module_pair_moves_only_the_selected_person_and_recalculates_with_destination_rates(ModuleId source,ModuleId destination)
    {
        var person=new TeacherRecord(Guid.NewGuid(),"Aktarılan Öğretmen","10000000146","TR330006100519786457841326","Okul","2341.04",new DateTime(2026,9,1),null,source);
        var sourceDirectory=new TeacherDirectory(Catalog,source);sourceDirectory.Save(person);
        var other=person with {Id=Guid.NewGuid(),FullName="Korunan Öğretmen",IdentityNumber="10000000224",ModuleId=destination};new TeacherDirectory(Catalog,destination).Save(other);
        var store=new MonthlyPayrollStore(root);var input=new MonthlyInput(person.Id,60,2,25);
        store.Save(source,new(2026,10,PeriodValues.ForModule(source),[input]));
        store.Save(destination,new(2026,10,PeriodValues.ForModule(destination),[new(other.Id,12,0,0)]));
        sourceDirectory.MoveModule(person,person with {ModuleId=destination},true);
        Assert.Empty(sourceDirectory.Read());Assert.Equal(2,new TeacherDirectory(Catalog,destination).Read().Count);
        Assert.Empty(store.Read(source,2026,10).Entries);var target=store.Read(destination,2026,10);Assert.Equal(input,target.Entries.Single(e=>e.TeacherId==person.Id));Assert.Equal(12,target.Entries.Single(e=>e.TeacherId==other.Id).DayHours);
        var p=target.Constants;Assert.Equal(PeriodValues.ForModule(destination).EmployeeRate,p.EmployeeRate);
        var result=PayrollCores.Calculate(destination,new(input.DayHours,input.DykHours,input.Garnishment),new(p.Coefficient,p.Indicator,p.DykMultiplier,p.EmployeeRate,p.EmployerRate,p.IncomeRate,p.StampRate,p.IncomeExemption,p.StampExemption));
        Assert.True(result.Net>0);Assert.Equal(result.Accrual-result.Deductions,result.Net);
        foreach(var untouched in PayrollCores.Catalog.Where(m=>m.IsAvailable && m.Id!=source && m.Id!=destination))Assert.Empty(store.Read(untouched.Id,2026,10).Entries);
    }
    [Theory][MemberData(nameof(Pairs))]
    public void Every_dated_module_transition_preserves_previous_period_and_locks_the_paid_month(ModuleId source,ModuleId destination)
    {
        var person=new TeacherRecord(Guid.NewGuid(),"Görev Geçişi Öğretmeni","10000000146","TR330006100519786457841326","Eski Okul","2341.04",new DateTime(2026,9,1),null,source,
            new(source,"Eski Okul",[new(new DateTime(2026,11,15),source,"Eski Okul",destination,"Yeni Okul")],[]));
        new TeacherDirectory(Catalog,source).Save(person);var store=new MonthlyPayrollStore(root);
        store.Save(source,new(2026,11,PeriodValues.ForModule(source),[new(person.Id,60,0,0)]));
        store.Save(destination,new(2026,11,PeriodValues.ForModule(destination),[new(person.Id,40,0,0)]));
        new BillingChoiceStore(Catalog).Save(person,2026,11,destination,new(person.Id,100,0,0),PeriodValues.ForModule(destination));
        Assert.Single(new TeacherDirectory(Catalog,source).ReadForPeriod(2026,10));Assert.Empty(new TeacherDirectory(Catalog,destination).ReadForPeriod(2026,10));
        Assert.Empty(new TeacherDirectory(Catalog,source).ReadForPeriod(2026,11));Assert.Single(new TeacherDirectory(Catalog,destination).ReadForPeriod(2026,11));
        Assert.Single(new TeacherDirectory(Catalog).ReadCanonical());Assert.Equal(100,store.Read(destination,2026,11).Entries.Single().DayHours);
        var workspace=new PeriodWorkspace(Catalog);workspace.SelectedModule=workspace.Modules.Single(m=>m.Id==destination);workspace.Year=2026;workspace.Month=11;workspace.CreatePayment();
        var record=new PaymentArchiveStore(root).ReadAll().Single();var before=File.ReadAllBytes(record.Path);
        var current=new TeacherDirectory(Catalog,source).Read().Single();
        Assert.Throws<InvalidOperationException>(()=>new BillingChoiceStore(Catalog).Save(current,2026,11,source,new(person.Id,100,0,0),PeriodValues.ForModule(source)));
        Assert.Equal(before,File.ReadAllBytes(record.Path));Assert.Equal(destination,record.Document.ModuleId);
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
