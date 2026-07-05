namespace HelloApp;

class Program
{
    static void greetWhite()
    {
        Console.WriteLine("hello white");
    }

    static void greetBlack()
    {
        Console.WriteLine("hello black");
    }

    static void SayHello()
    {
        Console.WriteLine("hello everyone");
    }

    static void Main(string[] args)
    {
        SayHello();
        greetBlack();
        greetWhite();
    }
}