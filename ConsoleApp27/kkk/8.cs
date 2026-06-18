using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass9
    {
        private int _a, _b, _n;
        private double _x, _y;

        public MyTestClass9() { }

        public MyTestClass9(int a, int b)
        {
            _a = a;
            _b = b;
        }

        public MyTestClass9(double a, int n)
        {
            _x = a;
            _n = n;
        }

        public MyTestClass9(int n)
        {
            _n = n;
        }

        public MyTestClass9(double x, int n, bool unused)
        {
            _x = x;
            _n = n;
        }

        public MyTestClass9(double a)
        {
            _x = a;
        }

        public int A { get { return _a; } set { _a = value; } }
        public int B { get { return _b; } set { _b = value; } }
        public int N { get { return _n; } set { _n = value; } }
        public double X { get { return _x; } set { _x = value; } }
        public double Y { get { return _y; } set { _y = value; } }

        // Задание 1: Вывод чисел от A до B
        public (string numbers, int count) Task1()
        {
            string result = "";
            int count = 0;
            for (int i = _a; i <= _b; i++)
            {
                result += i + " ";
                count++;
            }
            return (result.Trim(), count);
        }

        // Задание 2: Вывод чисел от B-1 до A+1 (убывание)
        public (string numbers, int count) Task2()
        {
            string result = "";
            int count = 0;
            for (int i = _b - 1; i > _a; i--)
            {
                result += i + " ";
                count++;
            }
            return (result.Trim(), count);
        }

        // Задание 3: Возведение в степень
        public double Task3()
        {
            double pow = 1;
            for (int i = 0; i < _n; i++)
                pow *= _x;
            return pow;
        }

        // Задание 4: Вывод всех степеней
        public string Task4()
        {
            string result = "";
            double pow = 1;
            for (int i = 1; i <= _n; i++)
            {
                pow *= _x;
                result += $"A^{i} = {pow}\n";
            }
            return result.TrimEnd('\n');
        }

        // Задание 5: Сумма 1 + A + A^2 + ... и 1 - A + A^2 - ...
        public (double sum1, double sum2) Task5()
        {
            double sum1 = 1;
            double sum2 = 1;
            double pow = 1;

            for (int i = 1; i <= _n; i++)
            {
                pow *= _x;
                sum1 += pow;

                if (i % 2 == 0)
                    sum2 += pow;
                else
                    sum2 -= pow;
            }

            return (sum1, sum2);
        }

        // Задание 6: Найти K, где 3K <= N
        public (int k, int threeK) Task6()
        {
            int k = 1;
            while (3 * k <= _n)
                k++;
            return (k, 3 * k);
        }

        // Задание 7: Найти K, где 3(K+1) < N
        public (int k, int threeK) Task7()
        {
            int k = 1;
            while (3 * (k + 1) < _n)
                k++;
            return (k, 3 * k);
        }

        // Задание 8: Найти N, где сумма 1 + 1/2 + ... > A
        public (int n, double sum) Task8()
        {
            double sum = 0;
            int n = 0;
            while (sum <= _x)
            {
                n++;
                sum += 1.0 / n;
            }
            return (n, sum);
        }

        // Задание 9: Факториал
        public double Task9()
        {
            double fact = 1;
            for (int i = 1; i <= _n; i++)
                fact *= i;
            return fact;
        }

        // Задание 10: Произведение 1/1 * 1/2 * ... * 1/N
        public double Task10()
        {
            double prod = 1;
            for (int i = 1; i <= _n; i++)
                prod *= (1.0 / i);
            return prod;
        }

        // Задание 11: Сумма 1 + X/1 + X^2/2 + ... + X^N/N
        public double Task11()
        {
            double sum = 1;
            double pow = 1;

            for (int i = 1; i <= _n; i++)
            {
                pow *= _x;
                sum += pow / i;
            }

            return sum;
        }

        // Задание 12: Сумма X - X^3/3 + X^5/5 - ... 
        public double Task12()
        {
            double sum = 0;
            for (int k = 1; k <= _n; k++)
            {
                double term = Math.Pow(-1, k + 1) * Math.Pow(_x, 2 * k - 1) / (2 * k - 1);
                sum += term;
            }
            return sum;
        }

        // Задание 13: Сумма 1 - X^2/2! + X^4/4! - ...
        public double Task13()
        {
            double sum = 1;
            for (int k = 1; k <= _n; k++)
            {
                double term = Math.Pow(-1, k) * Math.Pow(_x, 2 * k) / (2 * k);
                sum += term;
            }
            return sum;
        }

        // Задание 14: ln(1+X) через ряд
        public (double approx, double exact) Task14()
        {
            double sum = 0;
            for (int k = 1; k <= _n; k++)
            {
                double term = Math.Pow(-1, k + 1) * Math.Pow(_x, k) / k;
                sum += term;
            }
            return (sum, Math.Log(1 + _x));
        }
    }
}