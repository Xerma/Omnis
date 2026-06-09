using Omnis.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Omnis.Scripts.Services
{
    public static class AppDiscoveryService
    {
        //TODO: JSON file for user-defined blacklist entries
        private static readonly string[] Blacklist =
        {
            "Uninstall",
            "Readme",
            "Help",
            "Setup",
            "Install"
        };

        public static HashSet<AppEntry> GetInstalledApps()
        {
            var apps = new HashSet<AppEntry>();

            apps.UnionWith(GetStartMenuApps());

            // more methods

            return apps;
        }

        private static HashSet<AppEntry> GetStartMenuApps()
        {
            var apps = new HashSet<AppEntry>();
            var startMenuFolders = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu)
            };

            foreach (var folder in startMenuFolders)
            {
                if (!Directory.Exists(folder))
                    continue;

                var shortcuts = Directory.GetFiles(
                    folder,
                    "*.lnk",
                    SearchOption.AllDirectories);

                foreach (var shortcut in shortcuts)
                {
                    var appName = Path.GetFileNameWithoutExtension(shortcut);

                    if (IsBlacklisted(appName))
                        continue;

                    apps.Add(new AppEntry
                    {
                        Name = appName,
                        ShortcutPath = shortcut,
                        TargetPath = null, // Optionally, resolve the target path from the .lnk file
                        IconPath = null // Optionally, resolve the icon path from the .lnk file
                    });
                }
            }
            return apps;
        }

        private static bool IsBlacklisted(string appName)
        {
            return Blacklist.Any(term => appName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
    }
}
