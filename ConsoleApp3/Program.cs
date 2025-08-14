using ClassLibrary1;
namespace ConsoleApp3

{
    internal class Program
    {
        static void Main(string[] args)
        {

            Calculator calculator = new Calculator();
            int a = calculator.add(2, 4);
            int b = calculator.Mul(2, 4);

            Console.WriteLine($"addition {a}, multiplication {b}");

            caluclator1 caluclator1 = new caluclator1();
            int c = caluclator1.Div(4, 2);
            Console.WriteLine(c);

        }
    }
}
