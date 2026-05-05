using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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

namespace сфдсгдфещк
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double firstNumber = 0;
        private string operation = "";
        private bool isNewInput = true;  //нужно ли начать новый ввод
        public MainWindow()
        {
            InitializeComponent();
        }
        //обработчик для кнопок с цифрами
        private void NumberButton_Click (object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Content.ToString();

            if (isNewInput)
            {
                DisplayTextBox.Text = number;
                isNewInput = false;
            }
            else
            {
                DisplayTextBox.Text += number;
            }
        }
        // обработчик нажатия на кнопку с точкой
        private void DotButton_Click(object sender, RoutedEventArgs e)
        {
            if (isNewInput)
            {
                DisplayTextBox.Text = "0,";
                isNewInput = false;
            }
            else if (!DisplayTextBox.Text.Contains(","))
            {
                DisplayTextBox.Text += ",";
            }
        }
        //обработчик для кнопок операций
        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string newOperation = button.Content.ToString();

            //Если уже запомненная операция и не новый ввод, вычисляем промежуточный результат
            if(!string.IsNullOrEmpty(operation) && !isNewInput)
            {
                double currentNumber;
                if(double.TryParse(DisplayTextBox.Text, out currentNumber))
                {
                    switch (operation)
                    {
                        case "+":
                            firstNumber += currentNumber;
                            break;
                        case "-":
                            firstNumber -= currentNumber;
                            break;
                        case "*":
                            firstNumber *= currentNumber;
                            break;
                        case "/":
                            if (currentNumber != 0)
                                firstNumber /= currentNumber;
                            else
                                DisplayTextBox.Text = "Ошибка";
                                break;
                    }
                }
            }
            else
            {
                //Если это первая операция, просто запоминаем текущее число
                double.TryParse(DisplayTextBox.Text, out firstNumber);
            }
            operation = newOperation;
            isNewInput = true;
        }

        private void EqualsButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(operation))
                return;

            if(!double.TryParse(DisplayTextBox.Text, out double secondNumber))
            {
                DisplayTextBox.Text = "ОШИБКА!!!!!";
                return;
            }

            double result = 0;
            bool hasError = false;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber != 0)
                        result = firstNumber / secondNumber;
                    else
                    {
                        DisplayTextBox.Text = "Ошибка";
                        hasError = true;
                    }
                    break;
            }
            if(!hasError)
                DisplayTextBox.Text = result.ToString();

            operation = "";
            isNewInput = true;
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayTextBox.Text = "";
            firstNumber = 0;
            operation = "";
            isNewInput = true;
        }
    }

}
