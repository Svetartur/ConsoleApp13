namespace ConsoleApp13
{
    class Program
    {
        public delegate void TestDelegate(string x);

        static void Red(string x)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(x);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Green(string x)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(x);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Blue(string x)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(x);
            Console.ForegroundColor = ConsoleColor.White;
        }
        static void Main()
        {
            TestDelegate td = Red; td += Green; td += Blue;

            td("Hello, World!");
        }


    }
}
