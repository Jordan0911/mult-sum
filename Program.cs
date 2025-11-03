   namespace mult_sum
   {   
        internal class Program
        {
            static bool Multcheck(int a, int b, int n)
            {
             
                if (n % a == 0 && n % b == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            static int Multsum(int x, int y, int m1, int m2)
            {
                int sum = 0;
                for (int i = x; i <= y; i++)
                {
                    if (Multcheck(m1, m2, i) == true)
                    {
                        sum += i;
                    }
                }
                return sum;
            }
            static void Main(string[] args)
            {
                int switcheroo = 0;
                Console.WriteLine("insert the interval to check ");
                int x = Convert.ToInt32(Console.ReadLine());
                int y = Convert.ToInt32(Console.ReadLine());
                if (x > y)
                {
                    switcheroo = y;
                    y = x;
                    x= switcheroo;
                }
                Console.WriteLine("insert the multiples");
                int m1 = Convert.ToInt32(Console.ReadLine());
                int m2 = Convert.ToInt32(Console.ReadLine());
            if (m1 == 0 || m2 == 0)
                {
                    Console.WriteLine("invalid value");
                }
            else
                Console.WriteLine(Multsum(x, y, m1, m2));
            }

        }
   }
