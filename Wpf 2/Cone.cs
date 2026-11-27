
using System;

namespace Wpf_2
{
    // Класс конуса
    public class Cone : GeometricFigure
    {
        // Радиус основания
        public double Radius { get; private set; }

        // Высота конуса
        public double Height { get; private set; }

        // Конструктор конуса
        public Cone(double radius, double height) : base("Конус")
        {
            if (radius <= 0 || double.IsNaN(radius) || double.IsInfinity(radius))
                throw new ArgumentOutOfRangeException(nameof(radius));

            if (height <= 0 || double.IsNaN(height) || double.IsInfinity(height))
                throw new ArgumentOutOfRangeException(nameof(height));

            Radius = radius;
            Height = height;
        }

        // Вычисление объёма конуса
        public override double CalculateVolume()
        {
            return Math.PI * Math.Pow(Radius, 2) * Height / 3;
        }

        // Вычисление полной площади поверхности конуса
        public override double CalculateSurfaceArea()
        {
            double slantHeight = Math.Sqrt(
                Math.Pow(Radius, 2) + Math.Pow(Height, 2));

            return Math.PI * Radius * (Radius + slantHeight);
        }
    }
}
