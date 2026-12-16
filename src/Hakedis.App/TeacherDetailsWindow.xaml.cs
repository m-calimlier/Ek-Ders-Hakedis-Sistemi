using System.IO;
using System.Windows;
using Hakedis.Contracts;

namespace Hakedis.App;

public sealed record TeacherDetailRow(string GivenName,string FamilyName,string IdentityNumber,string School,string StartDate,string EndDate)
{
    public static TeacherDetailRow From(TeacherRecord teacher)
    {
        var parts=teacher.FullName.Trim().Split(' ',StringSplitOptions.RemoveEmptyEntries);
        return new(teacher.GivenName??string.Join(" ",parts.SkipLast(1)),teacher.FamilyName??parts.LastOrDefault()??"",
            teacher.IdentityNumber,teacher.School,teacher.StartDate?.ToString("dd.MM.yyyy")??"",teacher.EndDate?.ToString("dd.MM.yyyy")??"");
    }
}

public partial class TeacherDetailsWindow : Window
{
    private readonly TeacherDetailRow[] rows;
    private readonly string module,outputFolder;
    private readonly Action<string> openFolder;
    public TeacherDetailsWindow(IReadOnlyList<TeacherRecord> teachers,string module,string outputFolder,Action<string> openFolder)
    {
        this.module=module;this.outputFolder=outputFolder;this.openFolder=openFolder;
        rows=teachers.Select(TeacherDetailRow.From).ToArray();
        InitializeComponent();TeacherDetailsGrid.ItemsSource=rows;
        ModuleHeading.Text=$"{module} · {rows.Length} öğretmen · Listede uygulanan modül ve dönem filtreleri";
        MaxWidth=SystemParameters.WorkArea.Width;MaxHeight=SystemParameters.WorkArea.Height;
    }
    public string SavePdf()
    {
        var folder=new PaymentReportService().ExportTeacherDetails(module,rows,outputFolder);
        openFolder(folder);
        return folder;
    }
    private void Close_Click(object sender,RoutedEventArgs e)=>Close();
    private void Save_Click(object sender,RoutedEventArgs e)
    {
        try
        {
            SavePdf();
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {MessageBox.Show(this,ex.Message,"Dosya kaydetme",MessageBoxButton.OK,MessageBoxImage.Warning);}
    }
}
