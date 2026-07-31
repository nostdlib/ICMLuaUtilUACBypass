using System;
using System.Runtime.InteropServices;

internal static class Ole32
{
    [DllImport("ole32.dll", EntryPoint = "CoInitialize")]
    public static extern int CoInitialize(IntPtr pvReserved);
    [DllImport("ole32.dll", EntryPoint = "CoUninitialize")]
    public static extern void CoUninitialize();
    [DllImport("ole32.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall, PreserveSig = true, EntryPoint = "CoGetObject")]
    public static extern int CoGetObject(string pszName, [In] BIND_OPTS3 pBindOptions, ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out ICMLuaUtil ppv);

    [Flags]
    public enum COINIT : uint
    {
        COINIT_APARTMENTTHREADED = 0x2,
        COINIT_MULTITHREADED = 0x0,
        COINIT_DISABLE_OLE1DDE = 0x4,
        COINIT_SPEED_OVER_MEMORY = 0x8
    }

}

[StructLayout(LayoutKind.Sequential)]
public class BIND_OPTS3
{
    private readonly int cbStruct;
    public int grfFlags;
    public int grfMode;
    public int dwTickCountDeadline;
    public int dwTrackFlags;
    public int dwClassContext;
    public int locale;
    public IntPtr pServerInfo;
    public IntPtr hwnd;

    public BIND_OPTS3()
    {
        cbStruct = Marshal.SizeOf(this);
    }
}
