using System;
using System.Collections.Generic;
using System.Text;

namespace Builder_Pattern
{
    public class Card
    {
        public string BackgroundImageName { get; set; }
        public string BackgroundColor { get; set; }
        public string TextColor { get; set; }
        public string FontFamily { get; set; }
        public List<string> TextLines { get; set; }
    }
}
