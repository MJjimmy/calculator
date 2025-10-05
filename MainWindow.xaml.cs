using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Mathcal;

namespace calculator
{
    public partial class MainWindow : Window
    {
        private readonly Calculator _calculator;

        public MainWindow()
        {
            InitializeComponent();
            _calculator = new Calculator();
        }

        private void Calculate(object sender, RoutedEventArgs e)
        {
            try
            {
                int firstNumber = int.Parse(FirstNumberTextBox.Text);
                int secondNumber = int.Parse(SecondNumberTextBox.Text);

                string operation = (sender as FrameworkElement)?.Name;
                int result = 0;

                switch (operation)
                {
                    case "AddButton":
                        result = _calculator.Add(firstNumber, secondNumber);
                        break;
                    case "SubtractButton":
                        result = _calculator.Subtract(firstNumber, secondNumber);
                        break;
                    case "MultiplyButton":
                        result = _calculator.Multiply(firstNumber, secondNumber);
                        break;
                    case "DivideButton":
                        result = _calculator.Divide(firstNumber, secondNumber);
                        break;
                }

                ResultTextBlock.Text = $"Result: {result}";
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Error: Please enter valid numbers!";
            }
            catch (DivideByZeroException ex)
            {
                ResultTextBlock.Text = ex.Message;
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Unexpected error: {ex.Message}";
            }
        }
    }
}
