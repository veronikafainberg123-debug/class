using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass8
    {
        private int _a, _b, _c, _d;
        private int _x, _y, _z;
        private double _xD, _yD, _zD, _wD;
        private bool _aBool, _bBool, _cBool;

        public MyTestClass8() { }

        public MyTestClass8(int a)
        {
            _a = a;
        }

        public MyTestClass8(int a, int b, int c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public MyTestClass8(int x, int y, int z, bool unused)
        {
            _x = x;
            _y = y;
            _z = z;
        }

        public MyTestClass8(double x, double y)
        {
            _xD = x;
            _yD = y;
        }

        public MyTestClass8(double a, double b, double c, double d)
        {
            _xD = a;
            _yD = b;
            _zD = c;
            _wD = d;
        }

        public MyTestClass8(bool a, bool b, bool c)
        {
            _aBool = a;
            _bBool = b;
            _cBool = c;
        }

        public MyTestClass8(int x, int y, bool unused)
        {
            _x = x;
            _y = y;
        }

        public int A { get { return _a; } set { _a = value; } }
        public int B { get { return _b; } set { _b = value; } }
        public int C { get { return _c; } set { _c = value; } }
        public int D { get { return _d; } set { _d = value; } }
        public int X { get { return _x; } set { _x = value; } }
        public int Y { get { return _y; } set { _y = value; } }
        public int Z { get { return _z; } set { _z = value; } }
        public double XD { get { return _xD; } set { _xD = value; } }
        public double YD { get { return _yD; } set { _yD = value; } }
        public double ZD { get { return _zD; } set { _zD = value; } }
        public double WD { get { return _wD; } set { _wD = value; } }
        public bool ABool { get { return _aBool; } set { _aBool = value; } }
        public bool BBool { get { return _bBool; } set { _bBool = value; } }
        public bool CBool { get { return _cBool; } set { _cBool = value; } }

        // Задание 12: Проверка на трехзначное число
        public bool Task12() => (_a >= 100 && _a <= 999) || (_a <= -100 && _a >= -999);

        // Задание 13: Ровно одно число меньше 45
        public bool Task13()
        {
            int count = 0;
            if (_a < 45) count++;
            if (_b < 45) count++;
            if (_c < 45) count++;
            return count == 1;
        }

        // Задание 14: Не кратно 3 и оканчивается на 0
        public bool Task14() => (_a % 3 != 0) && (_a % 10 == 0);

        // Задание 15: Принадлежит интервалам [-137,-51] или [55,123]
        public bool Task15() => (_a >= -137 && _a <= -51) || (_a >= 55 && _a <= 123);

        // Задание 16: Ровно одно число кратно 5
        public bool Task16()
        {
            int count = 0;
            if (_x % 5 == 0) count++;
            if (_y % 5 == 0) count++;
            if (_z % 5 == 0) count++;
            return count == 1;
        }

        // Задание 17: Хотя бы одно число больше 80
        public bool Task17() => (_x > 80) || (_y > 80) || (_z > 80);

        // Задание 18: Логические выражения с A=true, B=false, C=false
        public bool Task18a() => _aBool && (!_bBool || _cBool);
        public bool Task18b() => _aBool && (!_bBool || _cBool);
        public bool Task18c() => _aBool || (!(_bBool && _cBool));

        // Задание 19: Логические выражения с A=false, B=false, C=true
        public bool Task19a() => ((!_aBool || !_bBool) && !_cBool);
        public bool Task19b() => ((!_aBool || !_bBool) && (_aBool || _bBool));
        public bool Task19c() => (_aBool && _bBool) || (_aBool && _cBool) || !_cBool;

        // Задание 20: Область определения
        public string Task20a() => "Область определения: все x";
        public string Task20b() => "Область определения: x != 3";

        // Задание 21: Логические выражения с X=false, Y=false, Z=true
        public bool Task21a() => (_x != 0 ? true : false) && (!(_y != 0) || (_z != 0));
        public bool Task21b() => (_x != 0) && (!(_y != 0) || (_z != 0));
        public bool Task21c() => (_x != 0) || (!(_y != 0 || _z != 0));

        // Задание 22: Логические выражения с x, y
        public bool Task22a() => !((_xD <= -5) && (_xD > 5));
        public bool Task22b() => (_xD >= -3.5 && _yD <= 8.1 && _xD != 0);

        // Задание 23: Отрицание принадлежности интервалам
        public bool Task23() => !((_a >= -10 && _a <= -1) || (_a >= 2 && _a <= 15));

        // Задание 24: Четырехзначное и не равно 4999
        public bool Task24() => (_a >= 1000 && _a <= 9999) && (_a != 4999);

        // Задание 25: Сравнение дробей
        public bool Task25() => (_xD / _yD) > (_zD / _wD);

        // Задание 26: Логические выражения с x, y
        public bool Task26a() => !((_y > 0) && (_x < 5));
        public bool Task26b() => (_y > 0 && _y <= 6 && _x < 7);

        // Задание 27: x > 3 или x < -1
        public bool Task27() => (_x > 3) || (_x < -1);
    }
}