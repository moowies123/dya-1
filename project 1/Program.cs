namespace project_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int smallPrice = 25;
            int largePrice = 35;
            double taxRate = 0.06;
            Console.WriteLine(" Enter number of small Rooms :");
            int smallRooms = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(" Enter number of large Rooms :");
            int largeRooms = Convert.ToInt32(Console.ReadLine());

            int cost = (smallPrice * smallRooms) + (largePrice * largeRooms);
            double tax = cost * taxRate;
            double totalCost = cost + tax;

            Console.WriteLine("Estimate for carpet cleaning service \n");
            Console.WriteLine($"Number of small Rooms : {smallRooms}");
            Console.WriteLine($"Number of large Rooms : {largeRooms}");
            Console.WriteLine($"Price per small room: {smallPrice}");
            Console.WriteLine($"Price per large room: {largePrice}");
            Console.WriteLine($"Cost: {cost}");
            Console.WriteLine($"Tax: {tax}");
            Console.WriteLine($"=================================");
            Console.WriteLine($"Total estimate: {totalCost}");
            Console.WriteLine("This estimate is valid for 30 days.");
        }
    }
}
