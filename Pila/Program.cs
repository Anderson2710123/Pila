using System;

class Program
{
    static void Main(string[] args)
    {
        Pila p = new Pila();

        p.Push(5);
        p.Push(10);
        p.Push(15);

        Console.WriteLine("Pila actual:");
        Console.WriteLine(p.ToString());

        Console.WriteLine("Top: " + p.Top());

        Console.WriteLine("Pop: " + p.Pop());

        Console.WriteLine("Pila después de Pop:");
        Console.WriteLine(p.ToString());

        Console.WriteLine("Size: " + p.Size());

        Console.WriteLine("¿Está vacía?: " + p.Empty());
    }
}