using System;
using System.Collections.Generic;
using System.Text;

namespace MindustryBoot.Types;

// JavaInfo 结构来源于 https://github.com/Round-Studio/OverrideLauncher.Core/blob/v2/src/OverrideLauncher.Core/Base/Entry/Info/Java/JavaInfo.cs
// 存在部分修改
public readonly struct JavaInfo : IEquatable<JavaInfo>
{
    public bool Is64bit {get; init;}
    public string? JavaPath {get; init;}
    public string? JavaType {get; init;}
    public string? JavaVersion {get; init;}
    public int MajorVersion {get; init;}

    public string? JavaFolder => JavaPath is null ? null : Path.GetDirectoryName(JavaPath);

    public bool Equals(JavaInfo other) =>
        Is64bit == other.Is64bit &&
        MajorVersion == other.MajorVersion &&
        string.Equals(JavaPath, other.JavaPath, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(JavaType, other.JavaType, StringComparison.Ordinal) &&
        string.Equals(JavaVersion, other.JavaVersion, StringComparison.Ordinal);

    public override bool Equals(object? obj) => obj is JavaInfo o && Equals(o);

    public override int GetHashCode() =>
        HashCode.Combine(Is64bit, MajorVersion, JavaPath, JavaType, JavaVersion);

    public override string ToString() =>
        $"{JavaVersion ?? "<unknown>"} - {JavaType ?? "<unknown>"} - {JavaPath ?? "<unknown>"}";
}
