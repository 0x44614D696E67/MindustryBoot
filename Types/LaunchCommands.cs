using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using MindustryBoot.Expansion;

namespace MindustryBoot.Types;

/// <summary>
/// Java 启动命令的组件参数，用于拼装完整的 java 命令行。
/// </summary>
/// <remarks>
/// 字段顺序即拼装顺序：内置 vmArgs → 输出编码 → dataDir 属性 → extraVmArgs → -cp/jar/主类 → 内置游戏参数 → extraProgramArgs。
/// </remarks>
public struct JavaLaunchCommand
{
    /// <summary>Java 可执行文件路径。</summary>
    public string javaExe;

    /// <summary>待启动的 jar 路径（拼到 -cp 之后）。</summary>
    public string jarPath;

    /// <summary>主类全限定名。</summary>
    public string mainClass;

    /// <summary>存档目录，通过 -Dmindustry.data.dir 注入，必须排在 -cp 前。</summary>
    public string dataDir;

    /// <summary>内置 JVM 参数，排在最前；可被 extraVmArgs 覆盖。</summary>
    public IEnumerable<string>? vmArgs;

    /// <summary>用户额外 JVM 参数，排在最后，重复选项以它为准。</summary>
    public IEnumerable<string>? extraVmArgs;

    /// <summary>内置游戏参数（主类之后）。</summary>
    public IEnumerable<string>? programArgs;

    /// <summary>用户额外游戏参数，排在最后。</summary>
    public IEnumerable<string>? extraProgramArgs;
}
