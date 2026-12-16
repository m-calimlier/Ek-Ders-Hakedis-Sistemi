using System.IO;

namespace Hakedis.App;

public sealed partial class PaymentReportService
{
    public LaidOutReport PrepareTeacherDetails(string module,IReadOnlyList<TeacherDetailRow> rows)
    {
        const double width=842,height=595,margin=28,font=9;
        var widths=new double[]{113,113,106,222,116,116};
        var headers=new[]{"ÖĞRETMEN\nADI","ÖĞRETMEN\nSOYADI","T.C.\nKİMLİK NO","ÇALIŞTIĞI\nOKUL","İŞE BAŞLAMA\nTARİHİ","İŞTEN ÇIKIŞ\nTARİHİ"};
        var pages=new List<ReportPage>();ReportPage page=null!;double y=0;
        void Draw(string[][] values,double h,bool header=false)
        {
            var x=margin;
            for(var i=0;i<widths.Length;i++)
            {page.Cells.Add(new(x,y,widths[i],h,values[i],font,header,header,true));x+=widths[i];}
            y+=h;
        }
        void NewPage()
        {
            page=new(width,height);pages.Add(page);y=margin;
            page.Cells.Add(new(margin,y,width-2*margin,24,["ÖĞRETMEN DETAY LİSTESİ"],13,true));y+=24;
            var heading=Wrap(module,width-2*margin-6,10,true);
            var h=heading.Length*12.2+8;
            page.Cells.Add(new(margin,y,width-2*margin,h,heading,10,true));y+=h;
            page.Cells.Add(new(margin,y,width-2*margin,20,[$"{rows.Count} öğretmen · {DateTime.Now:dd.MM.yyyy HH:mm}"],9));y+=24;
            Draw(headers.Select((text,i)=>Wrap(text,widths[i]-8,font,true)).ToArray(),36,true);
        }
        NewPage();
        foreach(var row in rows)
        {
            var values=new[]{row.GivenName,row.FamilyName,row.IdentityNumber,row.School,row.StartDate,row.EndDate};
            var lines=values.Select((value,i)=>Wrap(value,widths[i]-8,font,false)).ToArray();
            // Split unusually long rows across pages without dropping text.
            var count=lines.Max(l=>l.Length);var offset=0;
            while(offset<count)
            {
                if(y+22>height-42)NewPage();
                var capacity=Math.Max(1,(int)((height-42-y-10)/(font*1.22)));
                var take=Math.Min(count-offset,capacity);
                Draw(lines.Select(l=>l.Skip(offset).Take(take).ToArray()).ToArray(),Math.Max(22,take*font*1.22+10));
                offset+=take;
                if(offset<count)NewPage();
            }
        }
        for(var i=0;i<pages.Count;i++)
            pages[i].Cells.Add(new(margin,height-32,width-2*margin,16,[$"{i+1} / {pages.Count}"],8));
        return new("Öğretmen Detayları.pdf",pages.ToArray());
    }

    public string ExportTeacherDetails(string module,IReadOnlyList<TeacherDetailRow> rows,string? outputRoot=null)
    {
        var root=Path.GetFullPath(outputRoot??DefaultOutputRoot);
        var safeModule=string.Concat(module.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c));
        var parent=Path.Combine(root,"Öğretmen Detayları",safeModule);
        var name=DateTime.Now.ToString("dd.MM.yyyy - HH.mm");
        var folder=Path.Combine(parent,name);
        for(var number=2;Path.Exists(folder) || Path.Exists(folder+".hazirlaniyor");number++)
            folder=Path.Combine(parent,$"{name} ({number})");
        return ExportDocuments([PrepareTeacherDetails(module,rows)],root,folder);
    }
}
