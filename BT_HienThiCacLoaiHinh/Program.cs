using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace BT_HienThiCacLoaiHinh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1. In hinh chu nhat");
                Console.WriteLine("2. In hinh tam giac vuong can");
                Console.WriteLine("3. In hinh tam giac can");
                Console.WriteLine("0. Thoat");
                bool checkChoice = false;
                while (!checkChoice)
                {
                    Console.Write("Nhap lua chon: ");
                    checkChoice = int.TryParse(Console.ReadLine(), out choice);
                    if ((choice < 0) && (choice > 3)) { checkChoice = false; }
                }       
                switch (choice)
                {
                    //ve hinh chu nhat
                    case 1:
                        {
                            Console.WriteLine("De in hinh chu nhat, vui long nhap");
                            Console.Write("Chieu dai: ");
                            int dai = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Chieu rong: ");
                            int rong = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Hinh chu nhat co chieu dai la {0} chieu rong la {1}", dai, rong);
                            for (int i = 0; i < rong; i++)
                            {
                                for (int j = 0; j < dai; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }
                            break;
                        }

                    //ve tam giac vuong can   
                    case 2:
                        {
                            int choiceTamGiacVuong = -1;
                            Console.WriteLine("De in hinh tam giac vuong, vui long chon:");
                            Console.WriteLine("1. Goc vuong o goc tren - trai");
                            Console.WriteLine("2. Goc vuong o goc tren - phai");
                            Console.WriteLine("3. Goc vuong o goc duoi - trai");
                            Console.WriteLine("4. Goc vuong o goc duoi - phai");
                            bool checkChoiceTamGiacVuong = false;
                            while (checkChoiceTamGiacVuong == false)
                            {
                                Console.Write("Nhap lua chon: ");
                                checkChoiceTamGiacVuong = int.TryParse((Console.ReadLine()), out choiceTamGiacVuong);
                                if ((choiceTamGiacVuong > 4) && (choiceTamGiacVuong < 1)) { checkChoiceTamGiacVuong = false; }
                            }
                            
                            Console.WriteLine("Nhap kich thuoc canh goc vuong cua tam giac: ");
                            int canh = int.Parse(Console.ReadLine());
                            switch (choiceTamGiacVuong)
                            {
                                case 1:
                                    {
                                        for (int i = canh; i > 0; i--)
                                        {
                                            for (int j = 0; j < i; j++)
                                            {
                                                Console.Write("* ");
                                            }
                                            Console.WriteLine();
                                        }
                                        break;
                                    }
                                case 2:
                                    {
                                        for (int i = canh; i > 0; i--)
                                        {
                                            for (int j = 0; j < (canh - i); j++)
                                            {
                                                Console.Write("  ");
                                            }
                                            for (int j = 0; j < i; j++)
                                            {
                                                Console.Write("* ");
                                            }
                                            Console.WriteLine();
                                        }
                                        break;
                                    }
                                case 3:
                                    {
                                        for (int i = 0; i < canh; i++)
                                        {
                                            for (int j = 0; j < (i + 1); j++)
                                            {
                                                Console.Write("* ");
                                            }
                                            Console.WriteLine();
                                        }
                                        break;
                                    }
                                case 4:
                                    {
                                        for (int i = canh; i > 0; i--)
                                        {
                                            for (int j = 0; j < (i - 1); j++)
                                            {
                                                Console.Write("  ");
                                            }
                                            for (int j = 0; j < (canh - i + 1); j++)
                                            {
                                                Console.Write("* ");
                                            }
                                            Console.WriteLine();
                                        }
                                        break;
                                    }
                            }
                            break;
                        }
                    //ve tam giac can
                    case 3:
                        {
                            Console.WriteLine("De ve tam giac can, nhap canh day: ");
                            int day = int.Parse(Console.ReadLine());
                            for (int i = 0;i<day;i++)
                            {
                                for (int j = 0;j < (day - i - 1);j++)
                                {
                                    Console.Write(" ");
                                }
                                for (int j=0;j< i+1; j++)
                                {
                                    Console.Write("* ");
                                }
                                Console.WriteLine();
                            }
                            break;
                        }
                }
            }
        }
    }
}
