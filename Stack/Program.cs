using System;

class Program
{
    static void Main(string[] args)
    {
        Stack stack = new Stack();
        stack.Push("Ivo");
        stack.Push("Ana");
        stack.Push("Bob");
        stack.Push("Iva");
        stack.Push("Kim");
        stack.Display();
        Console.WriteLine();

        try
        {
            while (true)
            {
                stack.Pop();         
                stack.Display();     
                Console.WriteLine();
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Stack is empty!");
        }

        Console.ReadKey();
    }
}
