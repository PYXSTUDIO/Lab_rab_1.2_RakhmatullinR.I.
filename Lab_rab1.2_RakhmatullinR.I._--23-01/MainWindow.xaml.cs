using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeSquareParameters();
            AppendToConsole("Приложение запущено. Выберите фигуру для расчетов.");
        }

        private void ShapeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (ParametersPanel != null)
            {
                ParametersPanel.Children.Clear();

                if (rbEllipse.IsChecked == true)
                {
                    InitializeEllipseParameters();
                }
                else if (rbSquare.IsChecked == true)
                {
                    InitializeSquareParameters();
                }
                else if (rbTrapezoid.IsChecked == true)
                {
                    InitializeTrapezoidParameters();
                }
            }
        }

        private void InitializeEllipseParameters()
        {
            AddParameterField("Большая полуось:", "tbMajorAxis", "5");
            AddParameterField("Малая полуось:", "tbMinorAxis", "3");
        }

        private void InitializeSquareParameters()
        {
            AddParameterField("Длина стороны:", "tbSide", "4");
        }

        private void InitializeTrapezoidParameters()
        {
            AddParameterField("Основание 1:", "tbBase1", "6");
            AddParameterField("Основание 2:", "tbBase2", "4");
            AddParameterField("Высота:", "tbHeight", "3");
        }

        private void AddParameterField(string label, string name, string defaultValue)
        {
            var stackPanel = new StackPanel { Margin = new Thickness(0, 5, 0, 5) };

            var textBlock = new TextBlock
            {
                Text = label,
                Margin = new Thickness(0, 0, 0, 2)
            };

            var textBox = new TextBox
            {
                Name = name,
                Text = defaultValue,

            };
            textBox.PreviewTextInput += NumericTextBox_PreviewTextInput;
            textBox.PreviewKeyDown += TextBox_PreviewKeyDown;

            
            stackPanel.Children.Add(textBlock);
            stackPanel.Children.Add(textBox);
            ParametersPanel.Children.Add(stackPanel);
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IShape shape = null;

                if (rbEllipse.IsChecked == true)
                {
                    shape = CreateEllipse();
                }
                else if (rbSquare.IsChecked == true)
                {
                    shape = CreateSquare();
                }
                else if (rbTrapezoid.IsChecked == true)
                {
                    shape = CreateTrapezoid();
                }

                if (shape != null)
                {
                    DisplayResults(shape);
                    DemonstrateMethods(shape);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Ellipse CreateEllipse()
        {
            double majorAxis = GetParameterValue("tbMajorAxis", "Большая полуось");
            double minorAxis = GetParameterValue("tbMinorAxis", "Малая полуось");

            return new Ellipse(majorAxis, minorAxis);
        }

        private Square CreateSquare()
        {
            double side = GetParameterValue("tbSide", "Длина стороны");
            return new Square(side);
        }

        private Trapezoid CreateTrapezoid()
        {
            double base1 = GetParameterValue("tbBase1", "Основание 1");
            double base2 = GetParameterValue("tbBase2", "Основание 2");
            double height = GetParameterValue("tbHeight", "Высота");

            return new Trapezoid(base1, base2, height);
        }
        private double GetParameterValue(string textBoxName, string parameterName)
        {

            foreach (var child in ParametersPanel.Children.OfType<StackPanel>())
            {
                foreach (var textBox in child.Children.OfType<TextBox>())
                {
                    if (textBox.Name == textBoxName)
                    {
                        if (string.IsNullOrWhiteSpace(textBox.Text))
                            throw new ArgumentException($"{parameterName} не может быть пустым");

                        if (!double.TryParse(textBox.Text.Trim(), out double value) || value <= 0)
                            throw new ArgumentException($"{parameterName} должно быть положительным числом");

                        return value;
                    }
                }
            }

            throw new ArgumentException($"Поле {parameterName} не найдено");
        }

        private void DisplayResults(IShape shape)
        {
            string result = $"Фигура: {shape.Name}\n" +
                           $"Площадь: {shape.CalculateArea():F2}\n" +
                           $"Периметр: {shape.CalculatePerimeter():F2}";

            tbResult.Text = result;
        }

        private void DemonstrateMethods(IShape shape)
        {
            AppendToConsole("\n=== Демонстрация методов ===");

            AppendToConsole($"Интерфейс IShape: {shape.Name}");

            if (shape is ShapeBase shapeBase)
            {
                AppendToConsole("Вызов виртуального метода DisplayInfo():");
                shapeBase.DisplayInfo();
            }

            if (shape is Square square)
            {
                AppendToConsole($"Перегруженный метод: {square.GetDescription()}");
                AppendToConsole($"Переопределенный ToString(): {square}");
            }

            AppendToConsole("=== Завершение демонстрации ===\n");
        }

        private void AppendToConsole(string message)
        {
            tbConsole.Text += $"{DateTime.Now:HH:mm:ss} - {message}\n";
            tbConsole.ScrollToEnd();
        }

        private void NumericTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var textBox = (TextBox)sender;
            string newText = textBox.Text.Insert(textBox.SelectionStart, e.Text);

            if (!System.Text.RegularExpressions.Regex.IsMatch(e.Text, @"^[0-9\.\-]$") ||
                (e.Text == "-" && textBox.Text.Length > 0) ||
                (e.Text == "." && textBox.Text.Contains(".")))
            {
                e.Handled = true;
                return;
            }

            if (!double.TryParse(newText, out double result) && newText != "-" && newText != ".")
            {
                e.Handled = true;
            }
        }


        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
    }
}