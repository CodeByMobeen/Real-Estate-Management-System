using System.Security.Cryptography;
using System.Text;

namespace RealEstateApp.BL;

public enum OtpVerificationResult
{
    Success,
    Wrong,
    Expired,
    TooManyAttempts
}

public sealed class OtpService
{
    private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(30);
    private readonly Dictionary<string, OtpEntry> active = new(StringComparer.OrdinalIgnoreCase);

    public string Generate(string userName)
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;
        active.TryGetValue(userName, out OtpEntry previous);
        if (previous?.LastSentAt is DateTimeOffset lastSentAt
            && lastSentAt.Add(ResendCooldown) > now)
        {
            throw new InvalidOperationException("Please wait before requesting another verification code.");
        }

        string code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        active[userName] = new OtpEntry
        {
            CodeHash = Hash(code),
            ExpiresAt = now.Add(CodeLifetime),
            LastSentAt = previous?.LastSentAt
        };
        return code;
    }

    public void MarkSent(string userName)
    {
        if (active.TryGetValue(userName, out OtpEntry entry) && entry.CodeHash != null)
            entry.LastSentAt = DateTimeOffset.UtcNow;
    }

    public void DiscardCode(string userName)
    {
        if (!active.TryGetValue(userName, out OtpEntry entry)) return;
        entry.CodeHash = null;
        entry.FailedAttempts = 0;
    }

    public OtpVerificationResult Verify(string userName, string code)
    {
        if (!active.TryGetValue(userName, out OtpEntry entry) || entry.CodeHash == null)
            return OtpVerificationResult.Expired;

        if (DateTimeOffset.UtcNow >= entry.ExpiresAt)
        {
            entry.CodeHash = null;
            return OtpVerificationResult.Expired;
        }

        byte[] candidateHash = Hash(code ?? string.Empty);
        if (!CryptographicOperations.FixedTimeEquals(candidateHash, entry.CodeHash))
        {
            entry.FailedAttempts++;
            if (entry.FailedAttempts >= 3)
            {
                entry.CodeHash = null;
                return OtpVerificationResult.TooManyAttempts;
            }
            return OtpVerificationResult.Wrong;
        }

        entry.CodeHash = null;
        return OtpVerificationResult.Success;
    }

    public DateTimeOffset? GetExpiresAt(string userName)
    {
        return active.TryGetValue(userName, out OtpEntry entry) && entry.CodeHash != null
            ? entry.ExpiresAt
            : null;
    }

    public TimeSpan GetResendCooldownRemaining(string userName)
    {
        if (!active.TryGetValue(userName, out OtpEntry entry) || !entry.LastSentAt.HasValue)
            return TimeSpan.Zero;

        TimeSpan remaining = entry.LastSentAt.Value.Add(ResendCooldown) - DateTimeOffset.UtcNow;
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    private static byte[] Hash(string code)
    {
        return SHA256.HashData(Encoding.UTF8.GetBytes(code));
    }

    private sealed class OtpEntry
    {
        public byte[] CodeHash { get; set; }
        public DateTimeOffset ExpiresAt { get; set; }
        public int FailedAttempts { get; set; }
        public DateTimeOffset? LastSentAt { get; set; }
    }
}
