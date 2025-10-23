using System;
using System.Globalization;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private bool IsDegreesMode => checkBox1.Checked; //true - градусы, false - радианы
        private Font originalDisplayFont;
        private const int MAX_DIGITS = 16; //Макс колво цифр
        private const int MAX_DECIMALS = 8; //Макс колво знаков после запятой
        double result = 0;
        string operation = string.Empty;//текущая операция
        string fstNum, secNum;
        bool enterValue = false;//было ли введено значение
        private string lastUnaryOperation = string.Empty;//для хранения унарной операции
        private const int DEFAULT_FONT_SIZE = 20;
        private const int MIN_FONT_SIZE = 2;

        public Form1()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 1;

            //Сохраняем исходный шрифт
            originalDisplayFont = new Font(txtDisplay1.Font.FontFamily, txtDisplay1.Font.Size);

            //Запрет ввода
            txtDisplay1.ReadOnly = true;
            txtDisplay2.ReadOnly = true;
            tDisplay1.ReadOnly = true;
            tDisplay2.ReadOnly = true;

        }
        private void FontSize(TextBox display)
        {
            //дефолт шрифт
            display.Font = new Font(originalDisplayFont.FontFamily, DEFAULT_FONT_SIZE, originalDisplayFont.Style);

            if (string.IsNullOrEmpty(display.Text) || display.Text == "0")
            {
                display.Font = originalDisplayFont;
                return;
            }

            //Проверка
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            Size textSize = TextRenderer.MeasureText(display.Text, display.Font, display.ClientSize, flags);

            //Если текст не помещается уменьшаем
            while (textSize.Width > display.ClientSize.Width - 1 && display.Font.Size > MIN_FONT_SIZE)
            {
                display.Font = new Font(display.Font.FontFamily, display.Font.Size - 14, display.Font.Style);
                textSize = TextRenderer.MeasureText(display.Text, display.Font, display.ClientSize, flags);
            }
        }
        private void btnPM_Click(object sender, EventArgs e)
        {
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
            TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;

            if (string.IsNullOrEmpty(activeDisplay.Text) || activeDisplay.Text == "0") return;

            if (activeDisplay.Text.StartsWith("-"))
            {
                activeDisplay.Text = activeDisplay.Text.Substring(1);
            }
            else
            {
                activeDisplay.Text = "-" + activeDisplay.Text;
            }

            //если есть текущая операция, обновляем результат
            if (!string.IsNullOrEmpty(operation) && string.IsNullOrEmpty(secNum))
            {
                //Обновляем только текущее значение сохр историю
                secNum = activeDisplay.Text;
                //Обновляем историю, чтобы отразить изменение знака
                activeHistoryDisplay.Text = $"{fstNum}{operation}{secNum}";
            }
            else
            {
                result = Convert.ToDouble(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
            }
            
        }
        private void bPM_Click(object sender, EventArgs e)
        {
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
            TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;

            if (string.IsNullOrEmpty(activeDisplay.Text) || activeDisplay.Text == "0") return;

            if (activeDisplay.Text.StartsWith("-"))
            {
                activeDisplay.Text = activeDisplay.Text.Substring(1);
            }
            else
            {
                activeDisplay.Text = "-" + activeDisplay.Text;
            }

            //Если есть текущая операция, обновляем результат
            if (!string.IsNullOrEmpty(operation))
            {
                //Обновляем только текущее значение, не меняя историю
                secNum = activeDisplay.Text;
                //Обновляем историю, чтобы отразить изменение знака
                activeHistoryDisplay.Text = $"{fstNum}{operation}{secNum}";
            }
            else
            {
                result = Convert.ToDouble(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
            }
        }
        private void TextBox_Click(object sender, EventArgs e)
        {
          
        }

        private void top_panel(object sender, MouseEventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        //private void button1_Click_1(object sender, EventArgs e)
        //{
        //    Application.Exit();
        //}

        private void Form1_Load(object sender, EventArgs e)
        {
            //отключаем взаимодействие
            txtDisplay1.Enabled = false;
            txtDisplay2.Enabled = false;
            tDisplay1.Enabled = false;
            tDisplay2.Enabled = false;

            txtDisplay1.BackColor = Color.White;
            txtDisplay2.BackColor = Color.White;
            tDisplay1.BackColor = Color.White;
            tDisplay2.BackColor = Color.White;
        }
        //На скобки
        private bool Proverka(string str)
        {
            if (string.IsNullOrEmpty(str)) return false;

            int balance = 0;
            foreach (char c in str)
            {
                if (c == '(') balance++;
                else if (c == ')') balance--;
            }
            return balance > 0;
        }
        //МАТЕМАТИЧЕСКИЕ ОПЕРАЦИИ +-*/
        private void btnMathOperations_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                string newOperation = button.Text;//текст с кнопки
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;

                string displayText = activeDisplay.Text.StartsWith(".") ? "0" + activeDisplay.Text : activeDisplay.Text;
                //есть "(" добавляем оператор
                if (Proverka(activeDisplay.Text))
                {
                    activeDisplay.Text += newOperation;
                    operation = newOperation;
                    return;
                }

                //Если есть уже операция и вводим новое число то вычисляем результат пред опер
                if (!string.IsNullOrEmpty(operation))
                {
                    btnEqual.PerformClick();
                }

                //Сохр текущее знач
                if (!string.IsNullOrEmpty(activeDisplay.Text))
                {
                    result = Convert.ToDouble(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                    fstNum = result.ToString(CultureInfo.InvariantCulture); //сохраняем только число
                    activeHistoryDisplay.Text = $"{fstNum}{newOperation}";
                }

                operation = newOperation;
                enterValue = true;
                secNum = string.Empty; //сбрасываем второе число
                activeDisplay.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\nПроверьте правильность выражения");
                txtDisplay1.Text = "0";
                txtDisplay2.Text = string.Empty;
                tDisplay1.Text = "0";
                tDisplay2.Text = string.Empty;
                result = 0;
                operation = string.Empty;
            }
        }
        private void bMathOperations_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                string newOperation = button.Text;
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                string displayText = activeDisplay.Text.StartsWith(".") ? "0" + activeDisplay.Text : activeDisplay.Text;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;
                if (Proverka(activeDisplay.Text))
                {
                    activeDisplay.Text += newOperation;
                    operation = newOperation;
                    return;
                }

                if (!string.IsNullOrEmpty(operation))
                {
                    bEqual.PerformClick();
                }

                if (!string.IsNullOrEmpty(activeDisplay.Text))
                {
                    result = Convert.ToDouble(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                    fstNum = result.ToString(CultureInfo.InvariantCulture); //сохраняем только число
                    activeHistoryDisplay.Text = $"{fstNum}{newOperation}";
                }

                operation = newOperation;
                enterValue = true;
                secNum = string.Empty; //сбрасываем второе число
                activeDisplay.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\nПроверьте правильность выражения");
                txtDisplay1.Text = "0";
                txtDisplay2.Text = string.Empty;
                tDisplay1.Text = "0";
                tDisplay2.Text = string.Empty;
                result = 0;
                operation = string.Empty;
            }
        }
        //Х В СТЕПЕНИ У
        private void btnXstepY_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;

                if (operation == "^")
                {
                    return;
                }
                //пред опер выполняем
                if (!string.IsNullOrEmpty(operation))
                {
                    btnEqual.PerformClick();
                }
                if (!string.IsNullOrEmpty(activeDisplay.Text))
                {
                    result = Convert.ToDouble(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                    //Проверка на очень большие значения
                    //if (Math.Abs(result) > 1e100)
                    //{
                    //    throw new OverflowException("Переполнение");
                    //}
                }

                operation = "^";
                enterValue = true;

                activeHistoryDisplay.Text = $"{result}^";
                fstNum = result.ToString(CultureInfo.InvariantCulture);
                secNum = string.Empty;
                activeDisplay.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\nПроверьте правильность выражения");
            }
        }
        //ЛОГАРИФМ
        private void btnLog_Click(object sender, EventArgs e)
        {
            CalculateLog("log", true);
        }

        private void btnLn_Click(object sender, EventArgs e)
        {
            CalculateLog("ln", true);
        }

        private void CalculateLog(string logType, bool addToHistory = false)
        {
            try
            {
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;

                //текущее значение
                double value = double.Parse(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                
                //проверка на +
                if (value <= 0)
                {
                    MessageBox.Show("Ошибка");
                    activeDisplay.Text = "0";
                    activeHistoryDisplay.Text = $"{logType}({value})";
                    return;
                }

                double result = 0;
                string funcName = "";

                if (logType == "log")
                {
                    result = Math.Log10(value);
                    funcName = "log";
                }
                else if (logType == "ln")
                {
                    result = Math.Log(value);
                    funcName = "ln";
                }

                activeDisplay.Font = originalDisplayFont;
                activeDisplay.Text = result.ToString(CultureInfo.InvariantCulture);

                //обновление истории
                if (addToHistory)
                {
                    activeHistoryDisplay.Text = $"{funcName}({value})";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректное число.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }

        //МОДУЛЬ
        private void btnABS_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;

                //текущее значение
                double value = Double.Parse(activeDisplay.Text, CultureInfo.InvariantCulture);

                double absValue = Math.Abs(value);
                activeDisplay.Text = absValue.ToString(CultureInfo.InvariantCulture);

            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректное число.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }

        //Факториал
        private void btnFac_Click(object sender, EventArgs e)
        {
            try
            {
                //текущее значение
                double number = Double.Parse(tDisplay1.Text.Replace(".", ","));
                string numberText = tDisplay1.Text; //сохраняем оригинальный текст числа
                //Проверка на целое и не -
                if (number < 0 || number % 1 != 0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    //tDisplay1.Text = "Факториал определен только для целых неотрицательных чисел";
                    MessageBox.Show("Ошибка, проверьте выражение");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{numberText}!";
                    return;
                }

                //Вычисляем факториал
                int intNumber = (int)number;
                int factorialResult = Factorial(intNumber);

                //Переполнение
                if (factorialResult < 0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    //tDisplay1.Text = "Переполнение: число слишком велико";
                    MessageBox.Show("Переполнение");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{numberText}!";
                    return;
                }

                //Восстанавливаем нач шрифт
                tDisplay1.Font = originalDisplayFont;
                tDisplay1.Text = factorialResult.ToString();
                tDisplay2.Text = $"{numberText}! = {factorialResult}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректное число.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }
        //private double ObrabotkaFac(string expression)
        //{
        //    // Обработка модуля в выражениях вида |x|
        //    while (expression.Contains("|"))
        //    {
        //        int startIndex = expression.IndexOf('|');
        //        int endIndex = expression.IndexOf('|', startIndex + 1);

        //        if (endIndex == -1)
        //        {
        //            throw new ArgumentException("Непарные символы модуля");
        //        }

        //        string innerExpr = expression.Substring(startIndex + 1, endIndex - startIndex - 1);
        //        double innerValue = Convert.ToDouble(new DataTable().Compute(innerExpr, null));
        //        double absValue = Math.Abs(innerValue);

        //        expression = expression.Substring(0, startIndex) +
        //                   absValue.ToString(CultureInfo.InvariantCulture) +
        //                   expression.Substring(endIndex + 1);
        //    }
        //    // Обработка факториала
        //    if (expression.Contains("!"))
        //    {
        //        var parts = expression.Split(new[] { '!' }, StringSplitOptions.RemoveEmptyEntries);
        //        double factorialResult = 1;

        //        foreach (var part in parts)
        //        {
        //            if (double.TryParse(part.Trim(), out double number))
        //            {
        //                // Проверяем, что число целое и неотрицательное
        //                if (number < 0 || number % 1 != 0)
        //                {
        //                    throw new ArgumentException("Факториал определен только для целых неотрицательных чисел");
        //                }
        //                int intNumber = (int)number;
        //                int fact = Factorial(intNumber);

        //                // Проверка на переполнение
        //                if (fact < 0)
        //                {
        //                    throw new OverflowException("Переполнение при вычислении факториала");
        //                }

        //                factorialResult *= fact;
        //                //factorialResult *= Factorial((int)number);
        //            }
        //        }

        //        expression = expression.Replace("!", "").Trim();
        //        result = Convert.ToDouble(new DataTable().Compute(expression, string.Empty)) * factorialResult;
        //    }

        //    // Используем DataTable для вычисления выражения
        //    return Convert.ToDouble(new DataTable().Compute(expression, string.Empty));
        //}

        private int Factorial(int number)
        {
            if (number < 0)
                throw new ArgumentException("Факториал не определен для отрицательных чисел.");
            if (number == 0 || number == 1)
                return 1;
            //Переполнение
            checked
            {
                try
                {
                    return number * Factorial(number - 1);
                }
                catch (OverflowException)
                {
                    return -1;
                }
            }
        }

        //ТРИГОНОМЕТРИЯ
        private void bSin_Click(object sender, EventArgs e)
        {
            CalculateTrigonometricFunction("sin");
        }
        private void bCos_Click(object sender, EventArgs e)
        {
            CalculateTrigonometricFunction("cos");
        }
        private void bTan_Click(object sender, EventArgs e)
        {
            CalculateTrigonometricFunction("tan");
        }
        private void bCtg_Click(object sender, EventArgs e)
        {
            CalculateTrigonometricFunction("ctg");
        }


        private void CalculateTrigonometricFunction(string function)
        {
            try
            {
                Font originalFont = tDisplay1.Font;

                //угол
                double angle = Double.Parse(tDisplay1.Text.Replace(".", ","));
                //Конвертируем в радианы, если выбран режим градусов
                double radians = IsDegreesMode ? angle * (Math.PI / 180) : angle;

                //Проверка на tan ctg
                if (function == "tan" && (angle % 90 == 0) && (angle % 180 != 0))
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    //tDisplay1.Text = "Ошибка: тангенс не существует";
                    MessageBox.Show("Ошибка, тангенс не существует");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{function}({angle})";
                    return;
                }
                else if(function == "ctg" && angle % 180 == 0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    MessageBox.Show("Ошибка, катангенс не существует");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{function}({angle})";
                    return;
                }
                else if (function == "sin" && angle<0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    MessageBox.Show("Ошибка, синус не существует");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{function}({angle})";
                    return;
                }
                else if (function == "cos" && angle < 0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    MessageBox.Show("Ошибка, косину не существует");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{function}({angle})";
                    return;
                }

                //Вычисляем результат
                double result = 0;

                switch (function)
                {
                    case "sin":
                        if(radians<0)
                        {
                            MessageBox.Show("Ошибка");
                            tDisplay1.Text = "0";
                            tDisplay2.Text = $"{function}({angle})";
                            return;
                        }
                        result = Math.Round(Math.Sin(radians),10);
                        break;
                    case "cos":
                        if (radians < 0)
                        {
                            MessageBox.Show("Ошибка");
                            tDisplay1.Text = "0";
                            tDisplay2.Text = $"{function}({angle})";
                            return;
                        }
                        result = Math.Round(Math.Cos(radians),10);
                        break;
                    case "tan":
                        //Проверка на бесконечность
                        if (Math.Abs(Math.Cos(radians)) < 1e-10)
                        {
                            //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                            //tDisplay1.Text = "Ошибка: тангенс не существует";
                            MessageBox.Show("Ошибка, sin не тот");
                            tDisplay1.Text = "0";
                            tDisplay2.Text = $"{function}({angle})";
                            return;
                        }
                        result = Math.Round(Math.Tan(radians),10);
                        break;
                    case "ctg":
                        //Проверка на бесконечность
                        if (Math.Abs(Math.Sin(radians)) < 1e-10)
                        {
                            //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                            MessageBox.Show("Ошибка, cos не тот");
                            tDisplay1.Text = "0";
                            tDisplay2.Text = $"{function}({angle})";
                            return;
                        }
                        result = Math.Round(1.0 / Math.Tan(radians), 10);
                        break;
                    default:
                        break;
                }
                tDisplay1.Font = originalFont;
                //tDisplay1.Text = $"{function}({angle}) = {result}";
                string functionText = $"{function}({angle})";

                //Выводим результат в tDisplay1
                tDisplay1.Text = result.ToString(CultureInfo.InvariantCulture);

                //Выводим функцию с аргументом в tDisplay2
                tDisplay2.Text = functionText;
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректное число.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
        }
        //Возведения в степень в выражении
        private string Power(string str)
        {
            while (str.Contains("^"))
            {
                int index = str.LastIndexOf('^');

                //Левый операнд
                int leftIdx = index - 1;
                while (leftIdx >= 0 && (char.IsDigit(str[leftIdx]) || str[leftIdx] == '.' || str[leftIdx] == '-' || str[leftIdx] == '+'))
                    leftIdx--;
                leftIdx++;
                string leftPart = str.Substring(leftIdx, index - leftIdx);

                //Правый операнд
                int rightIdx = index + 1;
                while (rightIdx < str.Length && (char.IsDigit(str[rightIdx]) || str[rightIdx] == '.' || str[rightIdx] == '-' || str[rightIdx] == '+'))
                    rightIdx++;
                string rightPart = str.Substring(index + 1, rightIdx - (index + 1));

                double baseVal = 0;
                double expVal = 0;

                if (!double.TryParse(leftPart, NumberStyles.Any, CultureInfo.InvariantCulture, out baseVal))
                    throw new Exception("Некорректный левый операнд степени");
                if (!double.TryParse(rightPart, NumberStyles.Any, CultureInfo.InvariantCulture, out expVal))
                    throw new Exception("Некорректный правый операнд степени");

                //Проверка на очень большие значения
                if (Math.Abs(baseVal) > 1e100 || Math.Abs(expVal) > 1e100)
                {
                    throw new OverflowException("Переполнение");
                }

                double resPow = Math.Pow(baseVal, expVal);

                //Заменяем подстроку на результат
                str = str.Substring(0, leftIdx) + resPow.ToString(CultureInfo.InvariantCulture) + str.Substring(rightIdx);
            }
            return str;

        }
        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;
                //Если была выполнена унарная операция, сбрасываем текущую операцию
                if (!string.IsNullOrEmpty(lastUnaryOperation))
                {
                    operation = string.Empty;
                    lastUnaryOperation = string.Empty;
                }
                if (string.IsNullOrEmpty(operation)) return;

                secNum = txtDisplay1.Text;
                if (string.IsNullOrEmpty(secNum)) secNum = "0";
                secNum = secNum.Replace(",", ".");
                //Проверка на незакрытые скобки
                if (Proverka(activeDisplay.Text))
                {
                    MessageBox.Show("Завершите выражение, закрыв все скобки");
                    return;
                }

                //Собираем выражение
                string str = $"{result.ToString(CultureInfo.InvariantCulture)}{operation}{secNum.Replace(",", ".")}";

                //Проверка деления на ноль
                if (operation == "÷" && Convert.ToDouble(secNum, CultureInfo.InvariantCulture) == 0)
                {
                    //txtDisplay1.Font = new Font(txtDisplay1.Font.FontFamily, 8f);
                    MessageBox.Show("Ошибка, деление на ноль");
                    txtDisplay1.Text = "0";
                    txtDisplay2.Text = $"{fstNum}{secNum}";
                    FontSize(txtDisplay1); // Восстанавливаем шрифт
                    return;
                }

                //возведение в степень
                str = Power(str);

                //для корректности
                str = str.Replace("÷", "/");

                //Вычисляем выражение
                result = Convert.ToDouble(new DataTable().Compute(str, null));

                //Переполнение
                if (double.IsInfinity(result) || double.IsNaN(result))
                {
                    MessageBox.Show("Переполнение");
                    txtDisplay1.Text = "0";
                    txtDisplay1.Text = string.Empty;
                    FontSize(txtDisplay1); // Восстанавливаем шрифт
                }
                else
                {
                    txtDisplay1.Text = result.ToString(CultureInfo.InvariantCulture);
                    FontSize(txtDisplay1); // Восстанавливаем шрифт
                }

                txtDisplay2.Text = $"{fstNum}{operation}{secNum}=";
                operation = string.Empty;
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Ошибка вычисления: {ex.Message}");
                txtDisplay1.Text = "0";
                txtDisplay2.Text = string.Empty;
                result = 0;
                operation = string.Empty;
                FontSize(txtDisplay1); // Восстанавливаем шрифт
            }


        }

        private void bEqual_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;
                //Если была выполнена унарная операция, сбрасываем текущую операцию
                if (!string.IsNullOrEmpty(lastUnaryOperation))
                {
                    operation = string.Empty;
                    lastUnaryOperation = string.Empty;
                }
                if (string.IsNullOrEmpty(operation)) return;

                secNum = tDisplay1.Text;
                if (string.IsNullOrEmpty(secNum)) secNum = "0";
                secNum = secNum.Replace(".", ",");

                //Проверка на незакрытые скобки
                if (Proverka(activeDisplay.Text))
                {
                    MessageBox.Show("Завершите выражение, закрыв все скобки");
                    return;
                }

                // Проверка на очень большие числа перед вычислением
                if (result > 1e100 || Convert.ToDouble(secNum) > 1e100)
                {
                    MessageBox.Show("Переполнение");
                    tDisplay1.Text = "0";
                    //tDisplay2.Text = "Слишком большое число";
                    FontSize(tDisplay1);
                    return;
                }
                

                //Проверка деления на ноль
                if (operation == "÷" && Convert.ToDouble(secNum, CultureInfo.InvariantCulture) == 0)
                {
                    //tDisplay1.Font = new Font(tDisplay1.Font.FontFamily, 8f);
                    MessageBox.Show("Ошибка, деление на ноль");
                    tDisplay1.Text = "0";
                    tDisplay2.Text = $"{fstNum}{secNum}";
                    FontSize(tDisplay1);
                    return;
                }
                //Собираем выражение
                //string str = $"{result}{operation}{secNum}";
                string str = $"{result.ToString(CultureInfo.InvariantCulture)}{operation}{secNum.Replace(",", ".")}";

                //возведение в степень перед другими операциями если есть
                str = Power(str);
                
                //для корректности
                str = str.Replace("÷", "/");

                result = Convert.ToDouble(new DataTable().Compute(str, null));

                //Переполнение
                if (double.IsInfinity(result) || double.IsNaN(result))
                {
                    MessageBox.Show("Переполнение");
                    tDisplay1.Text = "0";
                    tDisplay1.Text = string.Empty;
                    FontSize(tDisplay1);
                }
                else
                {
                    tDisplay1.Text = result.ToString(CultureInfo.InvariantCulture);
                    FontSize(tDisplay1);
                }

                tDisplay2.Text = $"{fstNum}{operation}{secNum}=";
                operation = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Переполнение");
                tDisplay1.Text = "0";
                tDisplay2.Text = string.Empty;
                result = 0;
                operation = string.Empty;
                FontSize(tDisplay1);
            }

        }
        //private void btnHistory_Click(object sender, EventArgs e)
        //{
        //    pnlhistory.Height = (pnlhistory.Height == 5) ? pnlhistory.Height = 345 : 5;
        //}

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            if(richTextBox1.Text == string.Empty)
            {
                richTextBox1.Text = "истории пока нет";
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void pnlhistory_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBackSpace_Click(object sender, EventArgs e)
        {
            if (result > 1e2)
            {
                btnBackSpace.Enabled = false;
            }
            else 
            {
                btnBackSpace.Enabled = true;
                if (txtDisplay1.Text.Length > 0)
                {
                    txtDisplay1.Text = txtDisplay1.Text.Remove(txtDisplay1.Text.Length - 1, 1);
                }
                if (txtDisplay1.Text == string.Empty)
                {
                    txtDisplay1.Text = "0";
                }
                if (tDisplay1.Text.Length > 0)
                {
                    tDisplay1.Text = tDisplay1.Text.Remove(tDisplay1.Text.Length - 1, 1);
                }
                if (tDisplay1.Text == string.Empty)
                {
                    tDisplay1.Text = "0";
                }
            }
            //if (txtDisplay1.Text.Length>0)
            //{
            //    txtDisplay1.Text = txtDisplay1.Text.Remove(txtDisplay1.Text.Length - 1, 1);
            //}
            //if(txtDisplay1.Text == string.Empty)
            //{
            //    txtDisplay1.Text = "0";
            //}
            //if (tDisplay1.Text.Length > 0)
            //{
            //    tDisplay1.Text = tDisplay1.Text.Remove(tDisplay1.Text.Length - 1, 1);
            //}
            //if (tDisplay1.Text == string.Empty)
            //{
            //    tDisplay1.Text = "0";
            //}
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            txtDisplay1.Font = originalDisplayFont;
            txtDisplay2.Font = originalDisplayFont;
            tDisplay1.Font = originalDisplayFont;
            tDisplay2.Font = originalDisplayFont;

            txtDisplay1.Text = "0";
            txtDisplay2.Text = string.Empty;
            tDisplay1.Text = "0";
            tDisplay2.Text = string.Empty;
            result = 0;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay1.Font = originalDisplayFont;
            txtDisplay1.Text = "0";
            tDisplay1.Font = originalDisplayFont;
            tDisplay1.Text = "0";
        }
        private void bScob_Click(object sender, EventArgs e)
        {
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;

            if (activeDisplay.Text == "0" || enterValue)
            {
                activeDisplay.Text = "(";
                enterValue = false;
            }
            else
            {
                //Добавляем скобку если пред символ оператор или другая скобка
                string lastChar = activeDisplay.Text.Length > 0 ? activeDisplay.Text[activeDisplay.Text.Length - 1].ToString() : "";

                if (lastChar == "" || lastChar == "(" || lastChar == "+" || lastChar == "-" || lastChar == "*" || lastChar == "÷" || lastChar == "(")
                {
                    activeDisplay.Text += "(";
                }
            }
        }
        //ОБРАБОТКА СПЕЦ ОПЕРАЦИЙ
        private void btnOperation_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
            TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;
            operation = button.Text;

            try
            {
                double currentValue = double.Parse(activeDisplay.Text.Replace(",", "."), CultureInfo.InvariantCulture);
                double operationResult = 0;
                string funcName = "";
                string displayValue = activeDisplay.Text; //Сохраняем исходное значение для истории

                switch (operation)
                {
                    case "√x":
                        if (currentValue < 0)
                        {
                            MessageBox.Show("Ошибка, отриц выражение");
                            activeDisplay.Text = "0";
                            activeHistoryDisplay.Text = $"√({currentValue})";
                            return;
                        }
                        operationResult = Math.Sqrt(currentValue);
                        activeHistoryDisplay.Text = $"√({displayValue})";
                        funcName = "√";
                        break;
                    case "^2":
                        //operationResult = currentValue * currentValue;
                        operationResult = Math.Pow(currentValue, 2);
                        activeHistoryDisplay.Text = $"({displayValue})^2";
                        funcName = "^2";
                        break;
                    case "1⁄x":
                        //operationResult = 1.0 / currentValue;
                        //activeHistoryDisplay.Text = $"1/({activeDisplay.Text})";
                        //break;
                        if (currentValue == 0)
                        {
                            //activeDisplay.Font = new Font(activeDisplay.Font.FontFamily, 16f);
                            //activeDisplay.Text = "0";
                            //activeDisplay.Text = "Ошибка: деление на ноль";
                            MessageBox.Show("Ошибка, деление на ноль");
                            activeHistoryDisplay.Text = $"1/({displayValue})";
                            return;
                        }
                        operationResult = 1.0 / currentValue;
                        activeHistoryDisplay.Text = $"1/({displayValue})";
                        funcName = "1/";
                        break;
                    case "±":
                        operationResult = -currentValue;
                        activeDisplay.Text = operationResult.ToString(CultureInfo.InvariantCulture);
                        lastUnaryOperation = "±";
                        break;
                    case "|x|":
                        operationResult = Math.Abs(currentValue);
                        activeHistoryDisplay.Text = $"|{displayValue}|";
                        funcName = "|";
                        break;
                    case "log":
                        CalculateLog("log");
                        lastUnaryOperation = "log";
                        return;
                    case "ln":
                        CalculateLog("ln");
                        lastUnaryOperation = "ln";
                        return;
                    case "x^y":
                        //добавляем символ степени в выражение
                        activeDisplay.Text += "^";
                        return;
                }
                lastUnaryOperation = funcName;
                //Переполнение
                if (double.IsInfinity(operationResult) || double.IsNaN(operationResult))
                {
                    MessageBox.Show("Переполнение");
                    activeDisplay.Text = "0";
                }
                else
                {
                    activeDisplay.Text = operationResult.ToString(CultureInfo.InvariantCulture);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    pnling.Height = (pnling.Height == 510) ? pnling.Height = 2 : 510;
                    break;
                case 1:
                    pnling.Height = (pnling.Height == 2) ? pnling.Height = 510 : 2;
                    break;
                default:
                    break;
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        //ОБРАБОТКА ВВОДА С КЛАВИАТУРЫ
        private void txtDisplay1_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string currentText = textBox.Text;

            //Разрешаем управляющие символы (Backspace, delete, enter)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            //Проверка что символ - цифра или точка
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;//не добавляем
                return;
            }

            //Проверка колво цифр
            string num = currentText.Replace(".", "");
            if (num.Length >= MAX_DIGITS && e.KeyChar != '.')
            {
                e.Handled = true;
                MessageBox.Show($"Максимальное количество цифр: {MAX_DIGITS}");
                return;
            }

            //Проверка колво знаков после запятой
            if (currentText.Contains("."))
            {
                string dec = currentText.Split('.')[1];
                if (dec.Length >= MAX_DECIMALS && e.KeyChar != '.')
                {
                    e.Handled = true;
                    MessageBox.Show($"Максимальное количество знаков после запятой: {MAX_DECIMALS}");
                    return;
                }
            }

            //Запрет на несколько точек
            if (e.KeyChar == '.' && currentText.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void txtDisplay1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bScob2_Click(object sender, EventArgs e)
        {
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;

            //Проверка на скобки
            int openCount = activeDisplay.Text.Count(c => c == '(');
            int closeCount = activeDisplay.Text.Count(c => c == ')');

            //Если закрывающих скобок больше или равно открывающим, запрещаем добавление
            if (closeCount >= openCount)
            {
                MessageBox.Show("Нельзя добавить закрывающую скобку без соответствующей открывающей");
                return;
            }
            //дисплей "0" - заменяем его на скобку
            if (activeDisplay.Text == "0")
            {
                activeDisplay.Text = ")";
            }
            else
            {
                //если есть незакрытые открывающие
                if (activeDisplay.Text.Count(c => c == '(') > activeDisplay.Text.Count(c => c == ')'))
                {
                    activeDisplay.Text += ")";
                }
                else
                {
                    MessageBox.Show("Нет открывающих скобок для закрытия");
                    return;
                }
            }
            try
            {
                if (!Proverka(activeDisplay.Text))
                {
                    var result = new DataTable().Compute(activeDisplay.Text, null);
                    activeDisplay.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Ошибка вычисления: {ex.Message}");
            }
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
            TextBox activeHistoryDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay2 : tDisplay2;
            if (operation == "^")
            {
                activeDisplay.Text = Math.PI.ToString(CultureInfo.InvariantCulture);
                secNum = activeDisplay.Text;
                //activeHistoryDisplay.Text = $"{fstNum}^{secNum}";
                activeHistoryDisplay.Text = $"{fstNum}^";
            }
            else
            {
                if (activeDisplay.Text == "0" || enterValue)
                {
                    activeDisplay.Text = Math.PI.ToString(CultureInfo.InvariantCulture);
                    enterValue = false;
                }
                else
                {
                    string lastChar = activeDisplay.Text.Length > 0 ? activeDisplay.Text[activeDisplay.Text.Length - 1].ToString() : "";

                    if (lastChar == "" || lastChar == "(" || lastChar == "+" || lastChar == "-" || lastChar == "*" || lastChar == "÷" || lastChar == "^")
                    {
                        activeDisplay.Text += Math.PI.ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        activeDisplay.Text = Math.PI.ToString(CultureInfo.InvariantCulture);
                    }
                }
            }
        }
        //ВВОД ЦИФР И ТОЧКИ
        private void btnNum_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                TextBox activeDisplay = (comboBox1.SelectedIndex == 1) ? txtDisplay1 : tDisplay1;
                string currentText = activeDisplay.Text;

                //если есть операция, но secNum еще не установлен
                if (!string.IsNullOrEmpty(operation) && string.IsNullOrEmpty(secNum))
                {
                    secNum = string.Empty;
                }

                //Если enterValue=true после операции, начинаем новое число
                if ((currentText == "0" || enterValue) && !currentText.Contains("("))
                {
                    currentText = string.Empty;
                    enterValue = false;
                }
                //для нового числа чтобы к 0 не добавлять
                if (currentText == "0" && button.Text != "." && !currentText.Contains("("))
                {
                    currentText = string.Empty;
                }

                //Обработка точки
                if (button.Text == ".")
                {
                    if (string.IsNullOrEmpty(currentText))
                    {
                        currentText = "0.";
                    }
                    else if (!currentText.Contains("."))
                    {
                        currentText += ".";
                    }
                }
                else //Обработка цифр
                {
                    string num = currentText.Replace(".", "").Replace("(", "").Replace(")", "");
                    if (num.Length < MAX_DIGITS)
                    {
                        currentText += button.Text;
                    }
                    else
                    {
                        MessageBox.Show($"Максимальное количество цифр: {MAX_DIGITS}");
                        return;
                    }
                }

                if (currentText.Contains("."))
                {
                    string dec = currentText.Split('.')[1];
                    if (dec.Length > MAX_DECIMALS)
                    {
                        MessageBox.Show($"Максимальное количество знаков после запятой: {MAX_DECIMALS}");
                        return;
                    }
                }

                activeDisplay.Text = currentText;
                FontSize(activeDisplay);
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
