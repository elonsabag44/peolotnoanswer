using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace peolotnoanswer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            targil7();
        }
        static void targil1()
        {
            Console.WriteLine("insert two digit number");
            int n = int.Parse(Console.ReadLine());
            reversnumber(n);
            reversnumber(n - 1);
            reversnumber(n + 1);

        }
        static void reversnumber(int n)
        {
            int asarot = n / 10;
            int ahadot = n % 10;
            int revers = ahadot * 10 + asarot;
            Console.WriteLine("Reversed number: " + revers);

        }
        static void targil2()
        {
            Console.WriteLine("insert the size of the floor in cm");
            double sizefloor = double.Parse(Console.ReadLine());
            Console.WriteLine("how many rooms are there?");
            int numofRooms = int.Parse(Console.ReadLine());

            double sizeroomwidth = 0;
            double sizeroomlength = 0;
            for (int i = 1; i <= numofRooms; i++)
            {
                Console.WriteLine("insert the width and length of room " + i + " in m");
                sizeroomwidth = double.Parse(Console.ReadLine());
                sizeroomlength = double.Parse(Console.ReadLine());
                Numfloors(sizefloor, sizeroomwidth, sizeroomlength);
            }


        }
        static void Numfloors(double sizefloor, double sizeroomwidth, double sizeroomlength)
        {


            double widthInCm = sizeroomwidth * 100;
            double lengthInCm = sizeroomlength * 100;


            int tilesWidth = (int)(widthInCm / sizefloor);


            if (widthInCm % sizefloor > 0)
            {
                tilesWidth++;
            }


            int tilesLength = (int)(lengthInCm / sizefloor);

            if (lengthInCm % sizefloor > 0)
            {
                tilesLength++;
            }


            int totalTiles = tilesWidth * tilesLength;

            Console.WriteLine("Number of floors (tiles) needed: " + totalTiles);

        }
        static void targil3()
        {
            Console.WriteLine("insert grade or you can just prees 999 and it will stop");
            int grade = int.Parse(Console.ReadLine());

            Grades(grade);


        }
        static void Grades(int grade)
        {

            int sum = 0;
            int countLegal = 0;
            int countIllegal = 0;
            while (grade != 999)
            {
                if (grade >= 0 && grade <= 100)
                {
                    countLegal++;
                    Console.WriteLine("legal grade" + countLegal);
                    sum += (sum + grade) / countLegal;
                    Console.WriteLine("the average is" + sum);

                }
                else
                {
                    countIllegal++;
                    Console.WriteLine("illegal grade" + countIllegal);

                }
                Console.WriteLine("Insert next grade (999 to stop):");
                grade = int.Parse(Console.ReadLine());

            }
        }
        static void targil4()
        {
            Console.WriteLine("insert width and length");
            double width = double.Parse(Console.ReadLine());
            double length = double.Parse(Console.ReadLine());
            area(width, length);
            perimeter(width, length);
            yeter(width, length);
            Console.WriteLine("the space of the second malben is ");
            area(width, length * 2);
            Console.WriteLine("the perimeter of the second malben is ");
            perimeter(width, length * 2);
            Console.WriteLine("the yeter of the 2 malben is");
            yeter(width, length * 2);
            Console.WriteLine("the space of the 3 malben is ");
            area(width * 3, length);
            Console.WriteLine("the perimeter of the 3 malben is ");
            perimeter(width * 3, length);
            Console.WriteLine("the yeter of the 3 malben is");
            yeter(width * 3, length);


        }
        static void area(double width, double length)
        {
            double area = width * length;
            Console.WriteLine("the area is " + area);
        }
        static void perimeter(double width, double length)
        {
            double perimeter = 2 * (width + length);
            Console.WriteLine("the perimeter is " + perimeter);
        }
        static void yeter(double width, double length)
        {
            double pow = Math.Pow(width, 2) + Math.Pow(length, 2);
            double yeter = Math.Sqrt(pow);
            Console.WriteLine("the yeter is " + yeter);
        }
        static void targil5()
        {
            Console.WriteLine("inset number");
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("which digit:");
            int digit = int.Parse(Console.ReadLine());
            indexofnum(num, digit);
        }
        static void indexofnum(int num, int digit)
        {
            int index = 0;
            while (num > 0)
            {
                int currentDigit = num % 10;
                if (currentDigit == digit)
                {
                    Console.WriteLine("Digit " + digit + " found at index: " + index);
                }
                num /= 10;
                index++;
            }
        }
        static void targil6()
        {


        }
        static void targil7()
        {
            for (int i = 1; i <= 100; i++)
            {
                Console.WriteLine(i + "insert num");
                int num = int.Parse(Console.ReadLine());
                permission(num);

            }
        }
        static void permission(int num)
        {
           
            int lastDigit = num % 10;

            
            int firstDigit = num;
            while (firstDigit >= 10)
            {
                firstDigit = firstDigit / 10; 
            }
            

            
            int check1 = (firstDigit + lastDigit) % 10;
            int newnum = (num * 10) + check1; // הוספת הספרה מימין
            Console.WriteLine("After first check digit: " + newnum);

            
            
            int check2 = (firstDigit + check1) % 10;
            int finalNum = (newnum * 10) + check2;

            Console.WriteLine("The final permission is: " + finalNum);
        }
    }
}






           

        
    
