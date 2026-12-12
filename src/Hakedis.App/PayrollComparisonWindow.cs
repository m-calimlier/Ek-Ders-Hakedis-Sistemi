using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SymbolRegular=Wpf.Ui.Controls.SymbolRegular;
using Hakedis.Storage;
using Hakedis.TemelEgitim.Core;
namespace Hakedis.App;
public sealed class PayrollComparisonWindow : Window
{
    public PayrollComparisonWindow(ArchivedPayment existing,PaymentSnapshot proposed)
    {
        Title="Bordroları Karşılaştır";Width=640;Height=620;WindowStartupLocation=WindowStartupLocation.CenterOwner;
        Background=new SolidColorBrush(Color.FromRgb(11,22,43));Foreground=Brushes.White;ResizeMode=ResizeMode.NoResize;
        var stack=new StackPanel{Margin=new Thickness(24)};Content=stack;
        stack.Children.Add(new TextBlock{Text="Hangi Bordro Kullanılsın?",FontSize=23,Foreground=new SolidColorBrush(Color.FromRgb(215,174,97)),Margin=new Thickness(0,0,0,16)});
        void Card(string heading,PaymentSnapshot snapshot,DateTimeOffset? recordedAt=null)
        {
            var lines=new StackPanel();
            lines.Children.Add(new TextBlock{Text=$"{existing.Module} · {snapshot.Month:D2}/{snapshot.Year} · {snapshot.Rows.Length} Öğretmen",Margin=new Thickness(0,0,0,6),FontSize=11,TextWrapping=TextWrapping.Wrap});
            lines.Children.Add(new TextBlock{Text=$"Brüt Ücret: {snapshot.Rows.Sum(r=>r.Result.Gross):N2} TL\nNet Ele Geçen: {snapshot.Rows.Sum(r=>r.Result.Net):N2} TL",FontSize=22,LineHeight=28});
            if(recordedAt is DateTimeOffset timestamp)
                lines.Children.Add(new TextBlock{Text=$"Kayıt Zamanı: {TimeZoneInfo.ConvertTime(timestamp,TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time")):dd.MM.yyyy HH:mm:ss}",FontSize=11,Foreground=new SolidColorBrush(Color.FromRgb(174,187,208)),Margin=new Thickness(0,8,0,0)});
            stack.Children.Add(new HeaderedContentControl{Header=heading,Content=lines,ContentTemplate=null,Tag=recordedAt.HasValue?SymbolRegular.Clock24:SymbolRegular.DocumentAdd24,Style=(Style)Application.Current.FindResource("CalculationOverviewCard"),Height=180,Margin=new Thickness(0,0,0,14)});
        }
        Card("Mevcut Kayıtlı Bordro",existing.Document.Data,existing.SavedAt);Card("Yeni Oluşturulacak Bordro",proposed);
        stack.Children.Add(new TextBlock{Text="Yeni bordro seçilirse mevcut aktif kaydın yerini alır. Mevcut bordro seçilirse ekrandaki çalışma kaydedilmez.",TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,16)});
        var buttons=new WrapPanel();stack.Children.Add(buttons);
        foreach(var item in new[]{("Mevcut Bordroyu Koru",false),("Yeni Bordroyu Kaydet",true),("Vazgeç",false)})
        {var button=new Button{Content=item.Item1,Style=(Style)Application.Current.FindResource(item.Item2?"GoldAction":"SecondaryAction"),Margin=new Thickness(0,0,8,8)};button.Click+=(_,_)=>DialogResult=item.Item2;buttons.Children.Add(button);}
    }
}
