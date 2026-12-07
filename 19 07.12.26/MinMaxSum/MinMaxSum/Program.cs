namespace MinMaxSum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("List numbers");

            int[] numbers = new int[10] { 1, 10, 15, 7, 22, 3, 35, 78, 34, 99 };

            //sorteerib numbrid alates väiksemast suuremani
            Array.Sort(numbers);
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("---------------------------------");
            //suureamst väiksemani
            Array.Reverse(numbers);
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }
        }
    }
}
