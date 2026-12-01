using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace ApplesToApples.Cards
{
    public interface ICardManager<TCard> where TCard : Card
    {
        /// <summary>
        /// Loads a collection of cards from a specified file path.
        /// </summary>
        /// <param name="filePath">The path to the file containing the card data.</param>
        void LoadCards(string filePath);

        /// <summary>
        /// Shuffle the cards in the deck that was loaded before
        /// </summary>
        void Shuffle();

        /// <summary>
        /// Get a number of random cards from the deck that was loaded before.
        /// Note that this method does not remove the cards from the deck.
        /// </summary>
        /// <param name="numberOfCards">The number of cards to retrieve.</param>
        /// <returns>A list of randomly selected cards.</returns>
        List<TCard> GetRandomCards(int numberOfCards);

        /// <summary>
        /// Remove a number of random cards from the deck that was loaded before.
        /// Note that this method removes the cards from the deck. 
        /// </summary>
        /// <param name="numberOfCards">The number of cards that were removed.</param>
        /// <returns>A list of randomly selected cards.</returns>
        List<TCard> RemoveRandomCards(int numberOfCards);
    }
}
