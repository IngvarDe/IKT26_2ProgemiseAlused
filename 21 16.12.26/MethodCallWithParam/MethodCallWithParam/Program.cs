namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali teema");
            Console.WriteLine("1. Nimi ja vanus");
            Console.WriteLine("2. Liitmine");
            //Intro meetod tuleb esile kutsuda
            Program pro = new();

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine(pro.Intro("Mari", 18));
                Console.WriteLine(pro.Intro("Mart", 15));
                Console.WriteLine(pro.Intro("Märt", 63));
            }
            else if (choice == "2") 
            {
                Console.WriteLine("Sisesta kaks numbrit ja vajuta enter");
                int number1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Vajuta uuesti");
                int number2 = int.Parse(Console.ReadLine());

                int sum = pro.Adding(number1, number2);
                Console.WriteLine("kahe numbri liitmisel said: " + sum);
            }
            else 
            {
                Console.WriteLine("ERROR");
            }



            //kasutada if ja else, et kutsuda esile teine meetod, mis teeb liitmist
            //meetodi nimi on Adding
        }

        //tuleb kirjutada meetod nimega Intro, milles on parameetrid name ja age
        public string Intro(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age}";
        }

        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}
