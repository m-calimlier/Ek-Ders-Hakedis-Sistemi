using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Hakedis.App;
using Hakedis.Contracts;
using Hakedis.Storage;
internal static class NewWorkflowChecks
{
    public static void Run(string output,Action<FrameworkElement,string> capture)
    {
        var root=Path.Combine(output,"new-workflows",Guid.NewGuid().ToString("N"));var catalog=Path.Combine(root,"ogretmenler.json");
        var ended=new TeacherRecord(Guid.NewGuid(),"Geçmiş Dönem Öğretmeni","10000000146","TR330006100519786457841326","Eski Okul","2341.04",new DateTime(2026,9,1),new DateTime(2026,10,31));new TeacherDirectory(catalog).Save(ended);
        var shell=new ShellViewModel(catalog);var notifications=new List<string>();var folders=new List<string>();var window=new MainWindow(shell,notifications.Add,(_,_)=>true,folders.Add,reportOutputRoot:Path.Combine(root,"pdf"),personalOutputRoot:Path.Combine(root,"personal"));window.Show();window.WindowState=WindowState.Normal;window.Width=1280;window.Height=720;
        shell.Navigate("Pool");window.UpdateLayout();capture(window,Path.Combine(output,"teacher-pool-1280.png"));
        shell.Pool.FilterModule=shell.Pool.FilterModules.Single(m=>m.Id==ModuleId.TemelEgitim);shell.Pool.FilterYear=2026;shell.Pool.IdentityFilter="00146";
        if(shell.Pool.Records.Count!=1)throw new Exception("Havuzda birleşik modül/yıl/TC filtresi çalışmadı.");
        shell.Pool.IdentityFilter="00224";if(shell.Pool.Records.Count!=0)throw new Exception("Havuz TC filtresi ilgisiz kişiyi gösterdi.");shell.Pool.IdentityFilter="";
        shell.Pool.Selected=shell.Pool.Records.Single();shell.Pool.Destination=shell.Pool.Modules.Single(m=>m.Id==ModuleId.DinOgretimi);shell.Pool.School="Yeni Görev Okulu";shell.Pool.StartDate=new DateTime(2027,9,6);shell.Pool.Activate();shell.Monthly.RefreshTeachers();shell.Calculation.RefreshTeachers();
        shell.Navigate("Teachers");shell.Teachers.FilterYear=2026;shell.Teachers.FilterMonth=10;window.UpdateLayout();capture(window,Path.Combine(output,"teacher-period-filter-1280.png"));if(shell.Teachers.Records.Single().School!="Eski Okul")throw new Exception("Öğretmen dönem filtresi eski görevi göstermedi.");
        shell.Outputs.Details.Institution="Örnek Kurum";shell.Outputs.Details.Bank="Örnek Banka";shell.Outputs.Details.PreparedBy="Örnek Görevli";shell.Outputs.Details.AuthorizedBy="Örnek Yetkili";shell.Outputs.SaveDetails();
        shell.Calculation.Year=2026;shell.Calculation.Month=10;shell.Calculation.Rows.Single().DayHours="40";shell.Calculation.CreatePayment();var existing=new PaymentArchiveStore(root).ReadAll().Single();shell.Calculation.Rows.Single().DayHours="60";
        foreach(var chooseNew in new[]{false,true})
        {
            var dialog=new PayrollComparisonWindow(existing,shell.Calculation.PreviewPayment()){Owner=window};
            dialog.Loaded+=(_,_)=>dialog.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,new Action(()=>
            {dialog.UpdateLayout();
                var stamp=((StackPanel)dialog.Content).Children.OfType<HeaderedContentControl>().SelectMany(c=>((StackPanel)c.Content).Children.OfType<TextBlock>()).Single(t=>t.Text.StartsWith("Kayıt Zamanı:"));
                var expected=TimeZoneInfo.ConvertTime(existing.SavedAt,TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time")).ToString("dd.MM.yyyy HH:mm:ss");
                if(!stamp.Text.Contains(expected) || stamp.FontSize>=18)throw new Exception("Önceki bordronun tarih/saati yanlış veya küçük punto uygulanmadı.");
                capture(dialog,Path.Combine(output,$"payroll-comparison-{chooseNew}.png"));FindButtons(dialog).Single(b=>(string)b.Content==(chooseNew?"Yeni Bordroyu Kaydet":"Mevcut Bordroyu Koru")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}));
            if(dialog.ShowDialog()!=chooseNew)throw new Exception("Bordro karşılaştırma seçimi yanlış.");
        }
        shell.Calculation.CreatePayment(existing);shell.Navigate("Outputs");shell.Outputs.FilterYear=2026;shell.Outputs.FilterMonth=10;window.UpdateLayout();capture(window,Path.Combine(output,"output-period-filter-1280.png"));
        shell.Navigate("Personal");shell.Personal.Year=2026;shell.Personal.Month=10;shell.Personal.SelectedTeacher=shell.Personal.Teachers.Single();
        ((Button)window.FindName("CreatePersonalButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        if(folders.Count!=1 || !File.Exists(shell.Personal.LastOutputPath))throw new Exception("Kişisel bordro klasörü otomatik açılmadı.");
        window.Close();Console.WriteLine("Havuzdan dönüş, dönem filtreleri, karşılaştırmada iki seçim ve otomatik kişisel bordro klasörü doğrulandı.");
    }
    private static IEnumerable<Button> FindButtons(DependencyObject root)
    {for(var i=0;i<System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);i++){var child=System.Windows.Media.VisualTreeHelper.GetChild(root,i);if(child is Button b)yield return b;foreach(var item in FindButtons(child))yield return item;}}
}
