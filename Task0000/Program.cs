namespace Task0000
{
    internal class Program
    {
        static void Main()
        {
            Apple apple = new Apple { Price = 1, Sort = "Red Delicious", VitaminA = 5, VitaminB = 3 };
            Pineapple pineapple = new Pineapple { Price = 2, Sort = "Hawaii", VitaminE = 4, VitaminD = 2 };
            Orange orange = new Orange { Price = 1, Sort = "Navel", VitaminC = 6 };

            Apple[] test = new Apple[] { apple };
            foreach (var item in test)
            {
                Console.WriteLine($"Price: {item.Price}, Sort: {item.Sort}, VitaminA: {item.VitaminA}, VitaminB: {item.VitaminB}");
            }
        }
    }
}
