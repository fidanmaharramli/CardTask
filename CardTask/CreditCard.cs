using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal class CreditCard : Card
    {
        public double Limit { get; set; }
        public CreditCard(int id, double balance, double bonus, string cardNumber, string bank, double limit)
            : base(id, balance, bonus, cardNumber, bank)
        {
            Limit = limit;
        }
        public override bool WithDraw(double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            if (Limit >= amount - Balance)
            {
                Limit -= amount - Balance;
                Balance = 0;
                return true;

            }
                return false;
            
             public override string ToString()
        {
            return $"Id: {Id}, Balance: {Balance}, Bonus: {Bonus}, CardNumber: {CardNumber}, Bank: {Bank}, Limit: {Limit}";
        }
    }
    }
}
