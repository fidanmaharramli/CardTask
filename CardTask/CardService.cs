using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal class CardService : ICardService
    {
        private static Card[] cards = new Card[0];

        public void AddCard(Card card)
        {
            for (int i = 0; i < cards.Length; i++)
            {
                if (cards[i].CardNumber == card.CardNumber)
                {
                    Console.WriteLine("Bu CardNumber artiq movcuddur");
                    return;
                }
            }
        }
    }
}
