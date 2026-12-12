namespace Hakedis.Contracts;

public sealed record ReportDetails(string Institution="",string Bank="",string PreparedBy="",string PreparedTitle="Şube Müdürü",
    string AuthorizedBy="",string AuthorizedTitle="İlçe Milli Eğitim Müdürü",string Treasurer="",string SickLeaveStatement="Hastalık izni kullanan personel yoktur", bool UseArrangingOfficer=false,
    string ArrangingBy="",string ArrangingTitle="")
{
    public (string,string,string)[] Signatures()=>UseArrangingOfficer
        ? [("Düzenleyen Görevli",ArrangingBy,ArrangingTitle),("Gerçekleştirme Görevlisi",PreparedBy,PreparedTitle)]
        : [("Gerçekleştirme Görevlisi",PreparedBy,PreparedTitle),("Harcama Yetkilisi",AuthorizedBy,AuthorizedTitle)];
}
public sealed record PersonnelMovement(int Previous,int Entered,int Exited,Guid[]? EnteredIds=null,string RuleVersion="");
