using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
using PdfSharp.Pdf.IO;

internal static class ReviewDemo
{
    private static DataGridColumnHeader? FindHeader(DependencyObject parent)
    {
        for(var i=0;i<System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent);i++)
        {
            var child=System.Windows.Media.VisualTreeHelper.GetChild(parent,i);
            if(child is DataGridColumnHeader header && header.Column is not null)return header;
            var found=FindHeader(child);if(found is not null)return found;
        }
        return null;
    }
    public static int Run(string output,Action<Window,string> capture)
    {
        var root=Path.Combine(output,"data");Directory.CreateDirectory(root);
        var teacherPath=Path.Combine(root,"ogretmenler.json");
        var names=new[]{"Ayşe","Mehmet","Zeynep","Ali","Elif","Mustafa","Fatma","Emre","Selin","Can","Deniz","Ece"};
        var surnames=new[]{"Yılmaz","Kaya","Demir","Çelik","Şahin","Aydın"};
        for(var i=0;i<24;i++)
        {
            var module=i<18?ModuleId.TemelEgitim:ModuleId.Ortaogretim;
            var given=names[i%names.Length];var family=surnames[i%surnames.Length]+(i>=12?" Örnek":"");
            var teacher=new TeacherRecord(Guid.NewGuid(),given+" "+family,(10000000000L+i).ToString(),
                "TR330006100519786457841326","Deneme "+(i%4+1)+". Okulu","2341.04",new DateTime(2026,9,1+i%20),
                i%7==0?new DateTime(2026,12,28):null,module){GivenName=given,FamilyName=family};
            new TeacherDirectory(teacherPath,module).Save(teacher);
        }
        var model=new ShellViewModel(teacherPath);
        foreach(var month in new[]{11,12})
        {
            model.Calculation.Year=2026;model.Calculation.Month=month;
            var i=0;foreach(var row in model.Calculation.Rows)row.DayHours=(65+(i++%6)*10).ToString();
            model.Calculation.CreatePayment();
        }
        var window=new MainWindow(model,personalOutputRoot:Path.Combine(output,"personal"),reportOutputRoot:Path.Combine(output,"reports"));
        window.Loaded+=(_,_)=>window.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>
        {
            if(window.WindowState!=WindowState.Maximized)throw new InvalidOperationException("Program tam ekran açılmalı.");
            model.Navigate("Teachers");window.UpdateLayout();
            capture(window,Path.Combine(output,"teachers.png"));
            var teachers=model.Teachers.Records.ToArray();
            if(teachers.Length!=18)throw new InvalidOperationException("Detay listesi yalnız seçili modülü içermeli.");
            string? openedFolder=null;
            var details=new TeacherDetailsWindow(teachers,model.Teachers.FilterModule.Name,Path.Combine(output,"reports"),folder=>openedFolder=folder){Owner=window};
            details.Show();details.UpdateLayout();
            details.Dispatcher.Invoke(()=>{},DispatcherPriority.ApplicationIdle);
            var detailGrid=(DataGrid)details.FindName("TeacherDetailsGrid");
            var header=FindHeader(detailGrid);
            if(header is null || header.ActualHeight<44)throw new InvalidOperationException("İki satırlı başlık kesilmemeli.");
            capture(details,Path.Combine(output,"teacher-details.png"));
            var folder=details.SavePdf();
            var export=Path.Combine(folder,"Öğretmen Detayları.pdf");
            if(openedFolder!=folder || !File.Exists(export) || !folder.StartsWith(Path.Combine(output,"reports","Öğretmen Detayları")))
                throw new InvalidOperationException("PDF otomatik kaydedilmeli ve kayıt klasörü açılmalı.");
            using(var pdf=PdfReader.Open(export,PdfDocumentOpenMode.Import))
                if(pdf.PageCount<1)throw new InvalidOperationException("PDF boş olmamalı.");
            var service=new PaymentReportService();
            var manyRows=Enumerable.Range(0,100).Select(i=>TeacherDetailRow.From(teachers[i%teachers.Length]) with {School="Uzun Adlı Örnek Şehit Öğretmen İlkokulu ve Ortaokulu Müdürlüğü"}).ToArray();
            var report=service.PrepareTeacherDetails("Türkçe Öğretmen Listesi",manyRows);
            if(report.Pages.Length<2 || report.Pages.Any(page=>!page.Cells.Any(cell=>cell.Header)) ||
                report.Pages.SelectMany(page=>page.Cells).Any(cell=>cell.Border && (cell.Y+cell.Height>553 || cell.X+cell.Width>815)) ||
                report.Pages.SelectMany(page=>page.Cells).Count(cell=>string.Join(" ",cell.Lines)==manyRows[0].School)!=100)
                throw new InvalidOperationException("Çok sayfalı PDF satırları, tekrar eden başlıkları ve sayfa sınırlarını korumalı.");
            var multiFolder=service.ExportTeacherDetails("Çok sayfalı deneme",manyRows,Path.Combine(output,"reports"));
            using(var pdf=PdfReader.Open(Path.Combine(multiFolder,"Öğretmen Detayları.pdf"),PdfDocumentOpenMode.Import))
                if(pdf.PageCount!=report.Pages.Length)throw new InvalidOperationException("PDF sayfa sayısı uyuşmuyor.");
            var second=details.SavePdf();
            if(second==folder || !File.Exists(export))throw new InvalidOperationException("Tekrarlı kayıt önceki PDF dosyasını korumalı.");
            details.Close();
            var payment=new PaymentDetailsWindow(model.Outputs.Records.First()){Owner=window};payment.Show();payment.UpdateLayout();
            var cards=(UniformGrid)payment.FindName("DetailCards");
            if(cards.Columns!=3 || cards.Rows!=2 || cards.Children.Count!=6 || cards.Children.OfType<FrameworkElement>().Any(c=>c.Height!=143))
                throw new InvalidOperationException("Altı kart üç sütun iki satır ve yüzde 10 yüksek olmalı.");
            capture(payment,Path.Combine(output,"payment-details.png"));payment.Close();
            model.Navigate("Outputs");window.UpdateLayout();capture(window,Path.Combine(output,"outputs.png"));
            model.Navigate("Teachers");
            File.WriteAllText(Path.Combine(output,"review-result.txt"),"PASS: maximized startup; 24 teachers, 18 selected-module rows; 2 payrolls; PDF automatic save + folder opening + pagination + repeated save; 3x2 cards at 143px.");
        }));
        Application.Current.ShutdownMode=ShutdownMode.OnMainWindowClose;
        return Application.Current.Run(window);
    }
}
