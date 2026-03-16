using System.Text;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int a = 10;
            //int b = 20;
            //Replace(ref a,ref b);
            //Console.WriteLine($"a: {a},b:{b}");

            //double a, b;
            //Circle(10,out a, out b);
            //Console.WriteLine("Area:" + a);
            //Console.WriteLine("C:" + b);

            //int a = 500;
            //Increase(ref a);
            //Console.WriteLine(a);

            //int n;
            //ReverseNumber(123, out n);
            //Console.WriteLine(n);

            string str = "BPA";
            ConcatString(ref str, "205");
            Console.WriteLine(str);  

        }

        public static void Replace(ref int a, ref int b)
        {
            a = a + b;
            b = a - b;
            a = a - b;
        }

        public static void Circle(double r, out double area, out double c)
        {
            area = 3 * r * r;
            c = 2 * 3 * r;
        }

        public static void Increase(ref int a)
        {
            a = a + (a * 10 / 100);
        }

        public static void ReverseNumber(int numbers, out int a)
        {
            a = 0;
            while (numbers != 0)
            {
                int b = numbers % 10;
                a = a * 10 + b;
                numbers = numbers / 10;
            }
        }

        public static void ConcatString(ref string a, params string[] b)
        {
            foreach(string item in b)
            {
                a+= item;
            }
        }

    }



}
