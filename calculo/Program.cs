using System;
using System.Globalization;

namespace calculo {
    internal class Program {
        static void Main(string[] args) {
           
            Retangulo ret;
            ret = new Retangulo();

            Console.WriteLine("Digite a altura do retângulo: ");
            ret.Altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine();

            Console.WriteLine("Digite a largura do retângulo: ");
            ret.Largura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine($"Área do retângulo: {ret.Area().ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Perímetro do retângulo: {ret.Perimetro().ToString("F2", CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Diagonal do retângulo: {ret.Diagonal().ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
