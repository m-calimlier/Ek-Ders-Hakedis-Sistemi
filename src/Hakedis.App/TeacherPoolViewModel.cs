using System.Collections.ObjectModel;
using System.ComponentModel;
using Hakedis.Contracts;
using Hakedis.Storage;
namespace Hakedis.App;
public sealed class TeacherPoolViewModel : INotifyPropertyChanged
{
    private readonly string catalog,root;
    private readonly Func<DateTime> today;
    public IReadOnlyList<OutputModuleOption> FilterModules {get;}=new[]{new OutputModuleOption(null,"Tümü")}.Concat(PayrollCores.Catalog.Select(m=>new OutputModuleOption(m.Id,m.DisplayName))).ToArray();
    private OutputModuleOption? filterModule;
    public OutputModuleOption FilterModule {get=>filterModule??FilterModules[0];set{if(value is null || value==FilterModule)return;filterModule=value;Reload();}}
    public IReadOnlyList<PeriodFilterOption> Years {get;}=new[]{new PeriodFilterOption(0,"Tümü")}.Concat(Enumerable.Range(1900,201).Reverse().Select(y=>new PeriodFilterOption(y,y.ToString()))).ToArray();
    private int filterYear;
    public int FilterYear {get=>filterYear;set{if(value==filterYear || value!=0 && (value<1900 || value>2100))return;filterYear=value;Reload();}}
    private string identityFilter="";
    public string IdentityFilter {get=>identityFilter;set{identityFilter=(value??"").Trim();Reload();}}

    public TeacherPoolViewModel(string catalog,Func<DateTime>? today=null){this.today=today??(()=>DateTime.Today);this.catalog=catalog;root=System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(catalog))!;try{Reload();}catch(Exception ex) when(ex is System.IO.IOException or UnauthorizedAccessException or ArgumentException){Status="Havuz okunamadı: "+ex.Message;}}
    public ObservableCollection<TeacherRecord> Records {get;}=[];
    public IReadOnlyList<ModuleDescriptor> Modules {get;}=PayrollCores.Catalog.Where(m=>m.IsAvailable).ToArray();
    private TeacherRecord? selected;
    public TeacherRecord? Selected {get=>selected;set{selected=value;Destination=null;School="";StartDate=null;Notify();}}
    public ModuleDescriptor? Destination {get;set;}
    public string School {get;set;}="";
    public DateTime? StartDate {get;set;}
    private string search="";
    public string Search {get=>search;set{search=value;Reload();}}
    public string Status {get;private set;}="Modül, okul ve yeni işe giriş tarihini açıkça belirtin. Önceki aylık saatler yeni göreve taşınmaz.";
    public TeacherRecord Activate()
    {
        if(Selected is null || Destination is null || StartDate is null)throw new ArgumentException("Öğretmeni, yeni modülü ve işe giriş tarihini seçin.");
        var saved=new TeacherDirectory(catalog,Selected.ModuleId).Reactivate(Selected,Destination.Id,School,StartDate.Value);
        Status=$"{saved.FullName}, {Destination.DisplayName} / {saved.School} görevine {saved.StartDate:dd.MM.yyyy} tarihinde alındı. Önceki görev ve bordrolar korundu.";Reload();return saved;
    }
    public void Reload()
    {
        var store=new TeacherPoolStore(root);var date=today();store.ArchiveCompleted(catalog,date);
        var current=new TeacherDirectory(catalog).ReadCanonical();
        bool CurrentCycle(TeacherRecord t)=>current.Any(c=>c.Id==t.Id && c.StartDate==t.StartDate && c.ModuleId==t.ModuleId);
        var filtered=store.Read(catalog).Where(t=>TeacherPoolStore.IsPast(t,date) || !CurrentCycle(t))
            .Where(t=>FilterModule.Id is null || t.ModuleId==FilterModule.Id)
            .Where(t=>FilterYear==0 || (t.StartDate.HasValue || t.EndDate.HasValue) && (t.StartDate?.Year??1900)<=FilterYear && (t.EndDate?.Year??2100)>=FilterYear)
            .Where(t=>identityFilter.Length==0 || t.IdentityNumber.Contains(identityFilter,StringComparison.Ordinal))
            .Where(t=>search.Length==0 || t.FullName.Contains(search,StringComparison.CurrentCultureIgnoreCase) || t.IdentityNumber.Contains(search));
        var rows=filtered.ToArray();Records.Clear();foreach(var teacher in rows)Records.Add(teacher);selected=null;Notify();
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(){foreach(var name in new[]{nameof(FilterModule),nameof(FilterYear),nameof(Selected),nameof(Destination),nameof(School),nameof(StartDate),nameof(Status)})PropertyChanged?.Invoke(this,new(name));}
}
