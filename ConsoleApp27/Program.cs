using System;
using ConsoleApp1.MyTestAnswerClasses;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1 - MyTestClass1  (Byte, Bool, Char, Double, Decimal, Object, String, Short, Int, Float, Long)");
            Console.WriteLine("2 - MyTestClass2  (Задачи 4-13: геометрические и логические задачи)");
            Console.WriteLine("3 - MyTestClass3  (Варианты 1-30: простые математические формулы)");
            Console.WriteLine("4 - MyTestClass4  (Варианты 1-30: сложные математические формулы)");
            Console.WriteLine("5 - MyTestClass5  (Варианты 1-30: формулы с тригонометрией)");
            Console.WriteLine("6 - MyTestClass6  (Логические выражения: задачи 1-11)");
            Console.WriteLine("7 - MyTestClass7  (Логические выражения и вычисления: задачи 1-10)");
            Console.WriteLine("8 - MyTestClass8  (Логические задачи: задания 12-27)");
            Console.WriteLine("9 - MyTestClass9  (Циклы и вычисления: задачи 1-14)");
            Console.WriteLine("10 - MyTestClass10 (Базовые математические операции: задачи 1-20)");
            Console.Write("Ваш выбор: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    // MyTestClass1
                    MyTestClass1 byteTest = new MyTestClass1();
                    byteTest.PrintByte();

                    BoolTestClass boolTest = new BoolTestClass();
                    boolTest.PrintBool();

                    CharTestClass charTest = new CharTestClass();
                    charTest.PrintChar();

                    DoubleTestClass doubleTest = new DoubleTestClass();
                    doubleTest.PrintDouble();

                    DecimalTestClass decimalTest = new DecimalTestClass();
                    decimalTest.PrintDecimal();

                    ObjectTestClass objectTest = new ObjectTestClass();
                    objectTest.PrintObject();

                    StringTestClass stringTest = new StringTestClass();
                    stringTest.PrintString();

                    ShortTestClass shortTest = new ShortTestClass();
                    shortTest.PrintShort();

                    IntTestClass intTest = new IntTestClass();
                    intTest.PrintInt();

                    FloatTestClass floatTest = new FloatTestClass();
                    floatTest.PrintFloat();

                    LongTestClass longTest = new LongTestClass();
                    longTest.PrintLong();
                    break;

                case 2:
                    // MyTestClass2
                    MyTestClass2 myTestClass2 = new MyTestClass2();

                    Console.WriteLine("Выберите задачу от 4 до 13: ");
                    int task2 = Convert.ToInt32(Console.ReadLine());

                    switch (task2)
                    {
                        case 4:
                            Console.WriteLine("Выбрать вариант от 1 до 3");
                            int var4 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task4(var4);
                            break;

                        case 5:
                            Console.WriteLine("Введите номер месяца: ");
                            int month = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task5(month);
                            break;

                        case 6:
                            Console.WriteLine("Выбрать вариант от 1 до 3: ");
                            int var6 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task6(var6);
                            break;

                        case 7:
                            Console.WriteLine("Введите вариант от 1 до 3: ");
                            int var7 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task7(var7);
                            break;

                        case 8:
                            Console.WriteLine("Выберите вариант от 1 до 3: ");
                            int var8 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task8(var8);
                            break;

                        case 9:
                            Console.WriteLine("Выберите оператора (вариант 1-3): ");
                            int operatorVariant = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Введите минуты в будние дни: ");
                            double minBudny = Convert.ToDouble(Console.ReadLine());
                            Console.Write("Введите минуты в выходные дни: ");
                            double minVikhodnoy = Convert.ToDouble(Console.ReadLine());
                            myTestClass2.Task9(operatorVariant, minBudny, minVikhodnoy);
                            break;

                        case 10:
                            Console.WriteLine("Введите тему (1-3): ");
                            int themeVariant = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Введите вариант (a,b,c): ");
                            string variantLetter = Console.ReadLine();
                            myTestClass2.Task10(themeVariant, variantLetter);
                            break;

                        case 11:
                            Console.WriteLine("Выбрать вариант от 1 до 3: ");
                            int var11 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task11(var11);
                            break;

                        case 12:
                            Console.WriteLine("Выберите вариант от 1 до 3: ");
                            int var12 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task12(var12);
                            break;

                        case 13:
                            Console.WriteLine("Выберите вариант от 1 до 3: ");
                            int var13 = Convert.ToInt32(Console.ReadLine());
                            myTestClass2.Task13(var13);
                            break;

                        default:
                            Console.WriteLine("Ошибка ввода данных");
                            break;
                    }
                    break;

                case 3:
                    // MyTestClass3
                    Console.WriteLine("Выберите вариант от 1 до 30: ");
                    int variant3 = Convert.ToInt32(Console.ReadLine());

                    double t3 = 0, p3 = 0, y3 = 0, n3 = 0, a3 = 0, x3 = 0, m3 = 0, k3 = 0, g3 = 0, u3 = 0;
                    double h3 = 0, f3 = 0, v3 = 0, r3 = 0;
                    string resultName3 = "";
                    double result3 = 0;

                    switch (variant3)
                    {
                        case 1:
                            Console.WriteLine("Введите t: ");
                            t3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_1 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_1.Task1();
                            resultName3 = "R";
                            break;

                        case 2:
                            Console.WriteLine("Введите p: ");
                            p3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_2 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_2.Task2();
                            resultName3 = "K";
                            break;

                        case 3:
                            Console.WriteLine("Введите n: ");
                            n3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_3 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_3.Task3();
                            resultName3 = "G";
                            break;

                        case 4:
                            Console.WriteLine("Введите a: ");
                            a3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите t: ");
                            t3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_4 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_4.Task4();
                            resultName3 = "D";
                            break;

                        case 5:
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_5 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_5.Task5();
                            resultName3 = "L";
                            break;

                        case 6:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_6 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_6.Task6();
                            resultName3 = "M";
                            break;

                        case 7:
                            Console.WriteLine("Введите m: ");
                            m3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_7 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_7.Task7();
                            resultName3 = "N";
                            break;

                        case 8:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_8 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_8.Task8();
                            resultName3 = "T";
                            break;

                        case 9:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_9 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_9.Task9();
                            resultName3 = "V";
                            break;

                        case 10:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите k: ");
                            k3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_10 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_10.Task10();
                            resultName3 = "U";
                            break;

                        case 11:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_11 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_11.Task11();
                            resultName3 = "S";
                            break;

                        case 12:
                            Console.WriteLine("Введите t: ");
                            t3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_12 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_12.Task12();
                            resultName3 = "K";
                            break;

                        case 13:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_13 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_13.Task13();
                            resultName3 = "E";
                            break;

                        case 14:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_14 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_14.Task14();
                            resultName3 = "R";
                            break;

                        case 15:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_15 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_15.Task15();
                            resultName3 = "H";
                            break;

                        case 16:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_16 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_16.Task16();
                            resultName3 = "S";
                            break;

                        case 17:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_17 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_17.Task17();
                            resultName3 = "N";
                            break;

                        case 18:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_18 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_18.Task18();
                            resultName3 = "Z";
                            break;

                        case 19:
                            Console.WriteLine("Введите n: ");
                            n3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите g: ");
                            g3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_19 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_19.Task19();
                            resultName3 = "P";
                            break;

                        case 20:
                            Console.WriteLine("Введите k: ");
                            k3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_20 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_20.Task20();
                            resultName3 = "U";
                            break;

                        case 21:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите h: ");
                            h3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_21 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_21.Task21();
                            resultName3 = "P";
                            break;

                        case 22:
                            Console.WriteLine("Введите u: ");
                            u3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_22 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_22.Task22();
                            resultName3 = "T";
                            break;

                        case 23:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите f: ");
                            f3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_23 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_23.Task23();
                            resultName3 = "G";
                            break;

                        case 24:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_24 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_24.Task24();
                            resultName3 = "F";
                            break;

                        case 25:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите f: ");
                            f3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_25 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_25.Task25();
                            resultName3 = "G";
                            break;

                        case 26:
                            Console.WriteLine("Введите p: ");
                            p3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_26 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_26.Task26();
                            resultName3 = "Z";
                            break;

                        case 27:
                            Console.WriteLine("Введите v: ");
                            v3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_27 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_27.Task27();
                            resultName3 = "W";
                            break;

                        case 28:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите h: ");
                            h3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_28 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_28.Task28();
                            resultName3 = "T";
                            break;

                        case 29:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_29 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_29.Task29();
                            resultName3 = "N";
                            break;

                        case 30:
                            Console.WriteLine("Введите y: ");
                            y3 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите r: ");
                            r3 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass3 myTestClass3_30 = new MyTestClass3(t3, p3, y3, n3, a3, x3, m3, k3, g3, u3, h3, f3, v3, r3);
                            result3 = myTestClass3_30.Task30();
                            resultName3 = "W";
                            break;

                        default:
                            Console.WriteLine("Неверный номер варианта!");
                            return;
                    }

                    Console.WriteLine($"Вариант {variant3}: {resultName3} = {result3}");
                    break;

                case 4:
                    // MyTestClass4
                    Console.WriteLine("Выберите вариант от 1 до 30: ");
                    int variant4 = Convert.ToInt32(Console.ReadLine());

                    double y4 = 0, f4 = 0, d4 = 0, k4 = 0, w4 = 0, a4 = 0, r4 = 0, i4 = 0, m4 = 0, t4 = 0;
                    double n4 = 0, h4 = 0, j4 = 0, q4 = 0, p4 = 0, x4 = 0, c4 = 0, u4 = 0, v4 = 0, l4 = 0;
                    string resultName4 = "";
                    double result4 = 0;

                    switch (variant4)
                    {
                        case 1:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите f: ");
                            f4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_1 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_1.Variant1();
                            resultName4 = "G";
                            break;

                        case 2:
                            Console.WriteLine("Введите d: ");
                            d4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_2 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_2.Variant2();
                            resultName4 = "F";
                            break;

                        case 3:
                            Console.WriteLine("Введите k: ");
                            k4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_3 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_3.Variant3();
                            resultName4 = "U";
                            break;

                        case 4:
                            Console.WriteLine("Введите w: ");
                            w4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_4 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_4.Variant4();
                            resultName4 = "G";
                            break;

                        case 5:
                            Console.WriteLine("Введите a: ");
                            a4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите r: ");
                            r4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_5 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_5.Variant5();
                            resultName4 = "D";
                            break;

                        case 6:
                            Console.WriteLine("Введите i: ");
                            i4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите r: ");
                            r4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_6 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_6.Variant6();
                            resultName4 = "L";
                            break;

                        case 7:
                            Console.WriteLine("Введите m: ");
                            m4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_7 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_7.Variant7();
                            resultName4 = "N";
                            break;

                        case 8:
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_8 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_8.Variant8();
                            resultName4 = "T";
                            break;

                        case 9:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите w: ");
                            w4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_9 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_9.Variant9();
                            resultName4 = "V";
                            break;

                        case 10:
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_10 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_10.Variant10();
                            resultName4 = "Z";
                            break;

                        case 11:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите n: ");
                            n4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_11 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_11.Variant11();
                            resultName4 = "D";
                            break;

                        case 12:
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_12 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_12.Variant12();
                            resultName4 = "R";
                            break;

                        case 13:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите h: ");
                            h4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_13 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_13.Variant13();
                            resultName4 = "A";
                            break;

                        case 14:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите h: ");
                            h4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_14 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_14.Variant14();
                            resultName4 = "P";
                            break;

                        case 15:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите j: ");
                            j4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_15 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_15.Variant15();
                            resultName4 = "F";
                            break;

                        case 16:
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите r: ");
                            r4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_16 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_16.Variant16();
                            resultName4 = "W";
                            break;

                        case 17:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите n: ");
                            n4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_17 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_17.Variant17();
                            resultName4 = "H";
                            break;

                        case 18:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите k: ");
                            k4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_18 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_18.Variant18();
                            resultName4 = "R";
                            break;

                        case 19:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите q: ");
                            q4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_19 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_19.Variant19();
                            resultName4 = "E";
                            break;

                        case 20:
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите l: ");
                            l4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_20 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_20.Variant20();
                            resultName4 = "K";
                            break;

                        case 21:
                            Console.WriteLine("Введите k: ");
                            k4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите p: ");
                            p4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите d: ");
                            d4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_21 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_21.Variant21();
                            resultName4 = "Q";
                            break;

                        case 22:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_22 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_22.Variant22();
                            resultName4 = "S";
                            break;

                        case 23:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите d: ");
                            d4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_23 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_23.Variant23();
                            resultName4 = "R";
                            break;

                        case 24:
                            Console.WriteLine("Введите k: ");
                            k4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_24 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_24.Variant24();
                            resultName4 = "U";
                            break;

                        case 25:
                            Console.WriteLine("Введите c: ");
                            c4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите t: ");
                            t4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_25 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_25.Variant25();
                            resultName4 = "L";
                            break;

                        case 26:
                            Console.WriteLine("Введите u: ");
                            u4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_26 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_26.Variant26();
                            resultName4 = "T";
                            break;

                        case 27:
                            Console.WriteLine("Введите p: ");
                            p4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_27 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_27.Variant27();
                            resultName4 = "Z";
                            break;

                        case 28:
                            Console.WriteLine("Введите v: ");
                            v4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_28 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_28.Variant28();
                            resultName4 = "W";
                            break;

                        case 29:
                            Console.WriteLine("Введите h: ");
                            h4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_29 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_29.Variant29();
                            resultName4 = "T";
                            break;

                        case 30:
                            Console.WriteLine("Введите y: ");
                            y4 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите p: ");
                            p4 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass4 myTestClass4_30 = new MyTestClass4(y4, f4, d4, k4, w4, a4, r4, i4, m4, t4, n4, h4, j4, q4, p4, x4, c4, u4, v4, l4);
                            result4 = myTestClass4_30.Variant30();
                            resultName4 = "N";
                            break;

                        default:
                            Console.WriteLine("Неверный номер варианта!");
                            return;
                    }

                    Console.WriteLine($"Вариант {variant4}: {resultName4} = {result4}");
                    break;

                case 5:
                    // MyTestClass5
                    Console.WriteLine("Выберите вариант от 1 до 30: ");
                    int variant5 = Convert.ToInt32(Console.ReadLine());

                    double x5 = 0, a5 = 0, c5 = 0, t5 = 0, y5 = 0, h5 = 0, z5 = 0, b5 = 0, d5 = 0, m5 = 0;
                    double k5 = 0, p5 = 0, r5 = 0, i5 = 0, u5 = 0, v5 = 0, w5 = 0, f5 = 0, g5 = 0, s5 = 0;
                    string resultName5 = "";
                    double result5 = 0;

                    switch (variant5)
                    {
                        case 1:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_1 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_1.Variant1();
                            resultName5 = "L";
                            break;

                        case 2:
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите t: ");
                            t5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_2 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_2.Variant2();
                            resultName5 = "L";
                            break;

                        case 3:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите h: ");
                            h5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_3 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_3.Variant3();
                            resultName5 = "A";
                            break;

                        case 4:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_4 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_4.Variant4();
                            resultName5 = "F";
                            break;

                        case 5:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_5 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_5.Variant5();
                            resultName5 = "G";
                            break;

                        case 6:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_6 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_6.Variant6();
                            resultName5 = "K";
                            break;

                        case 7:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_7 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_7.Variant7();
                            resultName5 = "D";
                            break;

                        case 8:
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_8 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_8.Variant8();
                            resultName5 = "P";
                            break;

                        case 9:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите d: ");
                            d5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_9 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_9.Variant9();
                            resultName5 = "R";
                            break;

                        case 10:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_10 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_10.Variant10();
                            resultName5 = "U";
                            break;

                        case 11:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_11 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_11.Variant11();
                            resultName5 = "I";
                            break;

                        case 12:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_12 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_12.Variant12();
                            resultName5 = "G";
                            break;

                        case 13:
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_13 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_13.Variant13();
                            resultName5 = "R";
                            break;

                        case 14:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_14 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_14.Variant14();
                            resultName5 = "R";
                            break;

                        case 15:
                            Console.WriteLine("Введите m: ");
                            m5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_15 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_15.Variant15();
                            resultName5 = "N";
                            break;

                        case 16:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_16 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_16.Variant16();
                            resultName5 = "P";
                            break;

                        case 17:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_17 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_17.Variant17();
                            resultName5 = "I";
                            break;

                        case 18:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите t: ");
                            t5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_18 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_18.Variant18();
                            resultName5 = "S";
                            break;

                        case 19:
                            Console.WriteLine("Введите k: ");
                            k5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_19 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_19.Variant19();
                            resultName5 = "D";
                            break;

                        case 20:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_20 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_20.Variant20();
                            resultName5 = "U";
                            break;

                        case 21:
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_21 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_21.Variant21();
                            resultName5 = "N";
                            break;

                        case 22:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_22 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_22.Variant22();
                            resultName5 = "F";
                            break;

                        case 23:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_23 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_23.Variant23();
                            resultName5 = "F";
                            break;

                        case 24:
                            Console.WriteLine("Введите b: ");
                            b5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_24 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_24.Variant24();
                            resultName5 = "f";
                            break;

                        case 25:
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_25 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_25.Variant25();
                            resultName5 = "J";
                            break;

                        case 26:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите k: ");
                            k5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_26 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_26.Variant26();
                            resultName5 = "U";
                            break;

                        case 27:
                            Console.WriteLine("Введите a: ");
                            a5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_27 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_27.Variant27();
                            resultName5 = "P";
                            break;

                        case 28:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите z: ");
                            z5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите c: ");
                            c5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_28 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_28.Variant28();
                            resultName5 = "G";
                            break;

                        case 29:
                            Console.WriteLine("Введите y: ");
                            y5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите d: ");
                            d5 = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_29 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_29.Variant29();
                            resultName5 = "R";
                            break;

                        case 30:
                            Console.WriteLine("Введите x: ");
                            x5 = Convert.ToDouble(Console.ReadLine());
                            MyTestClass5 myTestClass5_30 = new MyTestClass5(x5, a5, c5, t5, y5, h5, z5, b5, d5, m5, k5, p5, r5, i5, u5, v5, w5, f5, g5, s5);
                            result5 = myTestClass5_30.Variant30();
                            resultName5 = "K";
                            break;

                        default:
                            Console.WriteLine("Неверный номер варианта!");
                            return;
                    }

                    Console.WriteLine($"Вариант {variant5}: {resultName5} = {result5}");
                    break;


                case 6:
                    // MyTestClass6
                    Console.WriteLine("Выберите задание от 1 до 11: ");
                    int task6 = Convert.ToInt32(Console.ReadLine());

                    switch (task6)
                    {
                        case 1:
                            MyTestClass6 myTestClass6_1 = new MyTestClass6(true, false, false);
                            Console.WriteLine("Задание 1");
                            Console.WriteLine($"((A || !A && B) || C) = {(myTestClass6_1.Task1_1() ? "1" : "0")}");
                            Console.WriteLine($"(!A || A && (B || C)) = {(myTestClass6_1.Task1_2() ? "1" : "0")}");
                            Console.WriteLine($"((A || B && !C) && C) = {(myTestClass6_1.Task1_3() ? "1" : "0")}");
                            break;

                        case 2:
                            MyTestClass6 myTestClass6_2 = new MyTestClass6(false, true, false, 0, 0, 0);
                            Console.WriteLine("Задание 2");
                            Console.WriteLine($"(X && (!Z || Y) || !Z) = {(myTestClass6_2.Task2_1() ? "1" : "0")}");
                            Console.WriteLine($"(!X || X && (Y || Z)) = {(myTestClass6_2.Task2_2() ? "1" : "0")}");
                            Console.WriteLine($"((X || Y && !Z) && Z) = {(myTestClass6_2.Task2_3() ? "1" : "0")}");
                            break;

                        case 3:
                            MyTestClass6 myTestClass6_3 = new MyTestClass6(false, false, false, 1, 2, 0);
                            Console.WriteLine("Задание 3");
                            Console.WriteLine($"((x != 0) || (y != 0) || (z != 0)) && (y > x) = {(myTestClass6_3.Task3_1() ? "1" : "0")}");
                            Console.WriteLine($"((x >= 2) || (y * y == 5)) = {(myTestClass6_3.Task3_2() ? "1" : "0")}");
                            Console.WriteLine($"((x == 0) || (y - 2 != 0)) = {(myTestClass6_3.Task3_3() ? "1" : "0")}");
                            break;

                        case 4:
                            MyTestClass6 myTestClass6_4 = new MyTestClass6(6, 0, 0, 0, 0);
                            Console.WriteLine("Задание 4");
                            Console.WriteLine($"((A % 2 == 0) || (A % 3 == 0)) = {(myTestClass6_4.Task4() ? "1" : "0")}");
                            break;

                        case 5:
                            MyTestClass6 myTestClass6_5 = new MyTestClass6(3, 5, 0, 0, 0);
                            Console.WriteLine("Задание 5");
                            Console.WriteLine($"((A % 2 != 0) && (B % 2 != 0)) = {(myTestClass6_5.Task5() ? "1" : "0")}");
                            break;

                        case 6:
                            MyTestClass6 myTestClass6_6 = new MyTestClass6(false, false, true, 0, 0, 0);
                            Console.WriteLine("Задание 6");
                            Console.WriteLine($"(X || Y && !Z) = {(myTestClass6_6.Task6_1() ? "1" : "0")}");
                            Console.WriteLine($"(!X && !Y) = {(myTestClass6_6.Task6_2() ? "1" : "0")}");
                            Console.WriteLine($"((!X || Y) || Z) = {(myTestClass6_6.Task6_3() ? "1" : "0")}");
                            break;

                        case 7:
                            MyTestClass6 myTestClass6_7 = new MyTestClass6(0, 0, 0, 0, 1.0);
                            Console.WriteLine("Задание 7");
                            Console.WriteLine($"(|cos(x)| > 1e-9) = {(myTestClass6_7.Task7_1() ? "1" : "0")}");
                            Console.WriteLine($"(x != 1) = {(myTestClass6_7.Task7_2() ? "1" : "0")}");
                            break;

                        case 8:
                            MyTestClass6 myTestClass6_8 = new MyTestClass6(0, 0, 0, 2, 0);
                            Console.WriteLine("Задание 8");
                            Console.WriteLine($"((x >= 0) && (y * y == 4)) = {(myTestClass6_8.Task8_1() ? "1" : "0")}");
                            Console.WriteLine($"((x != 0 || y != 0) || (y > x)) = {(myTestClass6_8.Task8_2() ? "1" : "0")}");
                            Console.WriteLine($"((x != 0 || y != 0) || (y > x)) = {(myTestClass6_8.Task8_3() ? "1" : "0")}");
                            break;

                        case 9:
                            MyTestClass6 myTestClass6_9 = new MyTestClass6(0, 0, -1, 0, 0);
                            Console.WriteLine("Задание 9");
                            Console.WriteLine($"((x == 0) || (y < 0) || (y > x)) = {(myTestClass6_9.Task9_1() ? "1" : "0")}");
                            Console.WriteLine($"((x != 0 || y != 0) && (y < x)) = {(myTestClass6_9.Task9_2() ? "1" : "0")}");
                            Console.WriteLine($"((x != 0 || y != 0) && (y < x)) = {(myTestClass6_9.Task9_3() ? "1" : "0")}");
                            break;

                        case 10:
                            MyTestClass6 myTestClass6_10 = new MyTestClass6(true, false, true);
                            Console.WriteLine("Задание 10");
                            Console.WriteLine($"(A || !(A && B) || C) = {(myTestClass6_10.Task10_1() ? "1" : "0")}");
                            Console.WriteLine($"(!A || C && !(B || C)) = {(myTestClass6_10.Task10_2() ? "1" : "0")}");
                            Console.WriteLine($"((A || B && !C) || A) = {(myTestClass6_10.Task10_3() ? "1" : "0")}");
                            break;

                        case 11:
                            MyTestClass6 myTestClass6_11 = new MyTestClass6(0, 0, 0, 0, 0);
                            Console.WriteLine("Задание 11");
                            Console.WriteLine($"((x == 0 || y < 1) && (y > x)) = {(myTestClass6_11.Task11_1() ? "1" : "0")}");
                            Console.WriteLine($"((x == 0 || y < 1)) = {(myTestClass6_11.Task11_2() ? "1" : "0")}");
                            break;

                        default:
                            Console.WriteLine("Неверный номер задания!");
                            break;
                    }
                    break;



                case 7:
                    // MyTestClass7
                    {
                        Console.WriteLine("Выберите задачу от 1 до 10: ");
                        int task7 = Convert.ToInt32(Console.ReadLine());

                        switch (task7)
                        {
                            case 1:
                                {
                                    Console.WriteLine("Задача 1");
                                    Console.WriteLine("Введите A и B:");
                                    int a1 = Convert.ToInt32(Console.ReadLine());
                                    int b1 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_1a = new MyTestClass7(a1, b1);
                                    Console.WriteLine($"1a) Только одно из чисел четное: {myTestClass7_1a.Task1a()}");

                                    Console.WriteLine("Введите A, B, C:");
                                    int a1b = Convert.ToInt32(Console.ReadLine());
                                    int b1b = Convert.ToInt32(Console.ReadLine());
                                    int c1b = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_1b = new MyTestClass7(a1b, b1b, c1b);
                                    Console.WriteLine($"1b) Каждое кратно трем: {myTestClass7_1b.Task1b()}");
                                }
                                break;

                            case 2:
                                {
                                    Console.WriteLine("Задача 2");
                                    Console.WriteLine("Введите N:");
                                    int n2 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_2 = new MyTestClass7(n2);
                                    Console.WriteLine($"2a) N кратно 4 или 7: {myTestClass7_2.Task2a()}");
                                    Console.WriteLine($"2b) N кратно 5 и не оканчивается нулем: {myTestClass7_2.Task2b()}");
                                }
                                break;

                            case 3:
                                {
                                    Console.WriteLine("Задача 3");
                                    Console.WriteLine("Введите n, m, k, l:");
                                    int n3_7 = Convert.ToInt32(Console.ReadLine());
                                    int m3_7 = Convert.ToInt32(Console.ReadLine());
                                    int k3_7 = Convert.ToInt32(Console.ReadLine());
                                    int l3_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_3 = new MyTestClass7(n3_7, m3_7, k3_7, l3_7);
                                    Console.WriteLine($"3) Условие выполнено: {myTestClass7_3.Task3()}");
                                }
                                break;

                            case 4:
                                {
                                    Console.WriteLine("Задача 4");
                                    Console.WriteLine("Введите N:");
                                    int n4_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_4 = new MyTestClass7(n4_7);
                                    Console.WriteLine($"4) Условие выполнено: {myTestClass7_4.Task4()}");
                                }
                                break;

                            case 5:
                                {
                                    Console.WriteLine("Задача 5");
                                    Console.WriteLine("Введите k, l, m, n:");
                                    int k5_7 = Convert.ToInt32(Console.ReadLine());
                                    int l5_7 = Convert.ToInt32(Console.ReadLine());
                                    int m5_7 = Convert.ToInt32(Console.ReadLine());
                                    int n5_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_5 = new MyTestClass7(n5_7, m5_7, k5_7, l5_7);
                                    Console.WriteLine($"5) Условие выполнено: {myTestClass7_5.Task5()}");
                                }
                                break;

                            case 6:
                                {
                                    Console.WriteLine("Задача 6");
                                    Console.WriteLine("Введите сумму вклада:");
                                    double sum6 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass7 myTestClass7_6 = new MyTestClass7(sum6);
                                    Console.WriteLine($"Сумма выплаты: {myTestClass7_6.Task6()}");
                                }
                                break;

                            case 7:
                                {
                                    Console.WriteLine("Задача 7");
                                    Console.WriteLine("Введите N:");
                                    int n7_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_7 = new MyTestClass7(n7_7);
                                    Console.WriteLine($"7) Условие выполнено: {myTestClass7_7.Task7()}");
                                }
                                break;

                            case 8:
                                {
                                    Console.WriteLine("Задача 8");
                                    Console.WriteLine("Введите N:");
                                    int n8_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_8 = new MyTestClass7(n8_7);
                                    Console.WriteLine($"8) Условие выполнено: {myTestClass7_8.Task8()}");
                                }
                                break;

                            case 9:
                                {
                                    Console.WriteLine("Задача 9");
                                    Console.WriteLine("Введите k, l, m:");
                                    int k9_7 = Convert.ToInt32(Console.ReadLine());
                                    int l9_7 = Convert.ToInt32(Console.ReadLine());
                                    int m9_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_9 = new MyTestClass7(k9_7, l9_7, m9_7, false);
                                    Console.WriteLine($"9) Условие выполнено: {myTestClass7_9.Task9()}");
                                }
                                break;

                            case 10:
                                {
                                    Console.WriteLine("Задача 10");
                                    Console.WriteLine("Введите N:");
                                    int n10_7 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass7 myTestClass7_10 = new MyTestClass7(n10_7);
                                    Console.WriteLine($"10) Условие выполнено: {myTestClass7_10.Task10()}");
                                }
                                break;

                            default:
                                Console.WriteLine("Ошибка: введите номер задачи от 1 до 10");
                                break;
                        }
                    }
                    break;



                case 8:
                    // MyTestClass8
                    {
                        Console.WriteLine("Выберите задачу от 12 до 27: ");
                        int task8 = Convert.ToInt32(Console.ReadLine());

                        switch (task8)
                        {
                            case 12:
                                {
                                    Console.WriteLine("Задача 12");
                                    Console.Write("Введите A: ");
                                    int a12 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_12 = new MyTestClass8(a12);
                                    Console.WriteLine($"Результат: {myTestClass8_12.Task12()}");
                                }
                                break;

                            case 13:
                                {
                                    Console.WriteLine("Задача 13");
                                    Console.Write("Введите A, B, C: ");
                                    int a13 = Convert.ToInt32(Console.ReadLine());
                                    int b13 = Convert.ToInt32(Console.ReadLine());
                                    int c13 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_13 = new MyTestClass8(a13, b13, c13);
                                    Console.WriteLine($"Результат: {myTestClass8_13.Task13()}");
                                }
                                break;

                            case 14:
                                {
                                    Console.WriteLine("Задача 14");
                                    Console.Write("Введите A: ");
                                    int a14 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_14 = new MyTestClass8(a14);
                                    Console.WriteLine($"Результат: {myTestClass8_14.Task14()}");
                                }
                                break;

                            case 15:
                                {
                                    Console.WriteLine("Задача 15");
                                    Console.Write("Введите A: ");
                                    int a15 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_15 = new MyTestClass8(a15);
                                    Console.WriteLine($"Результат: {myTestClass8_15.Task15()}");
                                }
                                break;

                            case 16:
                                {
                                    Console.WriteLine("Задача 16");
                                    Console.Write("Введите X, Y, Z: ");
                                    int x16 = Convert.ToInt32(Console.ReadLine());
                                    int y16 = Convert.ToInt32(Console.ReadLine());
                                    int z16 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_16 = new MyTestClass8(x16, y16, z16, false);
                                    Console.WriteLine($"Результат: {myTestClass8_16.Task16()}");
                                }
                                break;

                            case 17:
                                {
                                    Console.WriteLine("Задача 17");
                                    Console.Write("Введите X, Y, Z: ");
                                    int x17 = Convert.ToInt32(Console.ReadLine());
                                    int y17 = Convert.ToInt32(Console.ReadLine());
                                    int z17 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_17 = new MyTestClass8(x17, y17, z17, false);
                                    Console.WriteLine($"Результат: {myTestClass8_17.Task17()}");
                                }
                                break;

                            case 18:
                                {
                                    Console.WriteLine("Задача 18");
                                    MyTestClass8 myTestClass8_18 = new MyTestClass8(true, false, false);
                                    Console.WriteLine($"a) {myTestClass8_18.Task18a()}");
                                    Console.WriteLine($"б) {myTestClass8_18.Task18b()}");
                                    Console.WriteLine($"в) {myTestClass8_18.Task18c()}");
                                }
                                break;

                            case 19:
                                {
                                    Console.WriteLine("Задача 19");
                                    MyTestClass8 myTestClass8_19 = new MyTestClass8(false, false, true);
                                    Console.WriteLine($"a) {myTestClass8_19.Task19a()}");
                                    Console.WriteLine($"б) {myTestClass8_19.Task19b()}");
                                    Console.WriteLine($"в) {myTestClass8_19.Task19c()}");
                                }
                                break;

                            case 20:
                                {
                                    Console.WriteLine("Задача 20");
                                    MyTestClass8 myTestClass8_20 = new MyTestClass8();
                                    Console.WriteLine($"a) {myTestClass8_20.Task20a()}");
                                    Console.WriteLine($"б) {myTestClass8_20.Task20b()}");
                                }
                                break;

                            case 21:
                                {
                                    Console.WriteLine("Задача 21");
                                    MyTestClass8 myTestClass8_21 = new MyTestClass8(0, 0, 1, false);
                                    Console.WriteLine($"a) {myTestClass8_21.Task21a()}");
                                    Console.WriteLine($"б) {myTestClass8_21.Task21b()}");
                                    Console.WriteLine($"в) {myTestClass8_21.Task21c()}");
                                }
                                break;

                            case 22:
                                {
                                    Console.WriteLine("Задача 22");
                                    Console.Write("Введите x: ");
                                    double x22 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите y: ");
                                    double y22 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass8 myTestClass8_22 = new MyTestClass8(x22, y22);
                                    Console.WriteLine($"a) {myTestClass8_22.Task22a()}");
                                    Console.WriteLine($"б) {myTestClass8_22.Task22b()}");
                                }
                                break;

                            case 23:
                                {
                                    Console.WriteLine("Задача 23");
                                    Console.Write("Введите A: ");
                                    int a23 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_23 = new MyTestClass8(a23);
                                    Console.WriteLine($"Результат: {myTestClass8_23.Task23()}");
                                }
                                break;

                            case 24:
                                {
                                    Console.WriteLine("Задача 24");
                                    Console.Write("Введите A: ");
                                    int a24 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_24 = new MyTestClass8(a24);
                                    Console.WriteLine($"Результат: {myTestClass8_24.Task24()}");
                                }
                                break;

                            case 25:
                                {
                                    Console.WriteLine("Задача 25");
                                    Console.Write("Введите A, B, C, D: ");
                                    double a25 = Convert.ToDouble(Console.ReadLine());
                                    double b25 = Convert.ToDouble(Console.ReadLine());
                                    double c25 = Convert.ToDouble(Console.ReadLine());
                                    double d25 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass8 myTestClass8_25 = new MyTestClass8(a25, b25, c25, d25);
                                    Console.WriteLine($"Результат: {myTestClass8_25.Task25()}");
                                }
                                break;

                            case 26:
                                {
                                    Console.WriteLine("Задача 26");
                                    Console.Write("Введите x: ");
                                    int x26 = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("Введите y: ");
                                    int y26 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_26 = new MyTestClass8(x26, y26, false);
                                    Console.WriteLine($"a) {myTestClass8_26.Task26a()}");
                                    Console.WriteLine($"б) {myTestClass8_26.Task26b()}");
                                }
                                break;

                            case 27:
                                {
                                    Console.WriteLine("Задача 27");
                                    Console.Write("Введите x: ");
                                    int x27 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass8 myTestClass8_27 = new MyTestClass8(x27);
                                    Console.WriteLine($"a) {myTestClass8_27.Task27()}");
                                }
                                break;

                            default:
                                Console.WriteLine("Нет такого задания!");
                                break;
                        }
                    }
                    break;



                case 9:
                    // MyTestClass9
                    {
                        Console.WriteLine("Выберите задачу от 1 до 14: ");
                        int task9 = Convert.ToInt32(Console.ReadLine());

                        switch (task9)
                        {
                            case 1:
                                {
                                    Console.WriteLine("Задача 1");
                                    Console.Write("A: ");
                                    int a1_9 = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("B: ");
                                    int b1_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_1 = new MyTestClass9(a1_9, b1_9);
                                    var result1_9 = myTestClass9_1.Task1();
                                    Console.WriteLine($"Числа: {result1_9.numbers}");
                                    Console.WriteLine($"Количество: {result1_9.count}");
                                }
                                break;

                            case 2:
                                {
                                    Console.WriteLine("Задача 2");
                                    Console.Write("A: ");
                                    int a2_9 = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("B: ");
                                    int b2_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_2 = new MyTestClass9(a2_9, b2_9);
                                    var result2_9 = myTestClass9_2.Task2();
                                    Console.WriteLine($"Числа: {result2_9.numbers}");
                                    Console.WriteLine($"Количество: {result2_9.count}");
                                }
                                break;

                            case 3:
                                {
                                    Console.WriteLine("Задача 3");
                                    Console.Write("A: ");
                                    double a3_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n3_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_3 = new MyTestClass9(a3_9, n3_9);
                                    Console.WriteLine($"A^N = {myTestClass9_3.Task3()}");
                                }
                                break;

                            case 4:
                                {
                                    Console.WriteLine("Задача 4");
                                    Console.Write("A: ");
                                    double a4_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n4_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_4 = new MyTestClass9(a4_9, n4_9);
                                    Console.WriteLine(myTestClass9_4.Task4());
                                }
                                break;

                            case 5:
                                {
                                    Console.WriteLine("Задача 5");
                                    Console.Write("A: ");
                                    double a5_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n5_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_5 = new MyTestClass9(a5_9, n5_9);
                                    var result5_9 = myTestClass9_5.Task5();
                                    Console.WriteLine($"1 + A + A^2 + ... = {result5_9.sum1}");
                                    Console.WriteLine($"1 - A + A^2 - ... = {result5_9.sum2}");
                                }
                                break;

                            case 6:
                                {
                                    Console.WriteLine("Задача 6");
                                    Console.Write("N: ");
                                    int n6_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_6 = new MyTestClass9(n6_9);
                                    var result6_9 = myTestClass9_6.Task6();
                                    Console.WriteLine($"K = {result6_9.k}, 3K = {result6_9.threeK}");
                                }
                                break;

                            case 7:
                                {
                                    Console.WriteLine("Задача 7");
                                    Console.Write("N: ");
                                    int n7_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_7 = new MyTestClass9(n7_9);
                                    var result7_9 = myTestClass9_7.Task7();
                                    Console.WriteLine($"K = {result7_9.k}, 3K = {result7_9.threeK}");
                                }
                                break;

                            case 8:
                                {
                                    Console.WriteLine("Задача 8");
                                    Console.Write("A (>1): ");
                                    double a8_9 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass9 myTestClass9_8 = new MyTestClass9(a8_9);
                                    var result8_9 = myTestClass9_8.Task8();
                                    Console.WriteLine($"N = {result8_9.n}, сумма = {result8_9.sum}");
                                }
                                break;

                            case 9:
                                {
                                    Console.WriteLine("Задача 9");
                                    Console.Write("N: ");
                                    int n9_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_9 = new MyTestClass9(n9_9);
                                    Console.WriteLine($"Факториал = {myTestClass9_9.Task9()}");
                                }
                                break;

                            case 10:
                                {
                                    Console.WriteLine("Задача 10");
                                    Console.Write("N: ");
                                    int n10_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_10 = new MyTestClass9(n10_9);
                                    Console.WriteLine($"Произведение = {myTestClass9_10.Task10()}");
                                }
                                break;

                            case 11:
                                {
                                    Console.WriteLine("Задача 11");
                                    Console.Write("X: ");
                                    double x11_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n11_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_11 = new MyTestClass9(x11_9, n11_9, false);
                                    Console.WriteLine($"Сумма = {myTestClass9_11.Task11()}");
                                }
                                break;

                            case 12:
                                {
                                    Console.WriteLine("Задача 12");
                                    Console.Write("X: ");
                                    double x12_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n12_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_12 = new MyTestClass9(x12_9, n12_9, false);
                                    Console.WriteLine($"Сумма = {myTestClass9_12.Task12()}");
                                }
                                break;

                            case 13:
                                {
                                    Console.WriteLine("Задача 13");
                                    Console.Write("X: ");
                                    double x13_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("N: ");
                                    int n13_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_13 = new MyTestClass9(x13_9, n13_9, false);
                                    Console.WriteLine($"Сумма = {myTestClass9_13.Task13()}");
                                }
                                break;

                            case 14:
                                {
                                    Console.WriteLine("Задача 14");
                                    Console.Write("Введите X (|X| < 1): ");
                                    double x14_9 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите N: ");
                                    int n14_9 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass9 myTestClass9_14 = new MyTestClass9(x14_9, n14_9, false);
                                    var result14_9 = myTestClass9_14.Task14();
                                    Console.WriteLine($"Приближенное ln(1+X): {result14_9.approx}");
                                    Console.WriteLine($"Точное ln(1+X): {result14_9.exact}");
                                }
                                break;

                            default:
                                Console.WriteLine("Нет такого задания!");
                                break;
                        }
                    }
                    break;



                case 10:
                    // MyTestClass10
                    {
                        Console.WriteLine("Выберите задачу от 1 до 20: ");
                        int task10 = Convert.ToInt32(Console.ReadLine());

                        switch (task10)
                        {
                            case 1:
                                {
                                    Console.WriteLine("Задача 1: Сложение");
                                    Console.Write("Введите a: ");
                                    double a1_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b1_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_1 = new MyTestClass10(a1_10, b1_10);
                                    Console.WriteLine($"a + b = {myTestClass10_1.Task1()}");
                                }
                                break;

                            case 2:
                                {
                                    Console.WriteLine("Задача 2: Вычитание");
                                    Console.Write("Введите a: ");
                                    double a2_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b2_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_2 = new MyTestClass10(a2_10, b2_10);
                                    Console.WriteLine($"a - b = {myTestClass10_2.Task2()}");
                                }
                                break;

                            case 3:
                                {
                                    Console.WriteLine("Задача 3: Умножение");
                                    Console.Write("Введите a: ");
                                    double a3_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b3_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_3 = new MyTestClass10(a3_10, b3_10);
                                    Console.WriteLine($"a * b = {myTestClass10_3.Task3()}");
                                }
                                break;

                            case 4:
                                {
                                    Console.WriteLine("Задача 4: Деление");
                                    Console.Write("Введите a: ");
                                    double a4_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b4_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_4 = new MyTestClass10(a4_10, b4_10);
                                    Console.WriteLine($"a / b = {myTestClass10_4.Task4()}");
                                }
                                break;

                            case 5:
                                {
                                    Console.WriteLine("Задача 5: Квадрат числа");
                                    Console.Write("Введите число: ");
                                    double num5_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_5 = new MyTestClass10(num5_10);
                                    Console.WriteLine($"Квадрат = {myTestClass10_5.Task5()}");
                                }
                                break;

                            case 6:
                                {
                                    Console.WriteLine("Задача 6: Куб числа");
                                    Console.Write("Введите число: ");
                                    double num6_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_6 = new MyTestClass10(num6_10);
                                    Console.WriteLine($"Куб = {myTestClass10_6.Task6()}");
                                }
                                break;

                            case 7:
                                {
                                    Console.WriteLine("Задача 7: Проверка на четность");
                                    Console.Write("Введите число: ");
                                    int num7_10 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass10 myTestClass10_7 = new MyTestClass10(num7_10);
                                    Console.WriteLine($"Число четное: {myTestClass10_7.Task7()}");
                                }
                                break;

                            case 8:
                                {
                                    Console.WriteLine("Задача 8: Проверка на нечетность");
                                    Console.Write("Введите число: ");
                                    int num8_10 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass10 myTestClass10_8 = new MyTestClass10(num8_10);
                                    Console.WriteLine($"Число нечетное: {myTestClass10_8.Task8()}");
                                }
                                break;

                            case 9:
                                {
                                    Console.WriteLine("Задача 9: Максимум из двух");
                                    Console.Write("Введите a: ");
                                    double a9_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b9_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_9 = new MyTestClass10(a9_10, b9_10);
                                    Console.WriteLine($"Максимум = {myTestClass10_9.Task9()}");
                                }
                                break;

                            case 10:
                                {
                                    Console.WriteLine("Задача 10: Минимум из двух");
                                    Console.Write("Введите a: ");
                                    double a10_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b10_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_10 = new MyTestClass10(a10_10, b10_10);
                                    Console.WriteLine($"Минимум = {myTestClass10_10.Task10()}");
                                }
                                break;

                            case 11:
                                {
                                    Console.WriteLine("Задача 11: Модуль числа");
                                    Console.Write("Введите число: ");
                                    double num11_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_11 = new MyTestClass10(num11_10);
                                    Console.WriteLine($"Модуль = {myTestClass10_11.Task11()}");
                                }
                                break;

                            case 12:
                                {
                                    Console.WriteLine("Задача 12: Площадь круга");
                                    Console.Write("Введите радиус: ");
                                    double radius12_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_12 = new MyTestClass10(radius12_10, false);
                                    Console.WriteLine($"Площадь круга = {myTestClass10_12.Task12()}");
                                }
                                break;

                            case 13:
                                {
                                    Console.WriteLine("Задача 13: Проверка на простое число");
                                    Console.Write("Введите число: ");
                                    int num13_10 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass10 myTestClass10_13 = new MyTestClass10(num13_10);
                                    Console.WriteLine($"Число простое: {myTestClass10_13.Task13()}");
                                }
                                break;

                            case 14:
                                {
                                    Console.WriteLine("Задача 14: Периметр прямоугольника");
                                    Console.Write("Введите ширину: ");
                                    double width14_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите высоту: ");
                                    double height14_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_14 = new MyTestClass10(width14_10, height14_10, false);
                                    Console.WriteLine($"Периметр = {myTestClass10_14.Task14()}");
                                }
                                break;

                            case 15:
                                {
                                    Console.WriteLine("Задача 15: Цельсий в Фаренгейт");
                                    Console.Write("Введите температуру в °C: ");
                                    double celsius15_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_15 = new MyTestClass10(celsius15_10, false, false);
                                    Console.WriteLine($"°F = {myTestClass10_15.Task15()}");
                                }
                                break;

                            case 16:
                                {
                                    Console.WriteLine("Задача 16: Фаренгейт в Цельсий");
                                    Console.Write("Введите температуру в °F: ");
                                    double fahrenheit16_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_16 = new MyTestClass10(fahrenheit16_10);
                                    Console.WriteLine($"°C = {myTestClass10_16.Task16()}");
                                }
                                break;

                            case 17:
                                {
                                    Console.WriteLine("Задача 17: Среднее арифметическое");
                                    Console.Write("Введите a: ");
                                    double a17_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    double b17_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_17 = new MyTestClass10(a17_10, b17_10);
                                    Console.WriteLine($"Среднее = {myTestClass10_17.Task17()}");
                                }
                                break;

                            case 18:
                                {
                                    Console.WriteLine("Задача 18: НОД (Алгоритм Евклида)");
                                    Console.Write("Введите a: ");
                                    int a18_10 = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    int b18_10 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass10 myTestClass10_18 = new MyTestClass10(a18_10, b18_10, false);
                                    Console.WriteLine($"НОД = {myTestClass10_18.Task18()}");
                                }
                                break;

                            case 19:
                                {
                                    Console.WriteLine("Задача 19: НОК");
                                    Console.Write("Введите a: ");
                                    int a19_10 = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("Введите b: ");
                                    int b19_10 = Convert.ToInt32(Console.ReadLine());
                                    MyTestClass10 myTestClass10_19 = new MyTestClass10(a19_10, b19_10, false);
                                    Console.WriteLine($"НОК = {myTestClass10_19.Task19()}");
                                }
                                break;

                            case 20:
                                {
                                    Console.WriteLine("Задача 20: Проверка принадлежности интервалу");
                                    Console.Write("Введите число: ");
                                    double num20_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите min: ");
                                    double min20_10 = Convert.ToDouble(Console.ReadLine());
                                    Console.Write("Введите max: ");
                                    double max20_10 = Convert.ToDouble(Console.ReadLine());
                                    MyTestClass10 myTestClass10_20 = new MyTestClass10(num20_10, min20_10, max20_10);
                                    Console.WriteLine($"Число в интервале [{min20_10}, {max20_10}]: {myTestClass10_20.Task20()}");
                                }
                                break;

                            default:
                                Console.WriteLine("Нет такого задания!");
                                break;
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}