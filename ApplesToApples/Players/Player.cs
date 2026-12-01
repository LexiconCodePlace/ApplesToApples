using ApplesToApples.Cards;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Players
{
    public class Player
    {
        public int Id { get; set; }
        public List<Card> Hand { get; set; } = new List<Card>();
        public Card? SelectedCard { get; set; } = null;
        public List<Card> WonCards { get; set; } = new List<Card>();
    }
}
