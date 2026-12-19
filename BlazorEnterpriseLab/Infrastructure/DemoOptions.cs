namespace BlazorEnterpriseLab.Infrastructure;

public sealed class DemoOptions
{
    public const string SectionName = "Demo";
    public string ApplicationName { get; set; } = "Blazor Enterprise Lab";
    public bool EnableDemoSeed { get; set; } = true;
}
