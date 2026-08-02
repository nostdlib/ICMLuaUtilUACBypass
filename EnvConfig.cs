using System;
using System.Runtime.InteropServices;
using System.Text;

// The stager delivers pipeline config as ONE process env var with a random, per-build
// name holding base64( UTF8( "\x01" + values joined by NUL ) ). The name is meaningless to
// us — we scan the ordered process env block (GetEnvironmentStrings is the only
// ordered/positional accessor; the managed Environment API is unordered) for the value that
// decodes to the NUL-joined list, then index by the fixed pipeline contract:
//   [0]URL32 [1]URL64 [2]URLARM64 [3]CommandLine [4]ExecutablePath [5]Arguments [6]WorkingDirectory
internal static class EnvConfig
{
    private static readonly string[] _values = Load();

    public static string Get(int index)
    {
        return (index >= 0 && index < _values.Length) ? _values[index] : "";
    }

    private static string[] Load()
    {
        IntPtr block = GetEnvironmentStrings();
        if (block == IntPtr.Zero) return new string[0];
        try
        {
            long addr = block.ToInt64();
            int offset = 0;
            while (true)
            {
                string entry = Marshal.PtrToStringUni(new IntPtr(addr + offset));
                if (entry == null || entry.Length == 0) break;
                offset += (entry.Length + 1) * 2;
                int eq = entry.IndexOf('=');
                if (eq <= 0) continue;
                string[] found = TryDecode(entry.Substring(eq + 1));
                if (found != null) return found;
            }
        }
        catch { }
        finally { FreeEnvironmentStrings(block); }
        return new string[0];
    }

    private static string[] TryDecode(string value)
    {
        try
        {
            string s = Encoding.UTF8.GetString(Convert.FromBase64String(value));
            if (s.Length > 0 && s[0] == '\x01')
                return s.Substring(1).Split('\0');
            return null;
        }
        catch { return null; }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetEnvironmentStrings();

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool FreeEnvironmentStrings(IntPtr block);
}
