using System;

class Program
{
    static void Main()
    {

        Console.WriteLine("Ingrese la temperatura en grados celsius: ");
        double temperatura = Convert.ToDouble(Console.ReadLine());

        if (temperatura < 15 )
        {
            Console.WriteLine("Clima frio.");
        }
        else if (temperatura > 15 & temperatura < 28)
        {
            Console.WriteLine("Clima templado.");
        }
        else
        {
            Console.WriteLine("Clima calido.");
        }

        Console.ReadKey();
    }
}
