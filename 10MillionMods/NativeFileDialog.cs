using System;
using System.Runtime.InteropServices;

namespace _10MillionMods;

/// <summary>Thin wrapper around the Win32 "Open file" common dialog.</summary>
internal static class NativeFileDialog
{
    private const int MaxPathChars = 1024;

    private const int FlagPathMustExist = 0x800;
    private const int FlagFileMustExist = 0x1000;
    private const int FlagNoChangeDir = 0x8;

    /// <summary>
    /// Shows the dialog. Returns the chosen path, or null if the user cancelled or the dialog failed
    /// (in which case <paramref name="errorCode"/> holds the common-dialog error, 0 for a plain cancel).
    /// </summary>
    public static string Open(string title, string filter, out int errorCode)
    {
        var fileBuffer = IntPtr.Zero;
        var filterPtr = IntPtr.Zero;
        var titlePtr = IntPtr.Zero;
        try
        {
            var bufferBytes = MaxPathChars * sizeof(char);
            fileBuffer = Marshal.AllocHGlobal(bufferBytes);
            for (var i = 0; i < bufferBytes; i++)
            {
                Marshal.WriteByte(fileBuffer, i, 0);
            }

            filterPtr = Marshal.StringToHGlobalUni(filter);
            titlePtr = Marshal.StringToHGlobalUni(title);

            var ofn = new OpenFileName
            {
                structSize = Marshal.SizeOf(typeof(OpenFileName)),
                owner = GetActiveWindow(),
                filter = filterPtr,
                file = fileBuffer,
                maxFile = MaxPathChars,
                title = titlePtr,
                flags = FlagFileMustExist | FlagPathMustExist | FlagNoChangeDir,
            };

            if (GetOpenFileName(ref ofn))
            {
                errorCode = 0;
                return Marshal.PtrToStringUni(fileBuffer);
            }

            errorCode = CommDlgExtendedError();
            return null;
        }
        finally
        {
            Marshal.FreeHGlobal(fileBuffer);
            Marshal.FreeHGlobal(filterPtr);
            Marshal.FreeHGlobal(titlePtr);
        }
    }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetOpenFileName(ref OpenFileName ofn);

    [DllImport("comdlg32.dll")]
    private static extern int CommDlgExtendedError();

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    // Field names mirror the native OPENFILENAMEW struct; the layout must not change.
    [StructLayout(LayoutKind.Sequential)]
    private struct OpenFileName
    {
        public int structSize;
        public IntPtr owner, instance, filter, customFilter;
        public int maxCustomFilter, filterIndex;
        public IntPtr file;
        public int maxFile;
        public IntPtr fileTitle;
        public int maxFileTitle;
        public IntPtr initialDir, title;
        public int flags;
        public short fileOffset, fileExtension;
        public IntPtr defExt, customData, hook, templateName, reserved;
        public int reserved2, flagsEx;
    }
}
