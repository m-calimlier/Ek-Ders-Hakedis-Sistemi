using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
using Hakedis.TemelEgitim.Core;
using Hakedis.Ortaogretim.Core;
namespace Hakedis.Tests;
public sealed class OrtaogretimTests : IDisposable
{
    private const ModuleId Module=ModuleId.Ortaogretim;
    private readonly string root=Path.Combine(Path.GetTempPath(),"HakedisTests",Guid.NewGuid().ToString("N"));
    private string Catalog=>Path.Combine(root,"ogretmenler.json");
    private ShellViewModel Setup()
    {
        var s=new ShellViewModel(Catalog);s.RegistrationModule=s.Workspace.Modules.Single(m=>m.Id==Module);
        var e=s.Registration.Editor;e.FullName="Orta Deneme Öğretmeni";e.IdentityNumber="10000000146";e.Iban="TR330006100519786457841326";e.OccupationCode="2341.04";e.School="Örnek Ortaöğretim Okulu";e.StartDate=new(2026,9,1);s.SaveNewTeacher();
        s.Calculation.SelectedModule=s.Calculation.Modules.Single(m=>m.Id==Module);s.Calculation.Year=2026;s.Calculation.Month=9;return s;
    }
    public static IEnumerable<object[]> Inputs()=>new[]{0m,1m,7.5m,7.51m,117m,160m,240m,500m}.SelectMany(h=>new[]{0m,4.25m}.SelectMany(d=>new[]{0m,125.005m}.SelectMany(g=>new[]{0,1,2}.Select(profile=>new object[]{h,d,g,profile}))));
    [Theory][MemberData(nameof(Inputs))]
    public void All_financial_fields_match_basic_education_in_rounding_tax_exemption_and_dyk_cases(decimal hours,decimal dyk,decimal garnishment,int profile)
    {
        var p=TeacherParameters.SourceSeptember2026;
        if(profile==1)p=p with {IncomeExemptBase=0,StampExemptBase=0,DykMultiplier=2.5m};
        if(profile==2)p=p with {Coefficient=1.387871m,Indicator=140,IncomeExemptBase=13500.005m,StampExemptBase=15000.005m};
        var input=new TeacherInput(hours,dyk,garnishment);
        Assert.Equal(new TeacherPayrollModule().Calculate(input,p),PayrollCores.Calculate(Module,input,p));
    }
    [Fact] public void Core_is_registered_under_its_own_contract_assembly_and_rule_versions()
    {
        Assert.Equal(6,PayrollCores.Catalog.Count(m=>m.IsAvailable));Assert.True(PayrollCores.IsAvailable(Module));
        Assert.Contains("Ortaöğretim",PayrollCores.Catalog.Single(m=>m.Id==Module).DisplayName);Assert.DoesNotContain("Henüz",PayrollCores.Catalog.Single(m=>m.Id==Module).DisplayName);
        var core=PayrollCores.Registry.Resolve<OrtaogretimPayrollModule>(Module);Assert.Equal(Module,core.Id);
        Assert.Throws<InvalidOperationException>(()=>PayrollCores.Registry.Resolve<TeacherPayrollModule>(Module));
        Assert.DoesNotContain(typeof(OrtaogretimPayrollModule).Assembly.GetReferencedAssemblies(),a=>a.Name?.EndsWith(".Core")==true);
        Assert.NotEqual(PayrollCores.RuleVersion(ModuleId.TemelEgitim),PayrollCores.RuleVersion(Module));Assert.NotEqual(TeacherCalendar.RuleVersion,OrtaogretimCalendar.RuleVersion);
        var p=OrtaogretimParameters.SourceSeptember2026;Assert.Throws<ArgumentOutOfRangeException>(()=>core.Calculate(new(-1,0,0),p));Assert.Throws<ArgumentOutOfRangeException>(()=>core.Calculate(new(1,0,0),p with {EmployeeRate=2}));
        Assert.Throws<ArgumentOutOfRangeException>(()=>core.Calculate(new(1,-1,0),p));Assert.Throws<ArgumentOutOfRangeException>(()=>core.Calculate(new(1,0,-1),p));
    }
    [Theory][InlineData(2026,9,117,30,16,14)][InlineData(2028,2,60,29,8,21)][InlineData(2026,1,60,31,8,23)]
    public void Calendar_uses_the_same_inclusive_rules_with_its_own_implementation(int year,int month,decimal hours,int days,int premium,int missing)
    {Assert.Equal(new OrtaogretimCalendarResult(days,premium,missing),OrtaogretimCalendar.CalculateMonth(year,month,null,null,hours,0));Assert.Equal(TeacherCalendar.CalculateMonth(year,month,null,null,hours,0),PayrollCores.Calendar(Module,year,month,null,null,hours,0));}
    [Fact] public void Calendar_clips_to_employment_dates_and_rejects_capacity_overflow()
    {
        Assert.Equal(new OrtaogretimCalendarResult(9,8,1),OrtaogretimCalendar.CalculateMonth(2026,11,new(2026,11,2),new(2026,11,10),60,0));
        Assert.Throws<ArgumentException>(()=>OrtaogretimCalendar.CalculateMonth(2026,11,new(2026,11,30),null,8,0));
        Assert.Throws<ArgumentException>(()=>OrtaogretimCalendar.CalculateMonth(2026,11,new(2026,11,10),new(2026,11,2),0,0));
    }
    [Fact] public void Teacher_month_archive_and_personal_payroll_stay_in_ortaogretim_after_restart()
    {
        var s=Setup();s.Calculation.Rows.Single().DayHours="117";Assert.Equal(22193.93m,s.Calculation.Rows.Single().Result!.Net);s.Calculation.CreatePayment();
        var record=s.Outputs.Records.Single();Assert.Equal(Module,record.Document.ModuleId);Assert.Equal(PayrollCores.RuleVersion(Module),record.Document.RuleVersion);Assert.Equal(OrtaogretimCalendar.RuleVersion,record.Document.Data.SgkRuleVersion);
        var monthly=new MonthlyPayrollStore(root);Assert.Empty(monthly.Read(ModuleId.TemelEgitim,2026,9).Entries);Assert.Equal(117,monthly.Read(Module,2026,9).Entries.Single().DayHours);Assert.Empty(new TeacherDirectory(Catalog).Read());
        var reopened=new ShellViewModel(Catalog);Assert.Equal(Module,reopened.Calculation.SelectedModule.Id);Assert.Equal(22193.93m,reopened.Calculation.Rows.Single().Result!.Net);
        reopened.Personal.SelectedModule=reopened.Personal.Modules.Single(m=>m.Id==Module);reopened.Personal.Year=2026;reopened.Personal.Month=9;reopened.Personal.SelectedTeacher=reopened.Personal.Teachers.Single();Assert.Equal(record.Path,reopened.Personal.ReadSelection().Path);
        var before=File.ReadAllBytes(record.Path);reopened.CommonConstants.ToggleSave();reopened.CommonConstants.Editor.Coefficient="2";reopened.CommonConstants.ToggleSave();Assert.Equal(before,File.ReadAllBytes(record.Path));
        reopened.ClearCurrentWork();reopened.Outputs.Selected=reopened.Outputs.Records.Single();reopened.BeginArchiveEdit();Assert.Equal(Module,reopened.Calculation.SelectedModule.Id);reopened.Calculation.Rows.Single().DayHours="120";Assert.True(reopened.SaveArchiveEdit(true));Assert.Equal(Module,reopened.Outputs.Records.Single().Document.ModuleId);
    }
    [Fact] public void Sgk_and_bank_profiles_are_separate_from_basic_education_and_xml_is_valid()
    {
        var s=Setup();s.Calculation.Rows.Single().DayHours="117";s.Calculation.CreatePayment();
        var sgk=new SgkXmlStore(root);var basic=new SgkWorkplace("12345678901234567890120000","TEMEL KURUM","TEST ADRES","13","00000","A","07");
        sgk.Save(ModuleId.TemelEgitim,new(basic,[]));Assert.Empty(sgk.Read(Module).Workplace.RegistrationNumber);
        var own=basic with {Title="ORTA KURUM",RegistrationNumber="22345678901234567890120000"};sgk.Save(Module,new(own,[]));Assert.Equal(basic,sgk.Read(ModuleId.TemelEgitim).Workplace);
        var editor=new SgkXmlEditor(s.Outputs.Records.Single(),sgk.Read(Module)){Confirmed=true};var xml=editor.Build();SgkXmlBuilder.Validate(xml);Assert.Contains("ORTA KURUM",System.Text.Encoding.UTF8.GetString(xml));
        var bank=new BankSettingsStore(root);bank.Save(ModuleId.TemelEgitim,new("12345678","782","TR330006100519786457841326"));Assert.Empty(bank.Read(Module).CustomerNumber);
        bank.Save(Module,new("87654321","783","TR330006100519786457841326"));Assert.Equal("12345678",bank.Read(ModuleId.TemelEgitim).CustomerNumber);Assert.Equal("87654321",new BankSettingsStore(root).Read(Module).CustomerNumber);
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
