using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass2
    {
        // Task 4
        public void Task4(int variant)
        {
            double a = 0, b = 0, c = 0;

            switch (variant)
            {
                case 1:
                    Console.WriteLine("Вариант 1: a = 3, b = 3.5, c = -2.1");
                    a = 3; b = 3.5; c = -2.1;
                    break;

                case 2:
                    Console.WriteLine("Вариант 2: a = 21, b = -6.55, c = 0.1");
                    a = 21; b = -6.55; c = 0.1;
                    break;

                case 3:
                    Console.WriteLine("Вариант 3: a = -9, b = -3.7, c = -0.1");
                    a = -9; b = -3.7; c = -0.1;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            double result = Math.Pow(a, 2) + Math.Pow(b, 2);
            if (Math.Abs(result - Math.Pow(c, 2)) < 0.0001)
                Console.WriteLine("Треугольник является прямоугольным");
            else
                Console.WriteLine("Треугольник не является прямоугольным");
        }

        // Task 5
        public void Task5(int month)
        {
            if (month == 12 || month == 1 || month == 2)
                Console.WriteLine("Зима");
            else if (month >= 3 && month <= 5)
                Console.WriteLine("Весна");
            else if (month >= 6 && month <= 8)
                Console.WriteLine("Лето");
            else if (month >= 9 && month <= 11)
                Console.WriteLine("Осень");
            else
                Console.WriteLine("Ошибка ввода данных");
        }

        // Task 6
        public void Task6(int variant)
        {
            double d = 0, e = 0, f = 0;

            switch (variant)
            {
                case 1:
                    d = 3; e = 3.5; f = 0.1;
                    break;

                case 2:
                    d = 58; e = 27; f = -87;
                    break;

                case 3:
                    d = -8; e = -35; f = 42;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            if (d + e + f > 0)
            {
                d = d * 2;
                e = e * 2;
                f = f * 2;
            }
            else
            {
                d = 0;
                e = 0;
                f = 0;
            }
            Console.WriteLine($"A = {d}, B = {e}, C = {f}");
        }

        // Task 7
        public void Task7(int variant)
        {
            double x0 = 0, x1 = 0, y0 = 0, y1 = 0;

            switch (variant)
            {
                case 1:
                    x0 = 2; y0 = 2; x1 = -4; y1 = 0;
                    break;

                case 2:
                    x0 = 8; y0 = 9; x1 = 12; y1 = 1;
                    break;

                case 3:
                    x0 = -3.5; y0 = 0.9; x1 = 2; y1 = 3;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            double d1 = Math.Pow(x0, 2) + Math.Pow(y0, 2);
            double d2 = Math.Pow(x1, 2) + Math.Pow(y1, 2);

            if (d1 < d2)
                Console.WriteLine($"Первая точка ({x0}, {y0}) ближе к началу координат.");
            else if (d1 > d2)
                Console.WriteLine($"Вторая точка ({x1}, {y1}) ближе к началу координат.");
            else
                Console.WriteLine("Точки находятся на равном расстоянии.");
        }

        // Task 8
        public void Task8(int variant)
        {
            double a = 0, b = 0, c = 0;

            switch (variant)
            {
                case 1:
                    a = 3; b = 3.5; c = 1.1;
                    break;

                case 2:
                    a = 3; b = 6.55; c = 6.55;
                    break;

                case 3:
                    a = 0.9; b = 0.9; c = 0.9;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            if (a == b || a == c || b == c)
                Console.WriteLine("Треугольник равнобедренный");
            else
                Console.WriteLine("Треугольник не равнобедренный");
        }

        // Task 9
        public void Task9(int operatorVariant, double minBudny, double minVikhodnoy)
        {
            double price = 0, discount = 0;

            switch (operatorVariant)
            {
                case 1:
                    price = 0.50;
                    discount = 10;
                    break;

                case 2:
                    price = 0.45;
                    discount = 8;
                    break;

                case 3:
                    price = 0.55;
                    discount = 12;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            double total = (minBudny * price) + (minVikhodnoy * price * (1 - discount / 100));
            Console.WriteLine($"Стоимость разговоров у оператора {operatorVariant}: {total:F2} руб.");
        }

        // Task 10
        public void Task10(int themeVariant, string variantLetter)
        {
            string theme = "";

            switch (themeVariant)
            {
                case 1:
                    theme = "Новогодние";
                    break;

                case 2:
                    theme = "С Днем Рождения";
                    break;

                case 3:
                    theme = "С Днем Защитника Отечества";
                    break;

                default:
                    Console.WriteLine("Ошибка темы");
                    return;
            }

            if (variantLetter != "a" && variantLetter != "b" && variantLetter != "c")
            {
                Console.WriteLine("Ошибка варианта");
                return;
            }

            Console.WriteLine($"{theme}, вариант {variantLetter}");
        }

        // Task 11
        public void Task11(int variant)
        {
            double a = 0, b = 0;

            switch (variant)
            {
                case 1:
                    a = -3; b = 3.5;
                    break;

                case 2:
                    a = 5.8; b = 2.7;
                    break;

                case 3:
                    a = -8; b = -3.5;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            if (a * b < 0)
            {
                a = -a;
                b = -b;
            }
            else
            {
                a = 0;
                b = 0;
            }

            Console.WriteLine($"a={a}, b={b}");
        }

        // Task 12
        public void Task12(int variant)
        {
            double a = 0, b = 0, c = 0;

            switch (variant)
            {
                case 1:
                    Console.WriteLine("Вариант 1: a = 45, b = 13, c = -23");
                    a = 45; b = 13; c = -23;
                    break;

                case 2:
                    Console.WriteLine("Вариант 2: a = -31, b = 65, c = 12");
                    a = -31; b = 65; c = 12;
                    break;

                case 3:
                    Console.WriteLine("Вариант 3: a = 52, b = -1, c = -33");
                    a = 52; b = -1; c = -33;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            double min = Math.Min(a, Math.Min(b, c));
            Console.WriteLine($"Минимум = {min}");
        }

        // Task 13
        public void Task13(int variant)
        {
            double x = 0, y = 0, z = 0;

            switch (variant)
            {
                case 1:
                    x = 3.2; y = 7; z = 0.5;
                    break;

                case 2:
                    x = 2.3; y = 3; z = 2.5;
                    break;

                case 3:
                    x = 23; y = 34; z = 89.5;
                    break;

                default:
                    Console.WriteLine("Ошибка ввода данных");
                    return;
            }

            double avg = (x + y + z) / 3;

            if (Math.Abs(x) > avg) Console.WriteLine($"x={x}");
            if (Math.Abs(y) > avg) Console.WriteLine($"y={y}");
            if (Math.Abs(z) > avg) Console.WriteLine($"z={z}");
        }
    }
}