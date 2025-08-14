//using System;

//namespace ConsoleApp2
//{
//    public class MyException : Exception
//    {
//        public MyException()
//        { }

//        public MyException(string message)
//            : base(message)
//        { }

//        public MyException(string message, Exception innerException)
//            : base(message, innerException)
//        { }
//    }

//    class Program
//    {
//        static void Main(string[] args)
//        {
//            try
//            {

//                throw new MyException("This is a custom exception message.");
//            }
//            catch (MyException ex)
//            {
//                Console.WriteLine($"Caught an exception: {ex.Message}");
//            }
//        }
//    }
//}


class Program
{
    static void Main(string[] args)
    {
        string input = "This is a test stringkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkkk.";

        try
        {
            CheckStringLength(input);
            Console.WriteLine("String length is valid.");
        }
        catch (StringLengthException ex)
        {
            Console.WriteLine($"Caught an exception: {ex.Message}");
        }
    }

    static void CheckStringLength(string str)
    {
        if (str.Length >= 50)
        {
            throw new StringLengthException("String length is 50 or more characters.");
        }
    }
}


internal class StringLengthException : Exception
{
    public StringLengthException()
    {
    }

    public StringLengthException(string? message) : base(message)
    {
    }

    public StringLengthException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}