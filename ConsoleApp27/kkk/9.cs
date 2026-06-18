using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass6
    {
        private bool _a, _b, _c, _x, _y, _z;
        private int _xInt, _yInt, _zInt, _aInt, _bInt;
        private double _xDouble;

        public MyTestClass6()
        {
        }

        public MyTestClass6(bool a, bool b, bool c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public MyTestClass6(bool x, bool y, bool z, int xInt, int yInt, int zInt)
        {
            _x = x;
            _y = y;
            _z = z;
            _xInt = xInt;
            _yInt = yInt;
            _zInt = zInt;
        }

        public MyTestClass6(int aInt, int bInt, int xInt, int yInt, double xDouble)
        {
            _aInt = aInt;
            _bInt = bInt;
            _xInt = xInt;
            _yInt = yInt;
            _xDouble = xDouble;
        }

        public bool A { get { return _a; } set { _a = value; } }
        public bool B { get { return _b; } set { _b = value; } }
        public bool C { get { return _c; } set { _c = value; } }
        public bool X { get { return _x; } set { _x = value; } }
        public bool Y { get { return _y; } set { _y = value; } }
        public bool Z { get { return _z; } set { _z = value; } }
        public int XInt { get { return _xInt; } set { _xInt = value; } }
        public int YInt { get { return _yInt; } set { _yInt = value; } }
        public int ZInt { get { return _zInt; } set { _zInt = value; } }
        public int AInt { get { return _aInt; } set { _aInt = value; } }
        public int BInt { get { return _bInt; } set { _bInt = value; } }
        public double XDouble { get { return _xDouble; } set { _xDouble = value; } }

        // Задание 1: A = true, B = false, C = false
        public bool Task1_1() => ((_a || !_a && _b) || _c);
        public bool Task1_2() => (!_a || _a && (_b || _c));
        public bool Task1_3() => ((_a || _b && !_c) && _c);

        // Задание 2: X = false, Y = true, Z = false
        public bool Task2_1() => (_x && (!_z || _y) || !_z);
        public bool Task2_2() => (!_x || _x && (_y || _z));
        public bool Task2_3() => ((_x || _y && !_z) && _z);

        // Задание 3: x = 1, y = 2, z = 0
        public bool Task3_1() => ((_xInt != 0) || (_yInt != 0) || (_zInt != 0)) && (_yInt > _xInt);
        public bool Task3_2() => (_xInt >= 2) || (_yInt * _yInt == 5);
        public bool Task3_3() => (_xInt == 0) || (_yInt - 2 != 0);

        // Задание 4: A = 6
        public bool Task4() => (_aInt % 2 == 0) || (_aInt % 3 == 0);

        // Задание 5: A = 3, B = 5
        public bool Task5() => (_aInt % 2 != 0) && (_bInt % 2 != 0);

        // Задание 6: X = false, Y = false, Z = true
        public bool Task6_1() => (_x || _y && !_z);
        public bool Task6_2() => (!_x && !_y);
        public bool Task6_3() => ((!_x || _y) || _z);

        // Задание 7: x = 1
        public bool Task7_1() => (Math.Abs(Math.Cos(_xDouble)) > 1e-9);
        public bool Task7_2() => (_xDouble != 1);

        // Задание 8: x = 0, y = 2
        public bool Task8_1() => (_xInt >= 0) && (_yInt * _yInt == 4);
        public bool Task8_2() => ((_xInt != 0 || _yInt != 0) || (_yInt > _xInt));
        public bool Task8_3() => ((_xInt != 0 || _yInt != 0) || (_yInt > _xInt));

        // Задание 9: x = -1, y = 0
        public bool Task9_1() => ((_xInt == 0) || (_yInt < 0) || (_yInt > _xInt));
        public bool Task9_2() => ((_xInt != 0 || _yInt != 0) && (_yInt < _xInt));
        public bool Task9_3() => ((_xInt != 0 || _yInt != 0) && (_yInt < _xInt));

        // Задание 10: A = true, B = false, C = true
        public bool Task10_1() => (_a || !(_a && _b) || _c);
        public bool Task10_2() => (!_a || _c && !(_b || _c));
        public bool Task10_3() => ((_a || _b && !_c) || _a);

        // Задание 11: x = 0, y = 0
        public bool Task11_1() => ((_xInt == 0 || _yInt < 1) && (_yInt > _xInt));
        public bool Task11_2() => (_xInt == 0 || _yInt < 1);
    }
}