namespace Upr_22_12_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter n > 0: ");
            int n;
            do
            {
                n = int.Parse(Console.ReadLine());
                if (n <= 0)
                {
                    Console.WriteLine("Invalid input. Please enter a positive integer.");
                }
            } 
            while (n <= 0);

            //s = 1 - 1/2 + 1/3 - 1/4 +  ... + (-1)^(n-1) * 1/n)

            double s1 = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0)
                {
                    s1 -= 1.0 / i;
                }
                else
                {
                    s1 += 1.0 / i;
                }
            }
            Console.WriteLine($"The sum is: {Math.Round(s1, 2)}");

            //s = 1 + 1/2 - 2/3 + 1/4 + 1/5 - 2/6+ ... + a/n
            double s2 = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 3 == 0)
                {
                    s2 -= 2.0 / i;
                }
                else
                {
                    s2 += 1.0 / i;
                }
            }
            Console.WriteLine($"The sum is: {Math.Round(s2, 2)}");

            //sum of all three digit numbers that are divisible by 7
            int sum = 0;
            for (int i = 100; i <= 999; i++)
            {
                if (i % 7 == 0)
                {
                    sum += i;
                }
            }
            Console.WriteLine($"The sum of all three-digit numbers divisible by 7 is: {sum}");

            //all three digit numbers that sum of digits is 15
            int sum2 = 0;
            for (int i = 100; i <= 999; i++)
            {
                int digitSum = (i / 100) + ((i / 10) % 10) + (i % 10);
                if (digitSum == 15)
                {
                    Console.WriteLine(i); 
                }
            }


            //the n-th Fibonacci number, 3<n<15
            Console.Write("Enter n (3 < n < 15): ");
            int n2;
            do
            {
                n2 = int.Parse(Console.ReadLine());
                if (n2 <= 3 || n2 >= 15)
                {
                    Console.WriteLine("Invalid input. Please enter an integer between 4 and 14.");
                }
            }
            while (n2 <= 3 || n2 >= 15);

            int fib = 0;
            int prev = 1;   //first Fibonacci number
            int curr = 1;   //second Fibonacci number
            for (int i = 3; i <= n2; i++)
            {
                fib = prev + curr;
                prev = curr;
                curr = fib;
            }
            Console.WriteLine($"The {n2}-th Fibonacci number is: {fib}");

        }
    }
}
