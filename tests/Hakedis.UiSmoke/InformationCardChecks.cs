using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Hakedis.App;
using Hakedis.Storage;
using SymbolIcon=Wpf.Ui.Controls.SymbolIcon;
using TextBlock=System.Windows.Controls.TextBlock;
internal static class InformationCardChecks
{
    internal static void Run(string output,Action<FrameworkElement,string> capture)
    {
        var root=Path.Combine(output,"info-cards",Guid.NewGuid().ToString("N"));var model=new ShellViewModel(Path.Combine(root,"ogretmenler.json"));
        model.Registration.Editor.FullName="Örnek Öğretmen";model.Registration.Editor.Iban="TR330006100519786457841326";model.Registration.Editor.OccupationCode="2341.04";model.SaveNewTeacher();
        model.Calculation.Year=2026;model.Calculation.Month=11;model.Calculation.Rows.Single().DayHours="117";model.Calculation.CreatePayment();
        var notices=new List<string>();var window=new MainWindow(model,notices.Add,(_,_)=>true){ShowActivated=false,ShowInTaskbar=false};window.Show();model.Navigate("Calculation");
        foreach(var width in new[]{1280,1920})
        {
            window.Width=width;window.Height=width==1280?720:1080;Idle(window);
            var cards=Descendants<HeaderedContentControl>(window).Where(c=>c.IsVisible && c.Header is string h && new[]{"Öğretmen / Saat","Brüt Ücret","Tahakkuk Toplamı","Net Ödeme","SGK Primleri","SGK Kontrol Tutarı","Talep Edilecek Ödenekler","Kesintiler Toplamı"}.Contains(h)).ToArray();
            if(cards.Length!=8)throw new Exception("Sekiz bilgi kartı bulunamadı.");
            var icons=cards.Select(c=>Descendants<SymbolIcon>(c).Single()).ToArray();if(icons.Select(i=>i.Symbol).Distinct().Count()!=8)throw new Exception("Her kartın kendine özgü simgesi yok.");
            foreach(var card in cards)Verify(card);
            ((ScrollViewer)window.FindName("CalculationScroll")).ScrollToEnd();Idle(window);capture(window,Path.Combine(output,$"applied-information-cards-{width}.png"));
        }
        var detail=new PaymentDetailsWindow(model.Outputs.Records.Single()){Owner=window};detail.Show();Idle(detail);
        var popup=Descendants<HeaderedContentControl>(detail).Where(c=>c.Header is string && Descendants<SymbolIcon>(c).Any()).ToArray();if(popup.Length!=6)throw new Exception("Detay penceresindeki altı bilgi kartı ortak stile geçmedi.");foreach(var card in popup)Verify(card);
        capture(detail,Path.Combine(output,"applied-popup-information-cards.png"));detail.Close();
        window.Close();Console.WriteLine("Ana ekranda 8, Detay penceresinde 6 ortak WPF UI bilgi kartı; benzersiz sağ saydam simgeler ve 1280/1920 taşma kontrolü başarılı.");
    }
    private static void Verify(HeaderedContentControl card)
    {
        var icon=Descendants<SymbolIcon>(card).Single();var bounds=icon.TransformToAncestor(card).TransformBounds(new Rect(0,0,icon.ActualWidth,icon.ActualHeight));
        if(bounds.X<card.ActualWidth*.6 || icon.Parent is not Viewbox box || box.Opacity>.16)throw new Exception("Simge sağda/saydam değil.");
        foreach(var text in Descendants<TextBlock>(card).Where(t=>!t.IsDescendantOf(icon)))
        {
            if(text.ActualWidth==0 || text.ActualHeight==0)continue;
            var area=text.TransformToAncestor(card).TransformBounds(new Rect(0,0,text.ActualWidth,text.ActualHeight));
            if(area.IntersectsWith(bounds) || area.Right>card.ActualWidth+1 || area.Bottom>card.ActualHeight+1)throw new Exception($"{card.Header}: Kart metni taşıyor veya simgeyle kesişiyor: {text.Text} / {area} / {card.ActualWidth}x{card.ActualHeight}");
        }
    }
    private static void Idle(Window w){w.Dispatcher.Invoke(()=>{},DispatcherPriority.ApplicationIdle);w.UpdateLayout();}
    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T:DependencyObject
    {for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++){var child=VisualTreeHelper.GetChild(root,i);if(child is T match)yield return match;foreach(var item in Descendants<T>(child))yield return item;}}
}
