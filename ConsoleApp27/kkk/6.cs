using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass7
    {
        private int _a, _b, _c, _n, _m, _k, _l;
        private double _sum;

        public MyTestClass7()
        {
        }

        public MyTestClass7(int a, int b)
        {
            _a = a;
            _b = b;
        }

        public MyTestClass7(int a, int b, int c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public MyTestClass7(int n, int m, int k, int l)
        {
            _n = n;
            _m = m;
            _k = k;
            _l = l;
        }

        public MyTestClass7(int n)
        {
            _n = n;
        }

        public MyTestClass7(double sum)
        {
            _sum = sum;
        }

        public MyTestClass7(int k, int l, int m, bool unused)
        {
            _k = k;
            _l = l;
            _m = m;
        }

        public int A { get { return _a; } set { _a = value; } }
        public int B { get { return _b; } set { _b = value; } }
        public int C { get { return _c; } set { _c = value; } }
        public int N { get { return _n; } set { _n = value; } }
        public int M { get { return _m; } set { _m = value; } }
        public int K { get { return _k; } set { _k = value; } }
        public int L { get { return _l; } set { _l = value; } }
        public double Sum { get { return _sum; } set { _sum = value; } }

        // Задача 1a: Только одно из чисел четное
        public bool Task1a() => (_a % 2 == 0 && _b % 2 != 0) || (_a % 2 != 0 && _b % 2 == 0);

        // Задача 1b: Каждое число кратно трем
        public bool Task1b() => (_a % 3 == 0) && (_b % 3 == 0) && (_c % 3 == 0);

        // Задача 2a: N кратно 4 или 7
        public bool Task2a() => (_n % 4 == 0) || (_n % 7 == 0);

        // Задача 2b: N кратно 5 и не оканчивается нулем
        public bool Task2b() => (_n % 5 == 0) && (_n % 10 != 0);

        // Задача 3: n + m > k и !(n > k) или (m < l)
        public bool Task3() => (_n + _m > _k) && (!(_n > _k) || (_m < _l));

        // Задача 4: Сложное логическое условие
        public bool Task4() => (!(_n % 3 == 0) || (_n % 9 != 0)) && (!(_n % 4 == 0) || (_n % 5 == 0 && _n % 24 == 0));

        // Задача 5: Сложное логическое условие
        public bool Task5() => (_n > 1 || (_m == _l + _k && _k == 0)) && (!(_n > 2) || (_m * _m > _l * _l));

        // Задача 6: Расчет выплаты по вкладу
        public double Task6()
        {
            double rate;
            if (_sum < 50000)
                rate = 0.16;
            else if (_sum <= 100000)
                rate = 0.18;
            else
                rate = 0.18;
            return _sum + _sum * rate;
        }

        // Задача 7: N четное, кратно 7, не кратно 11 и 13
        public bool Task7() => (_n % 2 == 0) && (_n % 7 == 0) && (_n % 11 != 0) && (_n % 13 != 0);

        // Задача 8: N не кратно 3, кратно 7, оканчивается на 0
        public bool Task8() => (_n % 3 != 0) && (_n % 7 == 0) && (_n % 10 == 0);

        // Задача 9: Условие с k, l, m
        public bool Task9() => (_k == 0 && _l > _m) || (_k < 0 && 2 * _l - 3 * _m < _m);

        // Задача 10: Сложное условие
        public bool Task10() => (_n % 2 == 0) &&
                                (_n % 3 != 0) &&
                                (_n % 7 == 0) &&
                                (!(_n % 5 != 0) || (_n % 4 == 0)) &&
                                (!(_n % 8 == 0) || (_n % 11 == 0));
    }
}