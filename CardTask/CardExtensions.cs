using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal static class CardExtensions
    {
        public static string MaskCardNumber(this Card card)
        {
            return card.CardNumber.Substring(0, 4) + " **** **** " + card.CardNumber.Substring(12, 4);
        }

        public static bool ExpenseWithBonus(this Card card, double amount)
        {
            bool result = card.WithDraw(amount);

            if (result)
            
        }
    }
}