using System;

namespace ConsoleApp1.MyTestAnswerClasses
{
    public class MyTestClass4
    {
        private double _y, _f, _d, _k, _w, _a, _r, _i, _m, _t, _n, _h, _j, _q, _p, _x, _c, _u, _v, _l;

        public MyTestClass4(double y, double f, double d, double k, double w, double a, double r, double i, double m, double t, double n, double h, double j, double q, double p, double x, double c, double u, double v, double l)
        {
            _y = y;
            _f = f;
            _d = d;
            _k = k;
            _w = w;
            _a = a;
            _r = r;
            _i = i;
            _m = m;
            _t = t;
            _n = n;
            _h = h;
            _j = j;
            _q = q;
            _p = p;
            _x = x;
            _c = c;
            _u = u;
            _v = v;
            _l = l;
        }

        public double Y { get { return _y; } set { _y = value; } }
        public double F { get { return _f; } set { _f = value; } }
        public double D { get { return _d; } set { _d = value; } }
        public double K { get { return _k; } set { _k = value; } }
        public double W { get { return _w; } set { _w = value; } }
        public double A { get { return _a; } set { _a = value; } }
        public double R { get { return _r; } set { _r = value; } }
        public double I { get { return _i; } set { _i = value; } }
        public double M { get { return _m; } set { _m = value; } }
        public double T { get { return _t; } set { _t = value; } }
        public double N { get { return _n; } set { _n = value; } }
        public double H { get { return _h; } set { _h = value; } }
        public double J { get { return _j; } set { _j = value; } }
        public double Q { get { return _q; } set { _q = value; } }
        public double P { get { return _p; } set { _p = value; } }
        public double X { get { return _x; } set { _x = value; } }
        public double C { get { return _c; } set { _c = value; } }
        public double U { get { return _u; } set { _u = value; } }
        public double V { get { return _v; } set { _v = value; } }
        public double L { get { return _l; } set { _l = value; } }

        public double Variant1()
        {
            return (Math.Exp(2 * _y) + Math.Sin(_f)) / Math.Log(3.8 * _y + _f);
        }

        public double Variant2()
        {
            return Math.Log(_d) + (3.5 * Math.Pow(_d, 2) + 1) / Math.Cos(2 * _y);
        }

        public double Variant3()
        {
            return (Math.Log(_k - _y) + Math.Pow(_y, 4)) / (Math.Exp(_y) + 2.355 * Math.Pow(_k, 2));
        }

        public double Variant4()
        {
            return (9.33 * Math.Pow(_w, 3) + Math.Sqrt(_w)) / (Math.Log(_y + 3.5) + Math.Sqrt(_y));
        }

        public double Variant5()
        {
            return (7.8 * Math.Pow(_a, 2) + 3.52 * _r) / (Math.Log(_a + 2 * _y) + Math.Exp(_y));
        }

        public double Variant6()
        {
            return (0.81 * Math.Cos(_i)) / (Math.Log(_y) + 2 * Math.Pow(_r, 3));
        }

        public double Variant7()
        {
            return (Math.Pow(_m, 2) + 2.8 * _m + 0.355) / (Math.Cos(2 * _y) + 3.6);
        }

        public double Variant8()
        {
            return (2.37 * Math.Sin(_t + 1)) / Math.Sqrt(4 * Math.Pow(_y, 2) - 0.1 * _y + 5);
        }

        public double Variant9()
        {
            return Math.Pow(_y + 2 * _w, 3) / Math.Log(_y + 0.75);
        }

        public double Variant10()
        {
            return (2 * _t + _y * Math.Cos(_t)) / Math.Sqrt(_y + 4.831);
        }

        public double Variant11()
        {
            return Math.Pow(_y, 2) + (0.5 * _n + 4.8) / Math.Sin(_y);
        }

        public double Variant12()
        {
            return (Math.Pow(Math.Sin(2 * _t + 1), 2) + 0.3) / Math.Log(_t + _y);
        }

        public double Variant13()
        {
            return (Math.Sin(2 * _y + _h) + Math.Pow(_h, 2)) / (Math.Exp(_h) + _y);
        }

        public double Variant14()
        {
            return (Math.Exp(_y + 25) + 7.1 * Math.Pow(_h, 3)) / Math.Log(Math.Sqrt(_y + 0.04 * _h));
        }

        public double Variant15()
        {
            return (2 * Math.Sin(0.354 * _y + 1)) / Math.Log(_y + 2 * _j);
        }

        public double Variant16()
        {
            return (4 * Math.Pow(_t, 3) + Math.Log(_r)) / (Math.Exp(_y + _r) - 7.2 * Math.Sin(_r));
        }

        public double Variant17()
        {
            return (Math.Pow(_y, 2) - 0.8 * _y + Math.Sqrt(_y)) / (23.1 * Math.Pow(_n, 2) + Math.Cos(_n));
        }

        public double Variant18()
        {
            return Math.Sqrt(Math.Pow(Math.Sin(_y), 2) + 6.835) / (Math.Log(_y + _k) + 3 * Math.Pow(_y, 2));
        }

        public double Variant19()
        {
            return Math.Log(0.7 * _y + 2 * _q) / Math.Sqrt(3 * Math.Pow(_y, 2) + 0.5 * _y + 4);
        }

        public double Variant20()
        {
            return (2 * Math.Pow(_t, 2) + 3 * _l + 7.2) / (Math.Log(_y) + Math.Exp(2 * _t));
        }

        public double Variant21()
        {
            return Math.Sqrt(_k + 2.6 * _p * Math.Sin(_k)) / (_x - Math.Pow(_d, 3));
        }

        public double Variant22()
        {
            return (4.351 * Math.Pow(_y, 3) + 2 * _t * Math.Log(_t)) / Math.Sqrt(Math.Cos(2 * _y) + 4.351);
        }

        public double Variant23()
        {
            return (Math.Pow(Math.Sin(_y), 2) + 0.3 * _d) / (Math.Exp(_y) + Math.Log(_d));
        }

        public double Variant24()
        {
            return Math.Log(2 * _k + 4.3) / (Math.Exp(_k + _y) + Math.Sqrt(_y));
        }

        public double Variant25()
        {
            return Math.Pow(Math.Cos(_c), 2) + (3 * Math.Pow(_t, 2) + 4) / Math.Sqrt(_c + _t);
        }

        public double Variant26()
        {
            return Math.Sin(2 * _u) / Math.Log(2 * _y + _u);
        }

        public double Variant27()
        {
            return Math.Pow(Math.Sin(_p + 0.4), 2) / (Math.Pow(_y, 2) + 7.325 * _p);
        }

        public double Variant28()
        {
            return (0.004 * _v + Math.Exp(2 * _y)) / Math.Exp(_y / 2);
        }

        public double Variant29()
        {
            return (0.355 * Math.Pow(_h, 2) - 4.355) / (Math.Exp(_y + _h) + Math.Sqrt(2.7 * _y));
        }

        public double Variant30()
        {
            return (3 * Math.Pow(_y, 2) + Math.Sqrt(_y + 1)) / (Math.Log(_p + _y) + Math.Exp(_p));
        }
    }
}