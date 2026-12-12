using System.Collections.ObjectModel;
using System.ComponentModel;
using Hakedis.Contracts;
using Hakedis.Storage;

namespace Hakedis.App;

public sealed class TeacherEditor : INotifyPropertyChanged
{
    private TeacherAssignmentHistory? savedHistory;
    private string originalSchool="";
    private ModuleId originalModule;
    private bool special;
    private int editTransfer=-1;
    public event PropertyChangedEventHandler? PropertyChanged;
    public bool HasSchoolTransfer {get=>special;set{special=value;NotifyTransfer();}}
    public string TransferSchool {get;set;}="";
    public DateTime? TransferDate {get;set;}
    public ModuleId? TransferModule {get;set;}
    public IReadOnlyList<ModuleDescriptor> TransferModules=>PayrollCores.Catalog.Where(m=>m.IsAvailable).ToArray();
    public bool HasAssignmentHistory=>savedHistory is not null;
    public string HistoryText=>savedHistory is null?"":string.Join(Environment.NewLine,savedHistory.Transfers.Select(t=>
        $"Yeni okulda başlama: {t.Date:dd.MM.yyyy} · {Name(t.FromModule)} / {t.FromSchool} → {Name(t.ToModule)} / {t.ToSchool}"));
    public string TransferModeText=>editTransfer<0?"Yeni okul/modül değişikliği":"Son okul/modül değişikliğini düzenle";
    public System.Windows.Input.ICommand EditLastTransferCommand=>new EditorAction(EditLastTransfer);
    public System.Windows.Input.ICommand NewTransferCommand=>new EditorAction(NewTransfer);
    private static string Name(ModuleId id)=>PayrollCores.Catalog.FirstOrDefault(m=>m.Id==id)?.Name??"Eski görev";
    public TeacherEditor(ModuleId module=ModuleId.TemelEgitim){originalModule=module;}
    public void EditLastTransfer()
    {
        if(savedHistory is null)return;editTransfer=savedHistory.Transfers.Length-1;var t=savedHistory.Transfers[editTransfer];
        special=true;TransferSchool=t.ToSchool;TransferDate=t.Date;TransferModule=t.ToModule;NotifyTransfer();
    }
    public void NewTransfer()
    {
        editTransfer=-1;special=true;TransferSchool="";TransferDate=null;
        TransferModule=null;NotifyTransfer();
    }
    private void NotifyTransfer(){foreach(var name in new[]{nameof(HasSchoolTransfer),nameof(TransferSchool),nameof(TransferDate),nameof(TransferModule),nameof(TransferModeText),nameof(HasAssignmentHistory),nameof(HistoryText)})PropertyChanged?.Invoke(this,new(name));}
    public bool CanMoveMonthlyInputs {get;private set;}
    public string MonthlyTransferSummary {get;set;}="";
    public bool MoveMonthlyInputs {get;set;}
    public Guid Id { get; set; } = Guid.NewGuid();
    private string legacyName="";
    public string GivenName { get; set; } = "";
    public string FamilyName { get; set; } = "";
    public string LegacyName=>legacyName;
    public string FullName
    {
        get=>GivenName.Length==0 && FamilyName.Length==0?legacyName:(GivenName.Trim()+" "+FamilyName.Trim()).Trim();
        set
        {
            if(value==FullName)return;
            legacyName=value;
            GivenName=FamilyName="";
            foreach(var name in new[]{nameof(FullName),nameof(LegacyName),nameof(GivenName),nameof(FamilyName)})
                PropertyChanged?.Invoke(this,new(name));
        }
    }
    public string IdentityNumber { get; set; } = "";
    public string Iban { get; set; } = "";
    public string School { get; set; } = "";
    public string OccupationCode { get; set; } = "";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public TeacherRecord ToRecord(ModuleId module = ModuleId.TemelEgitim)
    {
        var history=savedHistory;
        if(history is not null && School!=originalSchool)history=history.WithSchool(originalModule,originalSchool,School);
        if(special)
        {
            var changes=history?.Transfers.ToList()??[];
            var from=editTransfer>=0?changes[editTransfer].FromModule:changes.LastOrDefault()?.ToModule??module;
            var fromSchool=editTransfer>=0?changes[editTransfer].FromSchool:changes.LastOrDefault()?.ToSchool??School;
            var item=new SchoolTransfer(TransferDate,from,fromSchool,TransferModule??(ModuleId)(-1),TransferSchool);
            if(editTransfer>=0)changes[editTransfer]=item;else changes.Add(item);
            history=new(history?.HomeModuleId??module,history?.HomeSchool??School,changes.ToArray(),history?.Choices??[]);
        }
        var record=new TeacherRecord(Id,FullName,IdentityNumber,Iban,School,OccupationCode,StartDate,EndDate,module,history);
        if(GivenName.Length==0 && FamilyName.Length==0)return record;
        return record with {GivenName=GivenName.Trim(),FamilyName=FamilyName.Trim()};
    }
    public static TeacherEditor From(TeacherRecord r) => new(r.ModuleId) { Id = r.Id,
        legacyName=r.GivenName is null && r.FamilyName is null?r.FullName:"",
        GivenName=r.GivenName??"",FamilyName=r.FamilyName??"",
        IdentityNumber = r.IdentityNumber, Iban = r.Iban,
        School = r.School, OccupationCode = r.OccupationCode, StartDate = r.StartDate, EndDate = r.EndDate,
        CanMoveMonthlyInputs=r.Assignments is null,savedHistory=r.Assignments,originalSchool=r.School,originalModule=r.ModuleId };
    private sealed class EditorAction(Action action) : System.Windows.Input.ICommand
    {public event EventHandler? CanExecuteChanged {add{}remove{}} public bool CanExecute(object? parameter)=>true;public void Execute(object? parameter)=>action();}
}

