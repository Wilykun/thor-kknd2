using Android.Content;

namespace ThorKKND2;

/// Pencatat crash + breadcrumb aksi terakhir. Ditulis ke folder eksternal
/// aplikasi (Android/data/de.harmssi.thorkknd2/files/crash.log) supaya bisa
/// dilihat tanpa root. Breadcrumb dicatat SEBELUM perintah berisiko
/// (mis. perintah slot lobby) dijalankan, jadi crash native yang tidak bisa
/// ditangkap try/catch pun meninggalkan jejak aksi terakhir.
public static class ThorCrashLog
{
	static string? path;
	static readonly object Gate = new();

	public static string? LastSummary { get; private set; }

	public static void Init(Context context)
	{
		try
		{
			var dir = context.GetExternalFilesDir(null)?.AbsolutePath ?? context.FilesDir!.AbsolutePath;
			Directory.CreateDirectory(dir);
			path = Path.Combine(dir, "crash.log");

			// Ringkasan sesi sebelumnya untuk ditampilkan di overlay:
			// baris crash terakhir, atau breadcrumb terakhir bila sesi
			// sebelumnya berakhir tanpa penanda bersih.
			if (File.Exists(path))
			{
				var lines = File.ReadAllLines(path);
				var lastBad = Array.FindLastIndex(lines, l => l.Contains("CRASH") || l.Contains("breadcrumb"));
				var lastClean = Array.FindLastIndex(lines, l => l.Contains("sesi bersih"));
				if (lastBad > lastClean)
				{
					var last = lines[lastBad];
					LastSummary = last.Length > 140 ? last[..140] : last;
				}
			}

			Write("mulai sesi");
		}
		catch { /* pencatat tidak boleh ikut membunuh game */ }

		AppDomain.CurrentDomain.UnhandledException += (_, e) =>
			Write($"CRASH unhandled: {e.ExceptionObject}");
		TaskScheduler.UnobservedTaskException += (_, e) =>
		{
			Write($"CRASH task: {e.Exception}");
			e.SetObserved();
		};
	}

	public static void Breadcrumb(string message) => Write($"breadcrumb: {message}");

	public static void MarkCleanExit() => Write("sesi bersih");

	static void Write(string message)
	{
		if (path == null)
			return;

		try
		{
			lock (Gate)
			{
				// Jaga ukuran log tetap kecil.
				if (File.Exists(path) && new FileInfo(path).Length > 256 * 1024)
					File.WriteAllText(path, "");
				File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}\n");
			}
		}
		catch { }
	}
}
