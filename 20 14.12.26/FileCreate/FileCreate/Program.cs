namespace FileCreate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjutab faili läbi konsooli");

            //see on asukoht, kuhu fail salvestatakse
            string filePath = "C:/Users/ingva/Desktop/WriteToFile.txt";
            //siin on tekst, mis kirjutatkse faili
            string input = Console.ReadLine();

            //meetod, mis salvestab faili koos tekstiga
            File.WriteAllText(filePath, input);
        }
    }
}
