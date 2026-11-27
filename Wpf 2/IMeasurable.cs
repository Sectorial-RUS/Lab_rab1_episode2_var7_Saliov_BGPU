
namespace Wpf_2
{
    // Интерфейс вычисления характеристик геометрических фигур
    public interface IMeasurable
    {
        // Вычисление объёма
        double CalculateVolume();

        // Вычисление площади поверхности
        double CalculateSurfaceArea();
    }
}
