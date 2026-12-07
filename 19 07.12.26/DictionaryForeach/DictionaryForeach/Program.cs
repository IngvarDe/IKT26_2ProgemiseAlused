namespace DictionaryForeach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja foreach");

            //var on muutuja
            //miks on see vajalik
            //kui toimub andmete otsing, siis tavalises nimekirjas on
            //tuleb kogu nimekiri läbi otsida, aga Dictionary puhul
            //otsib esimese Key väärtuse abil ülesse ja on kiirem
            //Sobib nt toote ja hinna andmete kuvamiseks, riigikoodi või riigi nime 
            //hoidmiseks
            var domains = new Dictionary<string, string>()
            {
                //kaks muutujad on siin, esimene on Key ja teine on väärtus
                {"fi", "Finland"},
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };

            //kasutame foreachi
            int i = 0;
            foreach (var domain in domains)
            {
                i++;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {i}");
            }

            int j = 0;
            //negatiivsete numbrite poole loendus toimub
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}
