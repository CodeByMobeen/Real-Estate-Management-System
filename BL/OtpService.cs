namespace RealEstateApp.BL;

public class OtpService
{
    private readonly Dictionary<string, (string Code, DateTime Expires)> active = new(StringComparer.OrdinalIgnoreCase);
    private readonly Random random = new();
    public string Generate(string userName) { string code = random.Next(0, 1000000).ToString("D6"); active[userName] = (code, DateTime.Now.AddMinutes(5)); return code; }
    public bool Verify(string userName, string code)
    {
        if (!active.TryGetValue(userName, out var item) || item.Expires < DateTime.Now || item.Code != code) return false;
        active.Remove(userName); return true;
    }
}
