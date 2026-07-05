namespace HelloApp;

class Program
{
    /// <summary>
    /// Функция, выводящая "hello white" в консоль
    /// </summary>
    static void greetWhite()
    {
        Console.WriteLine("hello white");
    }

    static void SayHello()
    {
        Console.WriteLine("hello everyone");
    }

    static void Main(string[] args)
    {
        SayHello();
    }
}