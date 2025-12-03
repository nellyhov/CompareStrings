namespace CompareStrings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = "Test";
            string b = "test";

            string aToLowerCase = a.ToLower();
            string bToLowerCase = b.ToLower();

            if (aToLowerCase.Equals(bToLowerCase))
            {
                Console.WriteLine("The strings are equal.");
            }
            else
            {
                Console.WriteLine("The strings are not equal.");
            }
        }
    }
}
