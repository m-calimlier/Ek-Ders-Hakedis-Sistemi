using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
using Hakedis.TemelEgitim.Core;
internal static class SignatureChecks
{
    public static void Run(string output,Action<FrameworkElement,string> capture)
    {
        var root=Path.Combine(output,"signature-check",Guid.NewGuid().ToString("N"));var shell=new ShellViewModel(Path.Combine(root,"ogretmenler.json"));
        var window=new MainWindow(shell){Width=1280,Height=720};window.Show();shell.Navigate("Details");window.UpdateLayout();
        var editor=shell.Outputs.Details;editor.PreparedBy="Örnek Gerçekleştiren";editor.ArrangingBy="Örnek Düzenleyen";editor.Institution="Örnek İlçe Milli Eğitim Müdürlüğü";editor.Bank="Örnek Banka";
        window.DataContext=null;window.DataContext=shell;window.WindowState=WindowState.Normal;window.Width=1280;window.Height=720;window.UpdateLayout();
        var matrix=(System.Windows.Controls.Primitives.UniformGrid)window.FindName("SignatureFieldsMatrix");
        if(matrix.Rows!=3 || matrix.Columns!=3 || matrix.Children.Count!=9)throw new Exception("İmza girişleri 3×3 matriste değil.");
        var inputs=Descendants(matrix).OfType<TextBox>().ToArray();if(inputs.Length!=9 || inputs.Any(t=>t.ActualWidth<150))throw new Exception("İmza alanları eksik veya dar.");
        for(var row=0;row<3;row++){var ys=inputs.Skip(row*3).Take(3).Select(t=>t.TranslatePoint(new Point(),matrix).Y).ToArray();if(ys.Max()-ys.Min()>1)throw new Exception("İmza alanları aynı satırda hizalı değil.");}
        capture(window,Path.Combine(output,"signature-standard-3x3-1280.png"));
        var authorized=Descendants(window).OfType<TextBox>().Single(t=>BindingOperations.GetBinding(t,TextBox.TextProperty)?.Path.Path=="AuthorizedBy");
        var arranging=Descendants(window).OfType<TextBox>().Single(t=>BindingOperations.GetBinding(t,TextBox.TextProperty)?.Path.Path=="ArrangingBy");
        editor.UseArrangingOfficer=true;window.UpdateLayout();if(authorized.IsEnabled || !arranging.IsEnabled)throw new Exception("Alternatif imzacı alanları etkinliği yanlış.");
        shell.Outputs.SaveDetails();capture(window,Path.Combine(output,"signature-alternate-1280.png"));
        var t=new TeacherRecord(Guid.NewGuid(),"Örnek Öğretmen","","TR330006100519786457841326","Örnek Okul","2341.04",null,null);
        var input=new MonthlyInput(t.Id,40,0,0);var core=new TeacherPayrollModule();var result=core.Calculate(new(40,0,0),TeacherParameters.SourceSeptember2026);
        var details=editor.Read();var snapshot=new PaymentSnapshot(2026,11,PeriodValues.Source,[new(t,input,result)],"",Details:details,Movement:new(0,0,0,RuleVersion:"employment-dates.v2"));
        var record=new ArchivedPayment(Path.Combine(root,"synthetic.json"),"12345678",new(1,ModuleId.TemelEgitim,core.RuleVersion,DateTimeOffset.Now,snapshot));var service=new PaymentReportService();
        foreach(var report in service.Prepare(record,details).Append(service.PreparePersonal(record,t.Id,details)))
        {
            var cells=report.Pages.SelectMany(p=>p.Cells).ToArray();var left=cells.Single(c=>c.Lines.Contains("Düzenleyen Görevli"));var right=cells.Single(c=>c.Lines.Contains("Gerçekleştirme Görevlisi"));
            if(left.X>=right.X || cells.Any(c=>c.Lines.Contains("Harcama Yetkilisi")))throw new Exception("Alternatif imza sırası yanlış.");
        }
        service.Export(record,details,Path.Combine(root,"pdf"));editor.UseArrangingOfficer=false;window.UpdateLayout();
        if(!authorized.IsEnabled || arranging.IsEnabled)throw new Exception("Normal imzacı alanları etkinliği yanlış.");
        editor.AuthorizedBy="Örnek Yetkili";shell.Outputs.SaveDetails();window.Close();Console.WriteLine("Alternatif imza alanları, PDF ve kişisel bordro sol/sağ yerleşimi doğrulandı.");
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++){var child=VisualTreeHelper.GetChild(root,i);yield return child;foreach(var item in Descendants(child))yield return item;}}
}
