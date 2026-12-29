using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Collects what is needed to reproduce a bug: where the player is, what is on the lawn and
// what went wrong recently. Opened from the pause menu, or with a three-finger tap anywhere.
// The report and a screenshot go to Documents/bug-reports, and the text to the clipboard.
public sealed class BugReport : MonoBehaviour
{
    private const int KeptErrors = 40;
    private const int KeptScreens = 30;

    private static BugReport instance;
    private static readonly Queue<string> errors = new Queue<string>();
    private static readonly Queue<string> screens = new Queue<string>();

    private string lastScreen;
    private float nextSample;
    private float frameSeconds = 1f / 60f;
    private float worstFrame;
    private bool gestureHeld;
    private bool capturing;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Install()
    {
        Application.logMessageReceived += Record;
        var host = new GameObject(nameof(BugReport));
        DontDestroyOnLoad(host);
        instance = host.AddComponent<BugReport>();
    }

    private static void Record(string message, string stack, LogType type)
    {
        if (type == LogType.Log || type == LogType.Warning) return;
        Keep(errors, $"{Clock()} {type}: {message}\n{stack}".TrimEnd(), KeptErrors);
    }

    private static void Keep(Queue<string> queue, string entry, int limit)
    {
        queue.Enqueue(entry);
        while (queue.Count > limit) queue.Dequeue();
    }

    private static string Clock() => DateTime.Now.ToString("HH:mm:ss");

    private void Update()
    {
        float delta = Time.unscaledDeltaTime;
        frameSeconds = Mathf.Lerp(frameSeconds, delta, 0.05f);
        worstFrame = Mathf.Max(worstFrame * 0.999f, delta);

        bool threeFingers = Input.touchCount >= 3;
        if (threeFingers && !gestureHeld) Capture();
        gestureHeld = threeFingers;

        if (Time.unscaledTime < nextSample) return;
        nextSample = Time.unscaledTime + 0.5f;
        string screen = OpenScreens();
        if (screen == lastScreen) return;
        lastScreen = screen;
        Keep(screens, $"{Clock()} {screen}", KeptScreens);
    }

    public static void Capture()
    {
        if (instance != null && !instance.capturing) instance.StartCoroutine(instance.Write());
    }

    private IEnumerator Write()
    {
        capturing = true;
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        string result;
        try
        {
            string folder = Path.Combine(Application.persistentDataPath, "bug-reports");
            Directory.CreateDirectory(folder);
            string name = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            string report = Describe();
            File.WriteAllText(name + ".txt", report);
            File.WriteAllBytes(name + ".png", picture.EncodeToPNG());
            GUIUtility.systemCopyBuffer = report;
            result = "Bug report saved and copied";
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            result = "Could not save the bug report";
        }
        Destroy(picture);
        InGameText.Instance?.ShowText(result, 3f, -400f);
        capturing = false;
    }

    private static string OpenScreens()
    {
        var names = FindObjectsOfType<BaseMenu>().Select(menu => menu.name.Replace("(Clone)", "")).ToList();
        names.Sort();
        string menus = names.Count > 0 ? string.Join(", ", names) : "no menu";
        var board = Board.Instance;
        return board == null ? menus
            : $"level {GameAPP.theBoardType}/{GameAPP.theBoardLevel} {board.sceneType}, {menus}";
    }

    private string Describe()
    {
        var report = new StringBuilder();
        report.AppendLine($"PvZ Fusion bug report {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine($"version {Application.version}, build {Application.buildGUID}");
        report.AppendLine($"device {SystemInfo.deviceModel}, {SystemInfo.operatingSystem}");
        report.AppendLine($"screen {Screen.width}x{Screen.height}, safe area {Screen.safeArea}, dpi {Screen.dpi}");
        report.AppendLine($"scene {SceneManager.GetActiveScene().name}, status {GameAPP.theGameStatus}, speed {GameAPP.gameSpeed}");
        report.AppendLine($"frame {frameSeconds * 1000f:0.0} ms average, {worstFrame * 1000f:0} ms worst recent");
        report.AppendLine($"open now: {OpenScreens()}");

        Section(report, "Lawn", DescribeBoard);
        Section(report, "Screens visited", text => { foreach (var entry in screens) text.AppendLine(entry); });
        Section(report, "Errors", text => { foreach (var entry in errors) text.AppendLine(entry); });
        return report.ToString();
    }

    // One broken section must not lose the rest of the report: it is written when things are wrong.
    private static void Section(StringBuilder report, string title, Action<StringBuilder> write)
    {
        report.AppendLine().AppendLine($"== {title}");
        try { write(report); }
        catch (Exception error) { report.AppendLine($"(unavailable: {error.Message})"); }
    }

    private static void DescribeBoard(StringBuilder text)
    {
        var board = Board.Instance;
        if (board == null) { text.AppendLine("not in a level"); return; }
        text.AppendLine($"sun {board.theSun}, wave {board.theWave}/{board.theMaxWave}, roof {board.boardTag.isRoof}, i-zombie {board.isIZ}");
        text.AppendLine($"bullets {FindObjectsOfType<Bullet>().Length}");
        foreach (var plant in FindObjectsOfType<Plant>())
            text.AppendLine($"plant {(MixData.PlantType)plant.thePlantType} ({plant.thePlantType}) "
                + $"column {plant.thePlantColumn} row {plant.thePlantRow} health {plant.thePlantHealth}");
        foreach (var zombie in FindObjectsOfType<Zombie>())
            text.AppendLine($"zombie {(ZombieType)zombie.theZombieType} ({zombie.theZombieType}) row {zombie.theZombieRow} "
                + $"at {(Vector2)zombie.transform.position} health {zombie.theHealth:0} status {zombie.theStatus}");
    }
}
