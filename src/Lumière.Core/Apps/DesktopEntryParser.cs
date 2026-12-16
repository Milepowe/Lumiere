namespace Lumière.Core.Apps;

public class DesktopEntryParser
{
    public static AppEntry? Parse(string desktopFile)
    {
        return Parse(desktopFile.Split("\n"));
    }

    public static AppEntry? Parse(IEnumerable<string> desktopFile)
    {
        string name = "";
        string exec = "";
        string icon = "";
        string comment = "";
        bool inDesktopEntry = false;

        foreach (string line in desktopFile)
        {
            if (line.Trim() == "[Desktop Entry]")
            {
                inDesktopEntry = true; // It's unnecessary to look at apps that don't have a desktop entry.
                continue;
            }

            if (inDesktopEntry)
            {
                if (line.StartsWith('[') && line.Trim().EndsWith(']'))
                {
                    inDesktopEntry = false;
                    continue;
                }

                if (line.StartsWith("Name="))
                {
                    name = line["Name=".Length..];
                    continue;
                }

                if (line.StartsWith("Exec="))
                {
                    exec = line["Exec=".Length..];
                    continue;
                }

                if (line.StartsWith("Icon="))
                {
                    icon = line["Icon=".Length..];
                    continue;
                }

                if (line.StartsWith("Comment="))
                {
                    comment = line["Comment=".Length..];
                    continue;
                }
            }
        }

        return new(icon, name, exec, comment);
    }
}
