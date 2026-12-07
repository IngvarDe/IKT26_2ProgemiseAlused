namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");

            //teha menüü, kus on neli valikut
            //for loop, while loop, liitmine ja vanuse küsimine
            //Kui teed ühe valiku, siis viib vastava meetodi juurde
            //kasutada if ja else
            Console.WriteLine("1. For loop");
            Console.WriteLine("2. While loop");
            Console.WriteLine("3. Liitmine");
            Console.WriteLine("4. Vanus küsimine");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                ForLoop();
            }
            else if (choice == "2")
            {
                WhileLoop();
            }
            else if (choice == "3")
            {
                AddTwoNumbers();
            }
            else if (choice == "4")
            {
                AskAge();
            }
            else
            {
                Console.WriteLine("ERROR");
            }

        }

        static void ForLoop()
        {
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("tere tulemast for loop");
            }
        }

        static void WhileLoop()
        {
            int i = 0;

            do
            {
                Console.WriteLine("While loop");
                i++;
            } while (i < 3);
        }

        static void AddTwoNumbers()
        {
            Console.WriteLine("Numbrite liitmine");
            Console.WriteLine("Sisesta esimene number");
            int firstNr = int.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta teine number");
            int secondNr = int.Parse(Console.ReadLine());

            Console.WriteLine("Vastus: " + (firstNr + secondNr));
        }

        static void AskAge()
        {
            Console.WriteLine("Sisesta enda vanus");
            string yourAge = Console.ReadLine();
            Console.WriteLine("Sinu vanus on " + yourAge);
        }
    }
}
