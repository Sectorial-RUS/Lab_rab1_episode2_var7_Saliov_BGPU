
namespace Wpf_2
{
    // Базовый абстрактный класс геометрической фигуры
    public abstract class GeometricFigure : IMeasurable
    {
        // Название фигуры
        public string Name { get; protected set; }

        // Конструктор базового класса
        protected GeometricFigure(string name)
        {
            Name = name;
        }

        // Абстрактный метод вычисления объёма
        public abstract double CalculateVolume();

        // Абстрактный метод вычисления площади поверхности
        public abstract double CalculateSurfaceArea();

        // Виртуальный метод описания фигуры
        public virtual string GetDescription()
        {
            return "Геометрическая фигура: " + Name;
        }
    }
}
