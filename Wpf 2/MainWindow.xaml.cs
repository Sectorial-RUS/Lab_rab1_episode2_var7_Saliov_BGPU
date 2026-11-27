
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Wpf_2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Обработчик кнопки вычисления
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            // Получение выбранной фигуры
            string selectedFigure =
                (FigureComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            // Проверка первого размера
            if (!double.TryParse(
                FirstValueTextBox.Text,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double firstValue) ||
                firstValue <= 0 ||
                double.IsInfinity(firstValue))
            {
                MessageBox.Show(
                    "Введите корректное положительное значение стороны или радиуса.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                FirstValueTextBox.Focus();
                return;
            }

            GeometricFigure figure;

            // Создание выбранной геометрической фигуры
            switch (selectedFigure)
            {
                case "Куб":
                    figure = new Cube(firstValue);
                    break;

                case "Конус":
                    if (!double.TryParse(
                        SecondValueTextBox.Text,
                        NumberStyles.Float,
                        CultureInfo.CurrentCulture,
                        out double height) ||
                        height <= 0 ||
                        double.IsInfinity(height))
                    {
                        MessageBox.Show(
                            "Введите корректную положительную высоту конуса.",
                            "Ошибка ввода",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);

                        SecondValueTextBox.Focus();
                        return;
                    }

                    figure = new Cone(firstValue, height);
                    break;

                case "Тетраэдр":
                    figure = new Tetrahedron(firstValue);
                    break;

                default:
                    MessageBox.Show("Выберите геометрическую фигуру.");
                    return;
            }

            // Демонстрация работы интерфейса
            IMeasurable measurable = figure;

            double volume = measurable.CalculateVolume();
            double surfaceArea = measurable.CalculateSurfaceArea();

            // Вызов виртуального метода через базовый класс
            string description = figure.GetDescription();

            // Демонстрация перегрузки метода для куба
            if (figure is Cube cube)
            {
                description = cube.GetDescription(true);
            }

            // Вывод результатов
            ResultText.Text =
                description + "\n\n" +
                "Объём: " + volume.ToString("F3") + "\n" +
                "Площадь поверхности: " + surfaceArea.ToString("F3");
        }
    }
}
