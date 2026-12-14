using System.Collections.Concurrent;

namespace AuraMouse;

/// A short record of every time this computer's own mouse and keyboard stopped or started working
/// here (crossing over, coming back, a silent computer, the emergency shortcut), so if the mouse
/// ever gets stuck again the file says why. Lines are written on a thread of their own: the mouse
/// hook mustn't wait for the disk.
internal static class StateLog
{
    const long MaxBytes = 512 * 1024;

    static readonly string FilePath = Path.Combine(App.DataFolder, "state.log");
    static readonly BlockingCollection<string> Lines = new(1000);

    static StateLog()
    {
        var writer = new Thread(Write) { IsBackground = true, Name = "Aura Mouse log" };
        writer.Start();
    }

    public static void Add(string line) =>
        Lines.TryAdd($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}  {line}");

    static void Write()
    {
        foreach (var line in Lines.GetConsumingEnumerable())
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                var info = new FileInfo(FilePath);
                if (info.Exists && info.Length > MaxBytes) File.Move(FilePath, FilePath + ".old", overwrite: true);
                File.AppendAllText(FilePath, line + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
