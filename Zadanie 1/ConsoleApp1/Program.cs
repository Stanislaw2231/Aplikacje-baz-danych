
namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            Console.WriteLine("średnia = " + ObliczSrednia(numbers));
            Console.WriteLine("max = " + GetMax(numbers) );
        }

        static double ObliczSrednia(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return 0;

            return nums.Average();
        }

        static double GetMax(int[] nums)
        {
            if (nums == null || nums.Length == 0)
                return 0;

            return nums.Max();
        }
    }
}