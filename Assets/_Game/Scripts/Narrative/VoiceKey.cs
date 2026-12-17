using System.Security.Cryptography;
using System.Text;

namespace SignalState.Narrative
{
    /// <summary>Purpose: the stable key of a spoken story line, used to find its voice clip without line IDs in the Ink files.</summary>
    /// <remarks>Notes: must match <c>Tools/audio/vo_manifest.py</c>: sha1(norm(speaker) + "|" + norm(text)), first 12 hex digits, where norm keeps only lowercase a–z and 0–9. Editing a line's words changes its key (the clip must be re-recorded anyway).</remarks>
    public static class VoiceKey
    {
        public static string For(string speaker, string text)
        {
            using (var sha = SHA1.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(Norm(speaker) + "|" + Norm(text)));
                var sb = new StringBuilder(12);
                for (int i = 0; i < 6; i++) sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }

        private static string Norm(string s)
        {
            var sb = new StringBuilder(s?.Length ?? 0);
            if (s != null)
                foreach (char ch in s.ToLowerInvariant())
                    if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9')) sb.Append(ch);
            return sb.ToString();
        }
    }
}
