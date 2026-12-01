using System;
using System.Collections.Generic;
using System.Text;

namespace ApplesToApples.Cards
{
    public class CardManager : ICardManager<Card>
    {
        private List<Card> _cards = new List<Card>();
        private Random _random = new Random();

        public List<Card> GetRandomCards(int numberOfCards)
        {
            var randomCards = new List<Card>();
            
            for (int i = 0; i < numberOfCards; i++)
            {
                int index = _random.Next(_cards.Count);
                randomCards.Add(_cards[index]);
            }

            return randomCards;
        }

        public List<Card> RemoveRandomCards(int numberOfCards)
        {
            var randomCards = new List<Card>();
            
            for (int i = 0; i < numberOfCards; i++)
            {
                int index = _random.Next(_cards.Count);
                randomCards.Add(_cards[index]);
                _cards.RemoveAt(index);
            }

            return randomCards;
        }

        public void LoadCards(string filePath)
        {
            throw new NotImplementedException();
        }

        public void Shuffle()
        {
            throw new NotImplementedException();
        }
    }
}
