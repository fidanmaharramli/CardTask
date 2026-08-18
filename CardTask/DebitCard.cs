using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal sealed class DebitCard : Card
    {
        public DebitCard(int id, double balance, double bonus, string cardNumber, Bank bank)
            : base(id, balance, bonus, cardNumber, bank)
        {
        }

        public override bool WithDraw(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                return true;
            }

            return false;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Balance: {Balance}, Bonus: {Bonus}, CardNumber: {CardNumber}, Bank: {Bank}";
        }
    }
}
