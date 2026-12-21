using System;

namespace FigurasGeometricas
{
    /// <summary>
    /// Representa un círculo encapsulando su radio como tipo primitivo double.
    /// </summary>
    public class Circulo
    {
        private double _radio;

        public Circulo(double radio)
        {
            EstablecerRadio(radio);
        }

        public double Radio => _radio;

        public void EstablecerRadio(double radio)
        {
            if (radio <= 0)
                throw new ArgumentOutOfRangeException(nameof(radio), "El radio debe ser mayor que cero.");
            _radio = radio;
        }

        // CalcularArea es una función que devuelve un valor double;
        // calcula el área del círculo usando el campo encapsulado _radio.
        public double CalcularArea()
        {
            return Math.PI * _radio * _radio;
        }

        // CalcularPerimetro devuelve la longitud de la circunferencia (2 * pi * r).
        public double CalcularPerimetro()
        {
            return 2 * Math.PI * _radio;
        }
    }

    /// <summary>
    /// Representa un rectángulo encapsulando base y altura.
    /// </summary>
    public class Rectangulo
    {
        private double _base;
        private double _altura;

        public Rectangulo(double baseRect, double altura)
        {
            EstablecerDimensiones(baseRect, altura);
        }

        public double Base => _base;
        public double Altura => _altura;

        public void EstablecerDimensiones(double baseRect, double altura)
        {
            if (baseRect <= 0 || altura <= 0)
                throw new ArgumentOutOfRangeException("Base y altura deben ser mayores que cero.");
            _base = baseRect;
            _altura = altura;
        }

        // CalcularArea devuelve base * altura en double.
        public double CalcularArea()
        {
            return _base * _altura;
        }

        // CalcularPerimetro devuelve 2 * (base + altura) en double.
        public double CalcularPerimetro()
        {
            return 2 * (_base + _altura);
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("\n=== Figuras Geométricas ===");
            Console.WriteLine("Calculando área y perímetro de un círculo y un rectángulo.\n");

            var circulo = new Circulo(5.0);
            Console.WriteLine($"Círculo (r={circulo.Radio}): Área = {circulo.CalcularArea():F2}, Perímetro = {circulo.CalcularPerimetro():F2}");
            
            var rectangulo = new Rectangulo(4.0, 6.5);
            Console.WriteLine();
            Console.WriteLine($"Rectángulo ({rectangulo.Base}x{rectangulo.Altura}): Área = {rectangulo.CalcularArea():F2}, Perímetro = {rectangulo.CalcularPerimetro():F2}\n");
        }
    }
}