namespace Strategy_Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Start getting tickets!");
            
            var ticket = new Ticket(new NoDiscountStrategy());
            ticket.SetPrice(100);
            Console.WriteLine($"Ticket price: {ticket.GetPromotePrice()}");

            ticket.SetPromoteStrategy(new HalfDiscountStrategy());
            Console.WriteLine($"Ticket price: {ticket.GetPromotePrice()}");

            ticket.SetPromoteStrategy(new QuaterDiscountStrategy());
            Console.WriteLine($"Ticket price: {ticket.GetPromotePrice()}");
        }
    }
}
