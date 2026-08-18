using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal interface ICardService
    {
        void AddCard(Card card);

        Card SearchCard(string cardNumber);
    }
}
