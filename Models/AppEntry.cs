using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Omnis.Models
{
    public class AppEntry
    {
        public string Name { get; set; } = "";
        public string ShortcutPath { get; set; } = "";
        public string? TargetPath { get; set; }
        public string? IconPath { get; set; }
    }
}
