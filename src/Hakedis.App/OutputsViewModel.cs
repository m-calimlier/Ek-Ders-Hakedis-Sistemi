using System.Collections.ObjectModel;
using System.ComponentModel;
using Hakedis.Contracts;
using Hakedis.Storage;

namespace Hakedis.App;

public sealed class ReportDetailsEditor : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private bool useArrangingOfficer;
    public bool UseArrangingOfficer {get=>useArrangingOfficer;set{useArrangingOfficer=value;PropertyChanged?.Invoke(this,new(nameof(UseArrangingOfficer)));PropertyChanged?.Invoke(this,new(nameof(UseAuthorizingOfficer)));}}
    public bool UseAuthorizingOfficer=>!UseArrangingOfficer;
    public string ArrangingBy {get;set;}="";
    public string ArrangingTitle {get;set;}="";
    public string Institution {get;set;}="";
    public string Bank {get;set;}="";
    public string PreparedBy {get;set;}="";
    public string PreparedTitle {get;set;}="Şube Müdürü";
    public string AuthorizedBy {get;set;}="";
    public string AuthorizedTitle {get;set;}="İlçe Milli Eğitim Müdürü";
    public string Treasurer {get;set;}="";
    public string SickLeaveStatement {get;set;}="Hastalık izni kullanan personel yoktur";
    public ReportDetails Read()=>new(Institution.Trim(),Bank.Trim(),PreparedBy.Trim(),PreparedTitle.Trim(),AuthorizedBy.Trim(),AuthorizedTitle.Trim(),Treasurer.Trim(),SickLeaveStatement.Trim(),UseArrangingOfficer,ArrangingBy.Trim(),ArrangingTitle.Trim());
    public static ReportDetailsEditor From(ReportDetails d)=>new(){UseArrangingOfficer=d.UseArrangingOfficer,ArrangingBy=d.ArrangingBy,ArrangingTitle=d.ArrangingTitle,Institution=d.Institution,Bank=d.Bank,PreparedBy=d.PreparedBy,PreparedTitle=d.PreparedTitle,AuthorizedBy=d.AuthorizedBy,AuthorizedTitle=d.AuthorizedTitle,Treasurer=d.Treasurer,SickLeaveStatement=d.SickLeaveStatement};
}

public sealed record PeriodFilterOption(int Value,string Name);
public sealed record OutputModuleOption(ModuleId? Id,string Name);

public sealed class OutputsViewModel : INotifyPropertyChanged
{
    public string DataRoot {get;}
    public IReadOnlyList<OutputModuleOption> Modules {get;}=new[]{new OutputModuleOption(null,"Tüm modüller")}.Concat(PayrollCores.Catalog.Select(m=>new OutputModuleOption(m.Id,m.Name))).ToArray();
    private OutputModuleOption? module;
    public OutputModuleOption SelectedModule {get=>module??Modules[0];set{if(value is null || !Modules.Contains(value) || value==SelectedModule)return;module=value;Reload();}}

    public IReadOnlyList<PeriodFilterOption> Months {get;}=new[]{new PeriodFilterOption(0,"Tümü")}.Concat(Enumerable.Range(1,12).Select(m=>new PeriodFilterOption(m,System.Globalization.CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(m)))).ToArray();
    public IReadOnlyList<PeriodFilterOption> Years {get;}=new[]{new PeriodFilterOption(0,"Tümü")}.Concat(Enumerable.Range(1900,201).Reverse().Select(y=>new PeriodFilterOption(y,y.ToString()))).ToArray();
    private int filterMonth,filterYear;
    public int FilterMonth {get=>filterMonth;set{if(value==filterMonth || value<0 || value>12)return;filterMonth=value;Reload();}}
    public int FilterYear {get=>filterYear;set{if(value==filterYear || value!=0 && (value<1900 || value>2100))return;filterYear=value;Reload();}}
    private readonly PaymentArchiveStore store;
    private readonly ReportDetailsStore detailsStore;
    private ReportDetails savedDetails;
    private ArchivedPayment? selected;
    public ObservableCollection<ArchivedPayment> Records {get;}=[];
    public ArchivedPayment? Selected {get=>selected;set{selected=value;Notify();}}
    public bool HasSelection=>Selected is not null;
    public ReportDetailsEditor Details {get;}
    public bool HasDetailsChanges=>Details.Read()!=savedDetails;
    public string Status {get;private set;}="";
    public IReadOnlyList<string> LoadErrors {get;private set;}=[];
    public string DetailsStatus {get;private set;}="";
    public event PropertyChangedEventHandler? PropertyChanged;
    public OutputsViewModel(string root)
    {DataRoot=System.IO.Path.GetFullPath(root);store=new(root);detailsStore=new(root);savedDetails=detailsStore.Read();Details=ReportDetailsEditor.From(savedDetails);Reload();}
    public void SaveDetails(){var details=Details.Read();detailsStore.Save(details);savedDetails=details;DetailsStatus="Belge bilgileri kaydedildi. Bundan sonra oluşturulacak hakedişlere bu bilgiler eklenir.";Notify();}
    public void Reload()
    {
        var path=Selected?.Path;Records.Clear();selected=null;
        var available=store.ReadAvailable(out var errors);
        foreach(var record in available.Where(r=>(SelectedModule.Id is null || r.Document.ModuleId==SelectedModule.Id) && (FilterMonth==0 || r.Document.Data.Month==FilterMonth) && (FilterYear==0 || r.Document.Data.Year==FilterYear)))Records.Add(record);
        LoadErrors=errors;
        selected=path is null?Records.FirstOrDefault():Records.FirstOrDefault(r=>string.Equals(r.Path,path,StringComparison.OrdinalIgnoreCase));
        Status=$"{Records.Count} kayıtlı hakediş. "+(LoadErrors.Count>0?$"{LoadErrors.Count} dosya okunamadı; kaynak dosyalar korundu. ":"")+"PDF veya Yazdır için kayıt seçin.";
        Notify();
    }
    public ArchivedPayment ReadSelected()
    {
        var current=store.Read(Selected?.Path??throw new InvalidOperationException("Önce kayıtlı hakediş seçin."));
        if(current.Version!=Selected!.Version)throw new InvalidOperationException("Kayıt değişmiş. Listeyi yenileyin.");return current;
    }
    public bool DeleteSelected(bool confirmed)
    {
        if(!confirmed)return false;
        var record=ReadSelected();if(!store.Delete(record,true))return false;
        Reload();ShowStatus($"{record.Module} · {record.Period} hakedişi silindi.");return true;
    }
    public void ShowStatus(string message){Status=message;Notify();}
    private void Notify(){foreach(var name in new[]{nameof(FilterMonth),nameof(FilterYear),nameof(SelectedModule),nameof(DetailsStatus),nameof(Selected),nameof(HasSelection),nameof(Status),nameof(LoadErrors)})PropertyChanged?.Invoke(this,new(name));}
}
