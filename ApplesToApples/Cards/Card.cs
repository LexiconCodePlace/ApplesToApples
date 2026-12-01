using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Cards
{
    /// <summary>
    /// A class to collect properties that are shared by all cards
    /// </summary>
    public class Card
    {
        public string SideText { get; set; } = string.Empty;
        public string BottomText { get; set; } = string.Empty;
    }
}
