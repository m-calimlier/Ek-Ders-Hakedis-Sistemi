using Hakedis.Contracts;
namespace Hakedis.Storage;
// Eski görevler ayrı, kalıcı havuzda saklanır; yeniden görevlendirme geçmiş bordroları değiştirmez.
public sealed class TeacherPoolStore(string root)
{
    private string PathName=>Path.Combine(root,"GecmisOgretmenler.json");
    private const string Rule="ogretmen-havuzu.v1";
    public TeacherRecord[] History()=>File.Exists(PathName)?new JsonDraftStore().Load<TeacherRecord[]>(PathName,ModuleId.TemelEgitim,Rule).Data:[];
    public static bool IsPast(TeacherRecord teacher,DateTime today)=>teacher.EndDate is DateTime end && end.Date<new DateTime(today.Year,today.Month,1);
    public void ArchiveCompleted(string catalog,DateTime today)
        =>RememberMany(new TeacherDirectory(catalog).ReadCanonical().Where(t=>IsPast(t,today)));
    public void Remember(TeacherRecord teacher)=>RememberMany([teacher]);
    private void RememberMany(IEnumerable<TeacherRecord> teachers)
    {
        var candidates=teachers.ToArray();if(candidates.Length==0)return;
        Directory.CreateDirectory(root);using var held=new FileStream(PathName+".transaction.lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
        var records=History();var known=records.Select(t=>System.Text.Json.JsonSerializer.Serialize(t)).ToHashSet(StringComparer.Ordinal);
        var additions=candidates.Where(t=>known.Add(System.Text.Json.JsonSerializer.Serialize(t))).ToArray();if(additions.Length==0)return;
        new JsonDraftStore().Save(PathName,new DraftDocument<TeacherRecord[]>(1,ModuleId.TemelEgitim,Rule,DateTimeOffset.UtcNow,records.Concat(additions).ToArray()));
    }
    public IReadOnlyList<TeacherRecord> Read(string catalog)
    {
        var current=new TeacherDirectory(catalog).ReadCanonical();var archived=new PaymentArchiveStore(root).ReadAvailable(out _).SelectMany(a=>a.Document.Data.Rows.Select(r=>r.Teacher));
        return current.Concat(History()).Concat(archived).GroupBy(t=>(t.Id,t.StartDate,t.ModuleId,t.School)).Select(g=>g.First()).OrderBy(t=>t.FullName).ToArray();
    }
}
