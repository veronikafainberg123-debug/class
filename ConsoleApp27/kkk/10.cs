using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass10
    {
        private double _a, _b, _number, _radius, _width, _height, _celsius, _fahrenheit, _min, _max;
        private int _intA, _intB, _intNumber;

        public MyTestClass10() { }

        public MyTestClass10(double a, double b)
        {
            _a = a;
            _b = b;
        }

        public MyTestClass10(double number)
        {
            _number = number;
        }

        public MyTestClass10(int number)
        {
            _intNumber = number;
        }

        public MyTestClass10(int a, int b, bool unused)
        {
            _intA = a;
            _intB = b;
        }

        public MyTestClass10(double radius, bool unused)
        {
            _radius = radius;
        }

        public MyTestClass10(double width, double height, bool unused)
        {
            _width = width;
            _height = height;
        }

        public MyTestClass10(double celsius, bool unused1, bool unused2)
        {
            _celsius = celsius;
        }

        public MyTestClass10(double number, double min, double max)
        {
            _number = number;
            _min = min;
            _max = max;
        }

        public double A { get { return _a; } set { _a = value; } }
        public double B { get { return _b; } set { _b = value; } }
        public double Number { get { return _number; } set { _number = value; } }
        public double Radius { get { return _radius; } set { _radius = value; } }
        public double Width { get { return _width; } set { _width = value; } }
        public double Height { get { return _height; } set { _height = value; } }
        public double Celsius { get { return _celsius; } set { _celsius = value; } }
        public double Fahrenheit { get { return _fahrenheit; } set { _fahrenheit = value; } }
        public double Min { get { return _min; } set { _min = value; } }
        public double Max { get { return _max; } set { _max = value; } }
        public int IntA { get { return _intA; } set { _intA = value; } }
        public int IntB { get { return _intB; } set { _intB = value; } }
        public int IntNumber { get { return _intNumber; } set { _intNumber = value; } }

        // Задание 1: Сложение
        public double Task1() => _a + _b;

        // Задание 2: Вычитание
        public double Task2() => _a - _b;

        // Задание 3: Умножение
        public double Task3() => _a * _b;

        // Задание 4: Деление
        public double Task4() => _a / _b;

        // Задание 5: Квадрат числа
        public double Task5() => _number * _number;

        // Задание 6: Куб числа
        public double Task6() => _number * _number * _number;

        // Задание 7: Проверка на четность
        public bool Task7() => _intNumber % 2 == 0;

        // Задание 8: Проверка на нечетность
        public bool Task8() => _intNumber % 2 != 0;

        // Задание 9: Максимум из двух
        public double Task9() => _a > _b ? _a : _b;

        // Задание 10: Минимум из двух
        public double Task10() => _a < _b ? _a : _b;

        // Задание 11: Модуль числа
        public double Task11() => _number < 0 ? -_number : _number;

        // Задание 12: Площадь круга
        public double Task12() => Math.PI * _radius * _radius;

        // Задание 13: Проверка на простое число
        public bool Task13()
        {
            if (_intNumber <= 1) return false;
            for (int i = 2; i * i <= _intNumber; i++)
            {
                if (_intNumber % i == 0) return false;
            }
            return true;
        }

        // Задание 14: Периметр прямоугольника
        public double Task14() => 2 * (_width + _height);

        // Задание 15: Цельсий в Фаренгейт
        public double Task15() => (_celsius * 9 / 5) + 32;

        // Задание 16: Фаренгейт в Цельсий
        public double Task16() => (_fahrenheit - 32) * 5 / 9;

        // Задание 17: Среднее арифметическое
        public double Task17() => (_a + _b) / 2;

        // Задание 18: НОД (Алгоритм Евклида)
        public int Task18()
        {
            int a = _intA;
            int b = _intB;
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Задание 19: НОК
        public int Task19()
        {
            if (_intA == 0 || _intB == 0) return 0;
            return Math.Abs(_intA * _intB) / Task18();
        }

        // Задание 20: Проверка принадлежности интервалу
        public bool Task20() => _number >= _min && _number <= _max;
    }
}