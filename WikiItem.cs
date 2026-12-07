using System;
using System.Collections.Generic;
using System.Text;

namespace PixelStore
{
    public class WikiItem
    {
        public string Name { get; set; } = "";
        public string Stats { get; set; } = "";
        public string Description { get; set; } = "";
        public string Image { get; set; } = "";
        public string Rarity { get; set; } = "Unspecified";
        public string Category { get; set; } = "";
    }
}
