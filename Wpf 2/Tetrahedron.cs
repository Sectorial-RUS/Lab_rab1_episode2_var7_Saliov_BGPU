
using System;

namespace Wpf_2
{
    // Класс правильного тетраэдра
    public class Tetrahedron : GeometricFigure
    {
        // Длина ребра тетраэдра
        public double Side { get; private set; }

        // Конструктор тетраэдра
        public Tetrahedron(double side) : base("Правильный тетраэдр")
        {
            if (side <= 0 || double.IsNaN(side) || double.IsInfinity(side))
                throw new ArgumentOutOfRangeException(nameof(side));

            Side = side;
        }

        // Вычисление объёма тетраэдра
        public override double CalculateVolume()
        {
            return Math.Pow(Side, 3) / (6 * Math.Sqrt(2));
        }

        // Вычисление площади поверхности тетраэдра
        public override double CalculateSurfaceArea()
        {
            return Math.Sqrt(3) * Math.Pow(Side, 2);
        }
    }
}
