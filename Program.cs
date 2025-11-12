namespace Program
{
    class Program
    {
        void Main(string[] args)
        {
            Console.WriteLine("Add meg a dolgozatod eredményét: (%)");
            int a = Convert.ToInt32(Console.ReadLine());

            if (a <= 59)
            {
                Console.WriteLine("elégtelen");
            }
            else if (a >= 60 && a <= 69)
            {
                Console.WriteLine("elégséges");
            }
            else if (a >= 70 && a <= 79)
            {
                Console.WriteLine("közepes");
            }
            else if (a >= 80 && a <= 89)
            {
                Console.WriteLine("jó");
            }
            else
            {
                Console.WriteLine("jeles");
            }
        }
    }
}
