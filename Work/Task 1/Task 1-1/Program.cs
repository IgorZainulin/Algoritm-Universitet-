using System;

 namespace Task_1_1
 {
    /// <summary>
    /// 
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Точка входа в программу.
        /// </summary>
        /// <param name="args">Список формальных параметров.</param>
        static void Main(string[] args)
        {
            const double a = 2;
            const double b = 1;
            const double c = 3;

            double x = GetNumber("Введите x = ");

            GetResult(a, b, c, x);
        }

        /// <summary>
        /// Получает число
        /// </summary>
        /// <param name="a">Констант a.</param>
        /// <param name="b">Констант b.</param>
        /// <param name="c">Констант c.</param>
        /// <param name="x">Переменная x.</param>
        /// <returns> Значение функции. </returns>
        private static void GetResult(double a, double b, double c, double x)
        {
            double y = a * Math.Tan(Math.Abs(x) / 2) + b * Math.Cbrt(Math.Pow(x, 2)) + 4 / 5 * c;
        }

        /// <summary>
        /// Получает расчёт функции.
        /// </summary>
        /// <param name="message">Сообщение пользователю </param>
        /// <returns>Число, введенное с клавиатуры</returns>
        private static double GetNumber(string message)
        {
            Console.Write(message);
            string input = Console.ReadLine();

            return double.Parse(input);
        }
    }
 }