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

namespace TestCalc
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SevenButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "7";
        }

        private void DeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ResultTextBlock.Equals(""))
            {
                ResultTextBlock.Text = ResultTextBlock.Text.Remove(ResultTextBlock.Text.Length - 1);
            }
        }

        private void ClearButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text = "";
        }

        private void PercentButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "%";
        }

        private void DivideButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "/";
        }

        private void EightButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "8";
        }

        private void NineButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "9";
        }

        private void MultiplyButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "*";
        }

        private void FourButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "4";
        }

        private void FiveButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "5";
        }

        private void SixButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "6";
        }

        private void MinusButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "-";
        }

        private void OneButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "1";
        }

        private void TwoButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "2";
        }

        private void ThreeButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "3";
        }

        private void PlusButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "+";
        }

        private void PlusAndMinusButtonClick(object sender, RoutedEventArgs e)
        {

        }

        private void ZeroButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += "0";
        }

        private void CommaButtonClick(object sender, RoutedEventArgs e)
        {
            ResultTextBlock.Text += ".";
        }

        private void EqualsButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ResultTextBlock.Text.Equals(""))
            {
                string expression = ResultTextBlock.Text;
                string operation = GetOperation(expression);
                if (operation != null || !operation.Equals(""))
                {
                    CountResult(operation, expression);
                }
                else
                {
                    MessageBox.Show("Операция не найдена!");
                }
            }

        }

        private void CountResult(string operation, string expression)
        {
            //456-278 -> {456, 278}
            string[] expArr = expression.Split(Convert.ToChar(operation));

            int firstNum = Convert.ToInt32(expArr[0]);
            int secondNum = Convert.ToInt32(expArr[1]);

            switch (operation)
            {
                case "+":
                    ResultTextBlock.Text = (firstNum + secondNum).ToString();
                    break;
                case "-":
                    ResultTextBlock.Text = (firstNum - secondNum).ToString();
                    break;
                case "*":
                    ResultTextBlock.Text = (firstNum * secondNum).ToString();
                    break;
                case "/":
                    ResultTextBlock.Text = ((double)(firstNum / secondNum)).ToString();
                    break;
            }
        }

        private string GetOperation(string expression)
        {
            char[] expArray = expression.ToArray();
            string operation = "";
            for (int i = 0; i < expArray.Length; i++)
            {
                string symbol = expArray[i].ToString();
                if (symbol.Equals("*")
                    || symbol.Equals("+")
                    || symbol.Equals("/")
                    || symbol.Equals("-"))
                {
                    operation = symbol;
                    break;
                }
            }
            return operation;
        }
    }
}

