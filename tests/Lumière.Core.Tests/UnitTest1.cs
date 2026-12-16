using Lumière.Core.Apps;

namespace Lumière.Core.Tests;

public class UnitTest1
{
    [Fact]
    public void TestParseDesktopEntryString()
    {
        string desktopEntry = """
            [Desktop Entry]
            Name=Rider 2026.3.1
            Exec="/var/home/milepower/.local/share/JetBrains/Toolbox/apps/rider/bin/rider" %u
            Version=1.0
            Type=Application
            Categories=Development;IDE;
            Terminal=false
            Icon=jetbrains-rider-9a989325-66e4-4bf8-8494-8618ebfb0ad6
            X-Icon-Path=/var/home/milepower/.local/share/icons/hicolor/scalable/apps/jetbrains-rider-9a989325-66e4-4bf8-8494-8618ebfb0ad6.svg
            X-Installed-Icon-Cache-Path=/var/home/milepower/.local/share/icons/hicolor
            X-Icon-Name-Before-Sanitization=jetbrains-rider-9a989325-66e4-4bf8-8494-8618ebfb0ad6.desktop.icon.svg
            Comment=All-in-one IDE for .NET and game development
            StartupWMClass=jetbrains-rider
            StartupNotify=true
            """;

        AppEntry? result = DesktopEntryParser.Parse(desktopEntry);

        Assert.NotNull(result);
        Assert.Equal("Rider 2026.3.1", result.Name);
        Assert.Equal(
            "\"/var/home/milepower/.local/share/JetBrains/Toolbox/apps/rider/bin/rider\" %u",
            result.Exec
        );
        Assert.Equal("All-in-one IDE for .NET and game development", result.Comment);
        Assert.Equal("jetbrains-rider-9a989325-66e4-4bf8-8494-8618ebfb0ad6", result.Icon);
    }

    [Fact]
    public void TestParseFile()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "TestFiles", "Test.desktop");
        AppEntry? result = DesktopEntryParser.Parse(File.ReadAllLines(path));
        Assert.NotNull(result);
        Assert.Equal("TestDesktop", result.Name);
        Assert.Equal("testexec", result.Exec);
        Assert.Equal("A cool test", result.Comment);
        Assert.Equal("AnIcon", result.Icon);
    }
}
