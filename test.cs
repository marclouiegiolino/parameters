using System;

namespace PARAMETER
{
    public class Test
    {
        public static void TestMain()
        {
            Console.WriteLine("Please enter Name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Please enter Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter Address: ");
            string address = Console.ReadLine();

            // Output the collected info
            Console.WriteLine("\n--- User Information ---");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Age: {age}");
            Console.WriteLine($"Address: {address}");
        }
    }
}
