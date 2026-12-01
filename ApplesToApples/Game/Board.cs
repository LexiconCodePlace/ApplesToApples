using ApplesToApples.Cards;
using ApplesToApples.Players;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Game
{
    public class Board
    {
        public List<Player> Players { get; set; } = new List<Player>();
        public List <Card> TableRedCards { get; set; } = new List<Card>();

        public ICardManager<RedCard> RedCardManager { get; set; }
        public ICardManager<GreenCard> GreenCardManager { get; set; }
    }
}
