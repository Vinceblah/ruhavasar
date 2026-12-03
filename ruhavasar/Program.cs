namespace ruhavasar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mit veszel? ( zokni / póló / mindkettő)");
            string valasz = Console.ReadLine();

            if (valasz == "zokni" || valasz == "póló" || valasz == "mindkettő")
            {
                Console.WriteLine($"15-nél több terméket nem lehet egyidejűleg rendelni összesen, továbbá az érték nem lehet 0 vagy negatív!");
                int darab = Convert.ToInt32(Console.ReadLine());

                if (darab <= 0 || darab > 15)
                {
                    Console.WriteLine("Nem megfelelő darabszám.");
                    return;
                }

                else
                {
                    switch (valasz)
                    {
                        case "zokni":
                            Console.WriteLine("Adja meg a zokni méretét (35-46)");
                            Console.ReadLine();
                            break;

                    }
            } 
                
            else
            {
                Console.WriteLine("Érvénytelen választás.");
            }
        }
    }
}