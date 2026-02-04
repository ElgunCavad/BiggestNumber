namespace BiggestArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 3, 7, 14, 25, 19, 32, 45 };

            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];


                }
            }

            Console.WriteLine(max);

        }
    }
}
