using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Hakedis.App;
internal static class CardStyleProposals
{
    private static Brush B(string hex)=>(Brush)new BrushConverter().ConvertFromString(hex)!;
    public static void Render(string output,Action<FrameworkElement,string> capture)
    {
        var model=new ShellViewModel(System.IO.Path.Combine(output,"card-proposal-data",Guid.NewGuid().ToString("N"),"ogretmenler.json"));
        model.Registration.Editor.FullName="Örnek Öğretmen";model.SaveNewTeacher();model.Calculation.Rows.Single().DayHours="117";
        var root=new StackPanel{Width=1460,Background=B("#0B162B"),Margin=new Thickness(0)};
        root.Children.Add(new TextBlock{Text="HAKEDİŞ KARTLARI  /  TASARIM SEÇİMİ",Foreground=B("#D7AE61"),FontSize=26,FontWeight=FontWeights.SemiBold,Margin=new Thickness(36,26,0,8)});
        root.Children.Add(new TextBlock{Text="Aynı hesaplanmış örnek veriler • Solda tek tutar, sağda çoklu tutar • Gerçek WPF öğeleri",Foreground=B("#AEBBD0"),FontSize=16,Margin=new Thickness(36,0,0,20)});
        var names=new[]{"01  /  İnce Altın İmza","02  /  Gömme Madalyon","03  /  Mimari Çizgiler","04  /  Altın Başlık Bandı","05  /  Yüzer Simge"};
        for(var style=0;style<5;style++)
        {
            root.Children.Add(new TextBlock{Text=names[style],Foreground=B("#D7AE61"),FontSize=19,FontWeight=FontWeights.SemiBold,Margin=new Thickness(36,10,0,12)});
            var row=new Grid{Margin=new Thickness(36,0,36,18)};row.ColumnDefinitions.Add(new ColumnDefinition());row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(22)});row.ColumnDefinitions.Add(new ColumnDefinition());
            var single=Card(style,false,model.Calculation);var multi=Card(style,true,model.Calculation);row.Children.Add(single);Grid.SetColumn(multi,2);row.Children.Add(multi);root.Children.Add(row);
        }
        root.Measure(new Size(1460,double.PositiveInfinity));root.Arrange(new Rect(0,0,1460,root.DesiredSize.Height));root.UpdateLayout();capture(root,System.IO.Path.Combine(output,"kart-tasarimlari-5-secenek.png"));
    }
    private static Border Card(int style,bool multi,PeriodWorkspace data)
    {
        var border=new Border{Height=176,CornerRadius=new CornerRadius(style==2?5:14),Background=B(style==1?"#101F36":"#132541"),BorderBrush=B(style==3?"#8F7549":"#35465E"),BorderThickness=new Thickness(1),Padding=new Thickness(22,16,22,16)};
        if(style==0)border.BorderThickness=new Thickness(1,1,1,3);
        if(style==1)border.BorderThickness=new Thickness(4,1,1,1);
        var grid=new Grid();border.Child=grid;grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(style==4?90:72)});grid.ColumnDefinitions.Add(new ColumnDefinition());
        var plate=new Border{Width=style==4?72:54,Height=style==4?72:54,CornerRadius=new CornerRadius(style==1?32:12),Background=B(style==4?"#D7AE61":"#0B162B"),BorderBrush=B("#8C754E"),BorderThickness=new Thickness(1),VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Left};
        plate.Child=new Viewbox{Width=32,Height=32,Child=new System.Windows.Shapes.Path{Data=Geometry.Parse(multi?"M3,2 H19 V22 H3 Z M7,7 H15 M7,12 H15 M7,17 H12":"M4,3 H20 V21 H4 Z M8,12 L11,15 L17,8"),Stroke=B(style==4?"#0B162B":"#D7AE61"),StrokeThickness=1.6,Width=24,Height=24}};grid.Children.Add(plate);if(style==2){grid.ColumnDefinitions[0].Width=new GridLength(1,GridUnitType.Star);grid.ColumnDefinitions[1].Width=new GridLength(72);Grid.SetColumn(plate,1);plate.HorizontalAlignment=HorizontalAlignment.Right;}
        var body=new StackPanel{VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(body,style==2?0:1);grid.Children.Add(body);
        var title=new TextBlock{Text=multi?"SGK Primleri":"SGK Kontrol Tutarı",FontSize=17,FontWeight=FontWeights.SemiBold,Foreground=B("#D7AE61"),Margin=new Thickness(0,0,0,12)};
        if(style==3){var band=new Border{Background=B("#D7AE61"),Padding=new Thickness(10,4,10,4),CornerRadius=new CornerRadius(4),Margin=new Thickness(0,0,0,8)};title.Foreground=B("#0B162B");title.Margin=new Thickness(0);band.Child=title;body.Children.Add(band);}else body.Children.Add(title);
        var inner=new StackPanel();if(style==1 || style==2)body.Children.Add(new Border{Background=B("#0B162B"),Padding=new Thickness(12,8,12,8),CornerRadius=new CornerRadius(7),Child=inner});else body.Children.Add(inner);
        if(!multi)inner.Children.Add(new TextBlock{Text=data.SgkControlText,FontSize=28,FontWeight=FontWeights.SemiBold,Foreground=B("#F0F3F8")});
        else foreach(var item in new[]{("SGK Kişi Primi",data.EmployeeText),("SGK İşveren Payı",data.EmployerText)})
        {var line=new Grid{Margin=new Thickness(0,3,0,3)};line.ColumnDefinitions.Add(new ColumnDefinition());line.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});line.Children.Add(new TextBlock{Text=item.Item1,FontSize=16,Foreground=B("#B9C6D9"),VerticalAlignment=VerticalAlignment.Center});var value=new TextBlock{Text=item.Item2,FontSize=28,FontWeight=FontWeights.SemiBold,Foreground=B("#F0F3F8")};Grid.SetColumn(value,1);line.Children.Add(value);inner.Children.Add(line);}
        return border;
    }
}
