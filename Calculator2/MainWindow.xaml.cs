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

namespace Calculator2
{

    public partial class MainWindow : Window
    {
        private string currentInput = "0";
        private double? storedValue = null;
        private string pendingOperation = "";
        private bool isNewInput = true;

        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            Display.Text = currentInput;
        }

        private void BtnDigit_Click(object sender, RoutedEventArgs e)
        {
            var digit = (sender as Button)?.Tag.ToString();
            if (isNewInput || currentInput == "0")
            {
                currentInput = digit;
                isNewInput = false;
            }
            else
            {
                currentInput += digit;
            }
            UpdateDisplay();
        }

        private void BtnDot_Click(object sender, RoutedEventArgs e)
        {
            if (!currentInput.Contains("."))
            {
                currentInput += ".";
                isNewInput = false;
                UpdateDisplay();
            }
        }

        private void BtnOperator_Click(object sender, RoutedEventArgs e)
        {
            var op = (sender as Button)?.Tag.ToString();

            if (storedValue == null)
            {
                storedValue = double.Parse(currentInput);
            }
            else if (!isNewInput)
            {
                BtnEquals_Click(sender, e); // выполнить предыдущую операцию
            }

            pendingOperation = op;
            isNewInput = true;
        }

        private void BtnEquals_Click(object sender, RoutedEventArgs e)
        {
            if (storedValue == null || string.IsNullOrEmpty(pendingOperation))
                return;

            double currentValue = double.Parse(currentInput);
            double result = 0;

            if (pendingOperation == "+")
                result = storedValue.Value + currentValue;
            else if (pendingOperation == "-")
                result = storedValue.Value - currentValue;
            else if (pendingOperation == "*")
                result = storedValue.Value * currentValue;
            else if (pendingOperation == "/")
            {
                if (currentValue == 0)
                {
                    MessageBox.Show("Деление на ноль невозможно!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                result = storedValue.Value / currentValue;
            }
            else
            {
                result = currentValue;
            }

            currentInput = result.ToString();
            storedValue = null;
            pendingOperation = "";
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            currentInput = "0";
            storedValue = null;
            pendingOperation = "";
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnBackspace_Click(object sender, RoutedEventArgs e)
        {
            if (currentInput.Length > 1)
            {
                currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            else
            {
                currentInput = "0";
            }
            UpdateDisplay();
        }

        private void BtnSquare_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            currentInput = (val * val).ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnSqrt_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            if (val >= 0)
            {
                currentInput = Math.Sqrt(val).ToString();
                isNewInput = true;
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Нельзя извлечь корень из отрицательного числа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSin_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            currentInput = Math.Sin(val).ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnCos_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            currentInput = Math.Cos(val).ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnTan_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            currentInput = Math.Tan(val).ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnLog_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            if (val > 0)
            {
                currentInput = Math.Log10(val).ToString();
                isNewInput = true;
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Логарифм определён только для положительных чисел", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnExp_Click(object sender, RoutedEventArgs e)
        {
            double val = double.Parse(currentInput);
            currentInput = Math.Exp(val).ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnPi_Click(object sender, RoutedEventArgs e)
        {
            currentInput = Math.PI.ToString();
            isNewInput = true;
            UpdateDisplay();
        }

        private void BtnPlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (currentInput != "0")
            {
                if (currentInput.StartsWith("-"))
                    currentInput = currentInput.Substring(1);
                else
                    currentInput = "-" + currentInput;
                UpdateDisplay();
            }
        }

        private void BtnParenthesis_Click(object sender, RoutedEventArgs e)
        {
            var paren = (sender as Button)?.Tag.ToString();
            if (isNewInput || currentInput == "0")
                currentInput = paren;
            else
                currentInput += paren;
            isNewInput = false;
            UpdateDisplay();
        }
    }
}
