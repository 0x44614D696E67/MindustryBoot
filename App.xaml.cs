using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MindustryBoot.Expansion;
using MindustryBoot.Types;
using OverrideLauncher.Core.Classes.Utilities;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace MindustryBoot;
/// <summary>
/// 提供特定于应用的行为，以补充默认的应用程序类。
/// </summary>
public partial class App : Application
{
    private Window? _window;
    private FileSystemWatcher? _logWatcher;
    private long _lastLogSize = 0;

    /// <summary>
    /// 初始化单例应用程序对象。这是执行的第一行自编写代码，因此在逻辑上相当于 main() 或 WinMain().
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 当应用启动时触发。
    /// </summary>
    /// <param name="args">关于启动请求和流程的详细信息。</param>
    protected async override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();

        // TODO: 这里放java.exe
        var javaExePath = "C:\\Users\\Administrator\\Desktop\\Apps\\mindustry-windows-64-bit-unstable\\jre\\bin\\java.exe";
        var gameExePath = "C:\\Users\\Administrator\\Desktop\\Apps\\mindustry-windows-64-bit-unstable\\desktop.jar";

        var info = await JavaUtil.GetJavaInfoAsync(javaExePath);
        var _ = new JavaLaunchCommand
        {
            javaExe = javaExePath,
            jarPath = gameExePath,
            mainClass = "mindustry.desktop.DesktopLauncher",
            vmArgs = new List<string> { 
                "-Dhttps.protocols=TLSv1.2,TLSv1.1,TLSv1",
                "-XX:+ShowCodeDetailsInExceptionMessages" 
                },
        };

        Debug.WriteLine("__________");
        foreach (var item in _.ToStringList())
        {
            Debug.WriteLine(item);
        }
        Debug.WriteLine("__________");

        using Process process = new Process();
        var startInfo = _.ToProcessStartInfo();
        startInfo.Verb = "runas"; // 以管理员身份运行
        process.StartInfo = startInfo;
        process.Start();
        string output = process.StandardOutput.ReadToEnd(); // 获取输出
        process.WaitForExit();
        Debug.WriteLine(output);
    }
}
