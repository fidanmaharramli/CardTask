namespace CardTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DebitCard debitCard = new DebitCard( 1, 1000, 0, "1234567890123456", Bank.ABB );

            CreditCard creditCard = new CreditCard(2, 500, 0, "9876543210987654", Bank.Kapital, 1000);
            Console.WriteLine(debitCard);
            Console.WriteLine(creditCard);
            Console.WriteLine(debitCard.MaskCardNumber());
            Console.WriteLine(creditCard.MaskCardNumber());
            Console.WriteLine(debitCard.WithDraw(200));

            Console.WriteLine(debitCard.Balance);
            CardService cardService = new CardService();
        }
    }
}
