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

                string[] key = line.Trim().Split("=");

                switch (key[0])
                {
                    case "Name":
                        name = key[1];
                        break;

                    case "Exec":
                        exec = key[1];
                        break;

                    case "Icon":
                        icon = key[1];
                        break;

                    case "Comment":
                        comment = key[1];
                        break;

                    default:
                        continue;
                }
            }
        }

        return new(icon, name, exec, comment);
    }
}