public sealed class TeacherListViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<OutputModuleOption> FilterModules {get;}=new[]{new OutputModuleOption(null,"Tümü")}.Concat(PayrollCores.Catalog.Select(m=>new OutputModuleOption(m.Id,m.DisplayName))).ToArray();
    private OutputModuleOption? filterModule;
    public OutputModuleOption FilterModule {get=>filterModule??FilterModules.Single(m=>m.Id==Module);set{if(value is null || value==FilterModule)return;filterModule=value;if(value.Id is ModuleId id){Module=id;directory=new(path,id);}Reload();}}
    public IReadOnlyList<PeriodFilterOption> Months {get;}=new[]{new PeriodFilterOption(0,"Tümü")}.Concat(Enumerable.Range(1,12).Select(m=>new PeriodFilterOption(m,System.Globalization.CultureInfo.GetCultureInfo("tr-TR").DateTimeFormat.GetMonthName(m)))).ToArray();
    public IReadOnlyList<PeriodFilterOption> Years {get;}=new[]{new PeriodFilterOption(0,"Tümü")}.Concat(Enumerable.Range(1900,201).Reverse().Select(y=>new PeriodFilterOption(y,y.ToString()))).ToArray();
    private int filterMonth,filterYear;
    public int FilterMonth {get=>filterMonth;set{if(value==filterMonth || value<0 || value>12)return;filterMonth=value;Reload();}}
    public int FilterYear {get=>filterYear;set{if(value==filterYear || value!=0 && (value<1900 || value>2100))return;filterYear=value;Reload();}}
    private readonly Func<DateTime> today;
    private DateTime refreshedMonth;
    public void RefreshIfMonthChanged(){var date=today();if(refreshedMonth!=new DateTime(date.Year,date.Month,1))Reload();}
    private IReadOnlyList<TeacherRecord> FilteredRecords()
    {
        var date=today();var pool=new TeacherPoolStore(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!);pool.ArchiveCompleted(path,date);refreshedMonth=new DateTime(date.Year,date.Month,1);
        var modules=FilterModule.Id is ModuleId id?new[]{id}:FilterModules.Where(m=>m.Id.HasValue).Select(m=>m.Id!.Value).ToArray();
        if(FilterMonth==0 && FilterYear==0)return modules.SelectMany(m=>new TeacherDirectory(path,m).Read()).Where(t=>!TeacherPoolStore.IsPast(t,date)).ToArray();
        var root=System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path))!;
        var archives=new PaymentArchiveStore(root).ReadAll().Where(a=>modules.Contains(a.Document.ModuleId) && (FilterYear==0 || a.Document.Data.Year==FilterYear) && (FilterMonth==0 || a.Document.Data.Month==FilterMonth)).SelectMany(a=>a.Document.Data.Rows.Select(r=>r.Teacher));
        var years=FilterYear==0?Enumerable.Range(1900,201):new[]{FilterYear};var months=FilterMonth==0?Enumerable.Range(1,12):new[]{FilterMonth};
        var live=modules.SelectMany(m=>new TeacherDirectory(path,m).Read()).Concat(new TeacherPoolStore(root).History().Where(t=>modules.Contains(t.ModuleId))).Where(t=>years.Any(y=>months.Any(month=>TeacherRouting.Included(t,t.ModuleId,y,month))));
        return archives.Concat(live).GroupBy(t=>(t.Id,t.ModuleId)).Select(g=>g.First()).ToArray();
    }
    private TeacherDirectory directory;
    private readonly string path;
    public ModuleId Module { get; private set; }
    private TeacherRecord? selected;
    private readonly Dictionary<(Guid,ModuleId),(TeacherEditor Editor,ModuleId? Module,TeacherRecord Source)> drafts=[];
    private TeacherRecord? editingSource;
    public bool HasPendingDrafts=>HasChanges || drafts.Count>0;
    private void KeepDraft(){if(selected is not null){if(HasChanges)drafts[(selected.Id,selected.ModuleId)]=(Editor,editModule,editingSource??selected);else drafts.Remove((selected.Id,selected.ModuleId));}}
    public ObservableCollection<TeacherRecord> Records { get; } = [];
    public TeacherEditor Editor { get; private set; } = new();
    public string Status { get; private set; } = "Düzenlemek için listeden öğretmen seçin. Yeni kayıtlar Veri Girişi ekranından yapılır.";
    public string CountText => $"{Records.Count} kayıtlı öğretmen";
    public bool HasSelection => Selected is not null;
    public IReadOnlyList<ModuleDescriptor> EditModules { get; } = PayrollCores.Catalog.Where(m=>m.IsAvailable).ToArray();
    public bool CanCorrectModule => Selected is { Assignments: null };
    public ModuleId? EditModule
    {
        get => editModule;
        set
        {
            if(value is null || value==editModule || !CanCorrectModule || !EditModules.Any(m=>m.Id==value))return;
            editModule=value;
            PropertyChanged?.Invoke(this,new(nameof(EditModule)));
        }
    }
    private ModuleId? editModule;
    public bool HasChanges=>Selected is not null && Editor.ToRecord(EditModule??Module)!=(editingSource??Selected);
    public TeacherRecord? Selected
    {
        get => selected;
        set
        {
            if(value is not null && value.ModuleId!=Module && FilterModule.Id is null && Records.Contains(value)){Module=value.ModuleId;directory=new(path,Module);}
            if (value is not null && value.ModuleId != Module) throw new InvalidOperationException("Bu öğretmen seçili modüle ait değil.");
            if(selected==value && value is not null)return;
            KeepDraft();selected = value;editingSource=value; editModule=value?.ModuleId; Editor = value is null ? new() : TeacherEditor.From(value);
            if(value is not null)Editor.MonthlyTransferSummary=directory.MonthlyTransferSummary(value);
            if(value is not null && drafts.TryGetValue((value.Id,value.ModuleId),out var draft)){Editor=draft.Editor;editModule=draft.Module;editingSource=draft.Source;Status="Kaydedilmemiş düzenlemeniz geri yüklendi. Değişiklikleri Kaydet düğmesini kullanın.";}
            Notify();
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    public TeacherListViewModel(string path, ModuleId module = ModuleId.TemelEgitim,Func<DateTime>? today=null)
    {
        this.today=today??(()=>DateTime.Today);this.path = path; Module = module; directory = new(path, module);
        try { Replace(FilteredRecords()); }
        catch (Exception ex) when (ex is System.IO.IOException or System.IO.InvalidDataException or UnauthorizedAccessException) { ShowError(ex.Message); }
    }
    public void SwitchModule(ModuleId module)
    {
        KeepDraft();selected=null;Editor=new();editModule=null;
        directory = new(path, module); Module = module;filterModule=FilterModules.Single(m=>m.Id==module); Records.Clear();
        Status = "Seçili modülün öğretmenleri gösteriliyor. Yeni kayıt için Veri Girişi ekranını kullanın.";
        try { Reload(); }
        catch (Exception ex) when (ex is System.IO.IOException or System.IO.InvalidDataException or UnauthorizedAccessException) { ShowError(ex.Message); }
        Notify();
    }
    // Bir seçili kayıt immutable kopyadan düzenlenir; kaydetmeden liste değişmez.
    public void Reload() { KeepDraft();selected=null;Editor=new();editModule=null;Replace(FilteredRecords());Notify(); }
    public void Save()
    {
        var id = Selected?.Id ?? throw new InvalidOperationException("Düzenlemek için kayıtlı bir öğretmen seçin. Yeni kayıt için Veri Girişi ekranını kullanın.");
        if (Editor.Id != id) throw new InvalidOperationException("Seçili öğretmen ile düzenlenen kayıt uyuşmuyor.");
        var replacement=Editor.ToRecord(EditModule??Module);
        if(replacement.ModuleId!=Module)
        {
            var destination=EditModules.Single(m=>m.Id==replacement.ModuleId);
            var moved=directory.MoveModule(editingSource??Selected!,replacement,Editor.MoveMonthlyInputs);
            drafts.Remove((id,Module));selected=null;
            Reload();
            Status=$"{moved.FullName}, {destination.DisplayName} modülüne taşındı.";
            Notify();
            return;
        }
        var updated=directory.UpdateBatch([editingSource??Selected!],[replacement]);drafts.Remove((id,Module));selected=null;
        Replace(FilteredRecords()); Selected = Records.SingleOrDefault(r => r.Id == id && r.ModuleId==Module);
        Status = TeacherPoolStore.IsPast(replacement,today())?"Öğretmen bilgileri güncellendi. Ayrılış ayı tamamlandığı için kayıt Geçmiş Öğretmen Havuzuna alındı.":"Öğretmen bilgileri güncellendi."; Notify();
    }
    public void DeleteSelected()
    {
        var id = Selected?.Id ?? throw new InvalidOperationException("Silinecek öğretmeni seçin.");
        var updated=directory.Delete(id);drafts.Remove((id,Module));selected=null;Replace(FilteredRecords()); Selected = null; Status = "Seçili öğretmen listeden silindi. Geçmiş hesap taslakları değiştirilmedi."; Notify();
    }
    public void ShowError(string message) { Status = message; Notify(); }
    private void Replace(IReadOnlyList<TeacherRecord> rows)
    {
        Records.Clear(); foreach (var row in rows.OrderBy(r => r.FullName, StringComparer.CurrentCultureIgnoreCase)) Records.Add(row);
        Notify();
    }
    private void Notify()
    {
        foreach (var name in new[] { nameof(FilterModule),nameof(FilterYear),nameof(FilterMonth),nameof(Selected), nameof(Editor), nameof(Status), nameof(CountText), nameof(HasSelection), nameof(EditModule), nameof(CanCorrectModule) })
            PropertyChanged?.Invoke(this, new(name));
    }
}
