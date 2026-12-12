using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Effects;
using Hakedis.App;
internal static class SculptedGoldCardProposals
{
    private static Brush B(string hex)=>(Brush)new BrushConverter().ConvertFromString(hex)!;
    private static LinearGradientBrush Gold()=>new(new GradientStopCollection{new(Color.FromRgb(133,86,25),0),new(Color.FromRgb(255,226,151),.28),new(Color.FromRgb(230,180,68),.55),new(Color.FromRgb(255,216,119),.78),new(Color.FromRgb(160,105,29),1)},new Point(0,0),new Point(1,1));
    public static void Render(string output,Action<FrameworkElement,string> capture)
    {
        var model=new ShellViewModel(System.IO.Path.Combine(output,"gold-card-data",Guid.NewGuid().ToString("N"),"ogretmenler.json"));model.Registration.Editor.FullName="Örnek Öğretmen";model.SaveNewTeacher();model.Calculation.Rows.Single().DayHours="117";
        var root=new StackPanel{Width=1560,Background=B("#0B162B")};
        root.Children.Add(new TextBlock{Text="LACİVERT & ALTIN  /  YENİ KART KOLEKSİYONU",FontSize=28,Foreground=Gold(),FontWeight=FontWeights.SemiBold,Margin=new Thickness(36,30,0,8)});
        root.Children.Add(new TextBlock{Text="Dış çerçevede güçlü altın • Beyaz içerik • Özel vektör simgeler • Gerçek WPF tasarımları",FontSize=17,Foreground=B("#B7C5D9"),Margin=new Thickness(36,0,0,22)});
        var names=new[]{"01  /  Akışkan Altın Şerit","02  /  Keskin Mücevher Çerçeve","03  /  Çift Altın Yörünge","04  /  Heykelsi Dalga","05  /  Art Deco Köşeler"};
        for(var style=0;style<5;style++)
        {
            root.Children.Add(new TextBlock{Text=names[style],FontSize=19,Foreground=Gold(),FontWeight=FontWeights.SemiBold,Margin=new Thickness(36,10,0,12)});
            var row=new Grid{Margin=new Thickness(36,0,36,22)};row.ColumnDefinitions.Add(new ColumnDefinition());row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(24)});row.ColumnDefinitions.Add(new ColumnDefinition());
            var left=Card(style,false,model.Calculation);var right=Card(style,true,model.Calculation);row.Children.Add(left);Grid.SetColumn(right,2);row.Children.Add(right);root.Children.Add(row);
        }
        root.Measure(new Size(1560,double.PositiveInfinity));root.Arrange(new Rect(0,0,1560,root.DesiredSize.Height));root.UpdateLayout();capture(root,System.IO.Path.Combine(output,"altin-cerceve-kartlar-5-secenek.png"));
    }
    private static FrameworkElement Card(int style,bool multi,PeriodWorkspace data)
    {
        const double width=732,height=190;
        var canvas=new Canvas{Width=width,Height=height};
        void Shape(string path,Brush? fill,Brush? stroke=null,double thickness=1,double opacity=1)
        {canvas.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse(path),Fill=fill,Stroke=stroke,StrokeThickness=thickness,Opacity=opacity,StrokeLineJoin=PenLineJoin.Round});}
        string outer="M22,1 H710 Q731,1 731,22 V168 Q731,189 710,189 H22 Q1,189 1,168 V22 Q1,1 22,1 Z";
        Shape(outer,new LinearGradientBrush(Color.FromRgb(24,45,75),Color.FromRgb(10,24,44),35),B("#43516A"),1);
        var gold=Gold();
        if(style==0)
        {
            Shape(outer,null,gold,2);
            Shape("M20,1 H300 C410,1 432,14 534,10 L708,10 Q722,10 722,25 V76 C728,101 730,118 731,137 V22 Q731,1 710,1 Z",gold);
            Shape("M1,88 C8,117 4,145 10,167 Q13,180 30,180 H185 C245,176 298,181 353,189 H22 Q1,189 1,168 Z",gold);
        }
        if(style==1)
        {
            Shape("M25,3 H701 L729,31 V165 L706,187 H28 L3,163 V29 Z",gold);
            Shape("M28,9 H699 L723,34 V161 L701,181 H31 L9,159 V32 Z",B("#102039"));
            Shape("M28,9 H698 L720,32 M13,154 L35,176 H701",null,B("#FFE4A0"),1.2);
            Shape("M3,42 L18,29 V143 L3,158 Z",gold);
        }
        if(style==2)
        {
            Shape(outer,null,gold,3.5);Shape("M25,9 H707 Q723,9 723,25 V165 Q723,181 707,181 H25 Q9,181 9,165 V25 Q9,9 25,9 Z",null,gold,.8);
            Shape("M55,189 C192,170 290,184 394,187 C528,188 598,166 679,181 L708,189 Z",gold);
            Shape("M602,1 H674",null,B("#FFE5A7"),6);
        }
        if(style==3)
        {
            Shape(outer,null,gold,1.7);
            Shape("M22,1 H105 C71,20 39,33 28,61 C9,110 48,154 94,189 H22 Q1,189 1,168 V22 Q1,1 22,1 Z",gold);
            Shape("M145,189 C270,158 447,188 540,179 C633,170 697,161 731,121 V168 Q731,189 710,189 Z",gold);
            Shape("M87,4 C55,25 22,46 24,85",null,B("#FFF0BC"),1.4);
        }
        if(style==4)
        {
            Shape("M16,3 H716 L729,16 V174 L716,187 H16 L3,174 V16 Z",null,gold,1.5);
            Shape("M4,50 V18 L18,4 H119 M613,186 H714 L728,172 V140",null,gold,7);
            Shape("M16,54 V23 L24,16 H124 M608,174 H708 L716,165 V136",null,B("#FFE1A1"),1);
            Shape("M149,4 H583 M149,186 H583",null,gold,.5);
        }
        var icon=new Canvas{Width=88,Height=88};
        var plate=new System.Windows.Shapes.Path{Data=Geometry.Parse(style==4?"M44,0 L82,22 V66 L44,88 L6,66 V22 Z":"M22,3 H66 Q85,3 85,22 V66 Q85,85 66,85 H22 Q3,85 3,66 V22 Q3,3 22,3 Z"),Fill=new LinearGradientBrush(Color.FromRgb(35,51,73),Color.FromRgb(8,20,39),70),Stroke=gold,StrokeThickness=2,Effect=new DropShadowEffect{Color=Colors.Black,BlurRadius=14,ShadowDepth=4,Opacity=.4}};
        icon.Children.Add(plate);
        var emblem=new System.Windows.Shapes.Path{Data=Geometry.Parse(multi?"M18,33 L44,18 L70,33 Z M22,37 H66 M26,40 V62 M38,40 V62 M50,40 V62 M62,40 V62 M20,66 H68 M17,71 H71":"M44,18 A26,26 0 1 1 43.99,18 M29,44 L40,55 L59,33 M19,62 L13,70 M69,62 L75,70"),Stroke=gold,StrokeThickness=2.4,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round};icon.Children.Add(emblem);
        Canvas.SetLeft(icon,style==3?38:24);Canvas.SetTop(icon,50);canvas.Children.Add(icon);
        // A separate watermark never overlaps the readable content surface.
        var watermark=new System.Windows.Shapes.Path{Data=Geometry.Parse(multi?"M0,28 L60,0 L120,28 M10,38 H110 M20,45 V125 M47,45 V125 M74,45 V125 M101,45 V125 M0,138 H120":"M60,0 A60,60 0 1 1 59.99,0 M28,60 L52,85 L96,34"),Stroke=gold,StrokeThickness=5,Opacity=.045};Canvas.SetLeft(watermark,594);Canvas.SetTop(watermark,28);canvas.Children.Add(watermark);
        var body=new StackPanel{Width=width-(style==3?174:157),Margin=new Thickness(0)};Canvas.SetLeft(body,style==3?150:132);Canvas.SetTop(body,multi?30:47);
        body.Children.Add(new TextBlock{Text=multi?"SGK Primleri":"SGK Kontrol Tutarı",Foreground=Brushes.White,FontSize=18,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,13)});
        if(!multi)body.Children.Add(new TextBlock{Text=data.SgkControlText,Foreground=Brushes.White,FontSize=30,FontWeight=FontWeights.SemiBold});
        else foreach(var item in new[]{("SGK Kişi Primi",data.EmployeeText),("SGK İşveren Payı",data.EmployerText)})
        {var line=new Grid{Margin=new Thickness(0,2,0,3)};line.ColumnDefinitions.Add(new ColumnDefinition());line.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});line.Children.Add(new TextBlock{Text=item.Item1,Foreground=B("#D4DEEC"),FontSize=17,VerticalAlignment=VerticalAlignment.Center});var number=new TextBlock{Text=item.Item2,Foreground=Brushes.White,FontSize=30,FontWeight=FontWeights.SemiBold,Margin=new Thickness(12,0,14,0)};Grid.SetColumn(number,1);line.Children.Add(number);body.Children.Add(line);}
        canvas.Children.Add(body);return canvas;
    }
}
