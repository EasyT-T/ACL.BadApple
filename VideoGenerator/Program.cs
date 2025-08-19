namespace VideoGenerator;

using System.Diagnostics;

internal static class Program
{
    public static string FfmpegPath => "FFmpeg/ffmpeg.exe";

    public static string VideoPath => "FFmpeg/BadApple.mp4";

    public static string ImagePath => "Frames";

    public static string ImagePrefix => "frame";

    public static string GeneratorResultFile => "generator.result";

    public static async Task Main()
    {
        if (!File.Exists(FfmpegPath))
        {
            throw new FileNotFoundException("FFmpeg not found", FfmpegPath);
        }

        if (!File.Exists(VideoPath))
        {
            throw new FileNotFoundException("Video not found", VideoPath);
        }

        if (Directory.Exists(ImagePath))
        {
            Directory.Delete(ImagePath, true);
        }

        Directory.CreateDirectory(ImagePath);

        var startInfo = new ProcessStartInfo(FfmpegPath, $"-i {Path.GetFullPath(VideoPath)} {Path.GetFullPath($"{ImagePath}/{ImagePrefix}%d.png")}")
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
            WorkingDirectory = AppContext.BaseDirectory,
        };

        var process = Process.Start(startInfo);
        var result = string.Empty;

        if (process != null)
        {
            await process.WaitForExitAsync();
            result = await process.StandardOutput.ReadToEndAsync();
        }

        Console.WriteLine(result);

        if (!File.Exists($"{ImagePath}/{ImagePrefix}1.png"))
        {
            throw new Exception("ERROR: Bad Apple image doesn't exist");
        }

        startInfo.Arguments = $"-i {VideoPath} audio.mp3";
        process = Process.Start(startInfo);
        result = string.Empty;

        if (process != null)
        {
            await process.WaitForExitAsync();
            result = await process.StandardOutput.ReadToEndAsync();
        }

        Console.WriteLine(result);

        var i = 1;

        while (true)
        {
            var filename = $"{ImagePath}/{ImagePrefix}{i}.png";

            if (!File.Exists(filename))
            {
                break;
            }

            i++;
        }

        await File.WriteAllTextAsync(GeneratorResultFile, i.ToString());

        Console.WriteLine("SUCCESS");
    }
}