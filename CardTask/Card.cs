using System;
using System.Collections.Generic;
using System.Text;

namespace CardTask
{
    internal abstract class Card
    {
        public int Id { get; set; }
        public double Balance { get; set; }
        public double Bonus { get; set; }
        public string CardNumber { get; set; }
        public string Bank { get; set; }
        public Card(int id, double balance, double bonus, string cardNumber, string bank)
        { 
            if (CardNumber.Length != 16)
            {
                throw new Exception("Card number 16 regemden ibaret olmalidi");
            }
            Id = id;
            Balance = balance;
            Bonus = bonus;
            CardNumber = cardNumber;
            Bank = bank;
        }
        public abstract bool WithDraw(double amount);
    }
}
