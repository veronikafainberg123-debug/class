using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass3
    {
        private double _t, _p, _y, _n, _a, _x, _m, _k, _g, _u, _h, _f, _v, _r;

        public MyTestClass3(double t, double p, double y, double n, double a, double x, double m, double k, double g, double u, double h, double f, double v, double r)
        {
            _t = t;
            _p = p;
            _y = y;
            _n = n;
            _a = a;
            _x = x;
            _m = m;
            _k = k;
            _g = g;
            _u = u;
            _h = h;
            _f = f;
            _v = v;
            _r = r;
        }

        public double T { get { return _t; } set { _t = value; } }
        public double P { get { return _p; } set { _p = value; } }
        public double Y { get { return _y; } set { _y = value; } }
        public double N { get { return _n; } set { _n = value; } }
        public double A { get { return _a; } set { _a = value; } }
        public double X { get { return _x; } set { _x = value; } }
        public double M { get { return _m; } set { _m = value; } }
        public double K { get { return _k; } set { _k = value; } }
        public double G { get { return _g; } set { _g = value; } }
        public double U { get { return _u; } set { _u = value; } }
        public double H { get { return _h; } set { _h = value; } }
        public double F { get { return _f; } set { _f = value; } }
        public double V { get { return _v; } set { _v = value; } }
        public double R { get { return _r; } set { _r = value; } }

        // Task 1
        public double Task1()
        {
            return 3 * Math.Pow(_t, 2) + 3 * Math.Pow(_t, 5) + 4.9;
        }

        // Task 2
        public double Task2()
        {
            return Math.Log(Math.Pow(_p, 2) + Math.Pow(_y, 3)) + Math.Exp(_p);
        }

        // Task 3
        public double Task3()
        {
            return _n * (_y + 3.5) + Math.Sqrt(_y);
        }

        // Task 4
        public double Task4()
        {
            return 9.8 * Math.Pow(_a, 2) + 5.52 * Math.Cos(Math.Pow(_t, 5));
        }

        // Task 5
        public double Task5()
        {
            return 1.51 * Math.Cos(Math.Pow(_x, 2)) + 2 * Math.Pow(_x, 3);
        }

        // Task 6
        public double Task6()
        {
            return Math.Cos(2 * _y) + 3.6 * Math.Exp(_x);
        }

        // Task 7
        public double Task7()
        {
            return Math.Pow(_m, 2) + 2.8 * Math.Abs(_m) + 0.55;
        }

        // Task 8
        public double Task8()
        {
            return Math.Sqrt(Math.Abs(6 * Math.Pow(_y, 2) - 0.1 * _y + 4));
        }

        // Task 9
        public double Task9()
        {
            return Math.Log(_y + 0.95) + Math.Sin(Math.Pow(_x, 4));
        }

        // Task 10
        public double Task10()
        {
            return Math.Exp(_y) + 7.355 * Math.Pow(_k, 2) + Math.Pow(Math.Sin(_x), 2);
        }

        // Task 11
        public double Task11()
        {
            return 9.756 * Math.Pow(_y, 7) + 2 * Math.Tan(_x);
        }

        // Task 12
        public double Task12()
        {
            return 7 * Math.Pow(_t, 2) + 3 * Math.Sin(Math.Pow(_x, 3)) + 9.2;
        }

        // Task 13
        public double Task13()
        {
            return Math.Sqrt(Math.Abs(3 * Math.Pow(_y, 2) + 0.5 * _y + 4));
        }

        // Task 14
        public double Task14()
        {
            return Math.Abs(Math.Sqrt(Math.Pow(Math.Sin(_y), 2) + 6.835) + Math.Exp(_x));
        }

        // Task 15
        public double Task15()
        {
            return Math.Sin(Math.Pow(_y, 2)) - 2.8 * _y + Math.Sqrt(Math.Abs(_y));
        }

        // Task 16
        public double Task16()
        {
            return Math.Sqrt(Math.Cos(4 * Math.Pow(_y, 2)) + 7.151);
        }

        // Task 17
        public double Task17()
        {
            return 3 * Math.Pow(_y, 2) + Math.Sqrt(_y + 1);
        }

        // Task 18
        public double Task18()
        {
            return 3 * Math.Pow(_y, 2) + Math.Sqrt(Math.Pow(_y, 3) + 1);
        }

        // Task 19
        public double Task19()
        {
            return _n * Math.Sqrt(Math.Pow(_y, 3) + 1.09 * _g);
        }

        // Task 20
        public double Task20()
        {
            return Math.Exp(_k + _y) + Math.Tan(_x) * Math.Sqrt(_y);
        }

        // Task 21
        public double Task21()
        {
            return Math.Exp(_y + 5.5) + 9.1 * Math.Pow(_h, 3);
        }

        // Task 22
        public double Task22()
        {
            return Math.Sin(2 * _u) * Math.Log(2 * Math.Pow(_y, 2) + Math.Sqrt(_x));
        }

        // Task 23
        public double Task23()
        {
            return Math.Exp(2 * _y) + Math.Sin(_f);
        }

        // Task 24
        public double Task24()
        {
            return 2 * Math.Sin(0.214 * Math.Pow(_y, 5) + 1);
        }

        // Task 25
        public double Task25()
        {
            return Math.Exp(2 * _y) + Math.Sin(Math.Pow(_f, 2));
        }

        // Task 26
        public double Task26()
        {
            return Math.Pow(Math.Sin(Math.Pow(_p, 2) + 0.4), 3);
        }

        // Task 27
        public double Task27()
        {
            return 1.03 * _v + Math.Exp(2 * _y) + Math.Tan(Math.Abs(_x));
        }

        // Task 28
        public double Task28()
        {
            return Math.Exp(_y + _h) + Math.Sqrt(Math.Abs(6.4 * _y));
        }

        // Task 29
        public double Task29()
        {
            return 3 * Math.Pow(_y, 2) + Math.Sqrt(Math.Abs(_y + 1));
        }

        // Task 30
        public double Task30()
        {
            return Math.Exp(_y + _r) + 7.2 * Math.Sin(_r);
        }
    }
}