
using System;

namespace Wpf_2
{
    // Класс куба, наследующий базовую геометрическую фигуру
    public class Cube : GeometricFigure
    {
        // Длина ребра куба
        public double Side { get; private set; }

        // Конструктор куба с вызовом конструктора родителя
        public Cube(double side) : base("Куб")
        {
            if (side <= 0 || double.IsNaN(side) || double.IsInfinity(side))
                throw new ArgumentOutOfRangeException(nameof(side));

            Side = side;
        }

        // Вычисление объёма куба
        public override double CalculateVolume()
        {
            return Math.Pow(Side, 3);
        }

        // Вычисление площади поверхности куба
        public override double CalculateSurfaceArea()
        {
            return 6 * Math.Pow(Side, 2);
        }

        // Переопределение виртуального метода родителя
        public override string GetDescription()
        {
            return "Куб с ребром " + Side;
        }

        // Перегрузка метода GetDescription родительского класса
        public string GetDescription(bool showFormula)
        {
            string description = GetDescription();

            if (showFormula)
            {
                description += "\nФормула объёма: V = a³";
                description += "\nФормула площади: S = 6a²";
            }

            return description;
        }
    }
}
