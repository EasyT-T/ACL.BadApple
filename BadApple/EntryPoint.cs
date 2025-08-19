namespace BadApple;

using System.Collections;
using System.Diagnostics;
using System.Reflection;
using ACL.Feature;
using ACL.Loader;
using ACL.Managed.ScriptObject;

internal class EntryPoint : Plugin
{
    public static string AddonPath => "addons/badapple";

    public static string AudioPath => Path.Combine(AddonPath, "audio.mp3");

    public static string ImagePrefix => "frame";

    public static string GeneratorResultFile => "BadApple/generator.result";

    public static double VideoFrameRate => 30.0;

    public static int FrameWidth => 480;

    public static int FrameHeight => 360;

    public override string Name => "Bad Apple!";

    private static TimeSpan WaitMilliseconds => TimeSpan.FromMilliseconds(1000.0 / VideoFrameRate);

    private static int totalFrames;

    private static readonly Dictionary<Player, IEnumerator> Playbacks = new Dictionary<Player, IEnumerator>();
    private static readonly List<Player> Finishes = [];

    public override void EnablePlugin()
    {
        var previous = Environment.CurrentDirectory;
        Environment.CurrentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;

        if (!File.Exists(GeneratorResultFile))
        {
            GlobalFunctions.Print("[Bad Apple] ERROR: Run VideoGenerator before run the plugin.");
            return;
        }

        totalFrames = int.Parse(File.ReadAllText(GeneratorResultFile));

        this.EventManager.PlayerUpdate += OnPlayerUpdate;

        Environment.CurrentDirectory = previous;
    }

    private static void OnPlayerUpdate(Player player)
    {
        if (Finishes.Contains(player))
        {
            return;
        }

        if (!Playbacks.TryGetValue(player, out var playback))
        {
            playback = Playback(player);
            Playbacks[player] = playback;
        }

        if (!playback.MoveNext())
        {
            Playbacks.Remove(player);
            Finishes.Add(player);
        }
    }

    private static IEnumerator Playback(Player player)
    {
        GlobalFunctions.Print("[Bad Apple] Start to processing video.");

        var stopwatch = new Stopwatch();

        ManagedAudio.Instance.PlaySoundForPlayer(player.Base, AudioPath);

        var playbackTimer = 0.0;
        var currentFrame = 1;
        var prevElements = new List<ManagedGuiElement>();
        var deleteStopwatch = Stopwatch.StartNew();
        var deltaTime = 0.0;

        while (currentFrame < totalFrames)
        {
            if (deleteStopwatch.ElapsedMilliseconds >= 100)
            {
                foreach (var element in prevElements)
                {
                    element.Remove();
                }

                prevElements.Clear();

                deleteStopwatch.Restart();
            }

            if (playbackTimer < WaitMilliseconds.TotalMilliseconds)
            {
                stopwatch.Restart();

                yield return 0;

                deltaTime = stopwatch.ElapsedMilliseconds;

                playbackTimer += deltaTime;
                continue;
            }

            var filename = $"{ImagePrefix}{currentFrame}.png";

            var newElement = ManagedGraphics.Instance.CreateImage(player.Base, $"{AddonPath}/{filename}", 0.5f, 0.5f,
                1.0f, 1.0f, true);
            newElement.Show();
            prevElements.Add(newElement);

            currentFrame++;

            playbackTimer -= deltaTime;
        }

        foreach (var element in prevElements)
        {
            element.Remove();
        }

        GlobalFunctions.Print("SUCCESS: Video finished.");
    }
}