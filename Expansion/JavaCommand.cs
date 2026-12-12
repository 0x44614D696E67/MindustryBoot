using System.Diagnostics;
using MindustryBoot.Types;

namespace MindustryBoot.Expansion;

public static class JavaCommand
{
    public static List<string> ToStringList(
        string javaExe, 
        string jarPath, 
        string mainClass, 
        string dataDir,
        IEnumerable<string>? vmArgs = null, 
        IEnumerable<string>? extraVmArgs = null,
        IEnumerable<string>? programArgs = null, 
        IEnumerable<string>? extraProgramArgs = null)
    {
        return (
            new JavaLaunchCommand{ 
                javaExe=javaExe, 
                jarPath=jarPath,
                mainClass=mainClass, 
                dataDir=dataDir, 
                vmArgs=vmArgs, 
                extraVmArgs=extraVmArgs, 
                programArgs=programArgs, 
                extraProgramArgs=extraProgramArgs 
            }
        ).ToStringList();
    }

    extension(JavaLaunchCommand source)
    {
        /// <summary>
        /// 将启动参数写入既有 <see cref="ProcessStartInfo"/>：设置 <c>FileName</c>，
        /// 清空并重新填充 <c>ArgumentList</c>（不使用 <c>Arguments</c> 字符串）。
        /// </summary>
        /// <param name="cmd">启动命令来源。</param>
        /// <param name="psi">目标进程配置，<c>FileName</c> 会被覆盖。</param>
        private void ApplyTo(ProcessStartInfo psi)
        {
            psi.FileName = source.javaExe;
            psi.ArgumentList.Clear();

            // BuildJavaCommand 返回 [javaExe, arg1, arg2, ...]，首元素是 FileName，跳过
            foreach (var arg in ToStringList(source:source).Skip(1))
            {
                psi.ArgumentList.Add(arg);
            }
        }

        public List<string> ToStringList()
        {
            var _ = new List<string> { source.javaExe };

            if (source.vmArgs != null)
                _.AddRange(source.vmArgs);

            _.AddRange("-Dfile.encoding=UTF-8");
            _.Add($"{"-Dmindustry.data.dir"}={source.dataDir}");

            if (source.extraVmArgs != null)
                _.AddRange(source.extraVmArgs);

            _.Add("-cp");
            _.Add(source.jarPath);
            _.Add(source.mainClass);

            if (source.programArgs != null)
                _.AddRange(source.programArgs);

            if (source.extraProgramArgs != null)
                _.AddRange(source.extraProgramArgs);

            return _;
        }

        /// <summary>
        /// 构造可直接交给 <see cref="Process.Start(ProcessStartInfo)"/> 的 <see cref="ProcessStartInfo"/>：
        /// <see cref="ProcessStartInfo.FileName"/> 为 java 可执行文件，其余参数进入 
        /// <see cref="ProcessStartInfo.ArgumentList"/>，由运行时负责各平台转义，无需手工加引号。
        /// </summary>
        /// <remarks>
        /// 参数顺序与命令行一致：内置 vmArgs → 输出编码 → -Dmindustry.data.dir → extraVmArgs
        /// → -cp → jarPath → mainClass → 内置游戏参数 → extraProgramArgs。<br/>
        /// 返回对象默认 <c>UseShellExecute = false</c>、<c>RedirectStandardOutput/Error = true</c>。
        /// </remarks>
        public ProcessStartInfo ToProcessStartInfo()
        {
            var psi = new ProcessStartInfo
            {
                FileName = source.javaExe,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            source.ApplyTo(psi);
            return psi;
        }
    }

    extension(List<string> source)
    {
        /// <summary>
        /// 将命令行片段按固定位置映射为 <see cref="JavaLaunchCommand"/>。
        /// </summary>
        /// <param name="source">
        /// 命令行片段，需至少 4 个元素：<br/>
        /// [0]=javaExe，[1]=jarPath，[2]=mainClass，[3]=dataDir，[4..]=vmArgs。
        /// </param>
        /// <returns>已填充前四个字段的启动命令；第 5 个元素起整体作为 <c>vmArgs</c>。</returns>
        /// <exception cref="IndexOutOfRangeException">source 元素不足 4 个</exception>
        public JavaLaunchCommand ToJavaLaunchCommand()
        {
            IEnumerable<string>? _ = null;
            if (source.Count > 4)
            {
                _ = source.Skip(4);
            }

            return new JavaLaunchCommand
            {
                javaExe = source[0],
                jarPath = source[1],
                mainClass = source[2],
                dataDir = source[3],
                vmArgs = _
            };
        }
    }
    
}
