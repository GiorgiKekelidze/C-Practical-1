using System;
class Program
{
    static void Main()
    {
        int a, b, c;
        a = 10;
        b = 20;
        c = 30;
        Console.WriteLine(a * b * c);
        string name = "Giorgi";
        Console.WriteLine("Hello " + name);
        string firstName;
        string lastName;
        Console.WriteLine("Enter first name:");
        firstName = Console.ReadLine();
        Console.WriteLine("Enter last name:");
        lastName = Console.ReadLine();
        Console.WriteLine("Hello " + firstName + " " + lastName);
        a = 35;
        b = 73;
        Console.WriteLine("\n" + (a + b) + "\n" + (a * b) + "\n" + (a - b) + "\n" + (b / a) + "\n" + (b % a));
        int num1 = 200;
        num1 += 50;
        Console.WriteLine(num1); // 250
        num1 -= 100;
        Console.WriteLine(num1); // 150
        num1 *= 2;
        Console.WriteLine(num1); // 300
        num1 /= 3;
        Console.WriteLine(num1); // 100
        num1 %= 30;
        Console.WriteLine(num1); // 10
        Console.WriteLine("Enter first number");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number");
        int num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(num1 >= num2);
        Console.WriteLine(RectangleArea(5, 4));
        Console.WriteLine(PositiveOrNot());
        int RectangleArea(int length, int width)
        {
            return length * width;
        }
        double TrianblePerimeter()
        {
            Console.WriteLine("Enter first number:");
            double side1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            double side2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter third number:");
            double side3 = Convert.ToDouble(Console.ReadLine());
            return side1 + side2 + side3;
        }
        double RectangleAreaWithConsoleInput()
        {
            Console.WriteLine("Enter length:");
            double length = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter width:");
            double width = Convert.ToDouble(Console.ReadLine());
            return length * width;
        }
        double ThreeNumberMultiplication()
        {
            Console.WriteLine("Enter first number:");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter third number:");
            double num3 = Convert.ToDouble(Console.ReadLine());
            return num1 * num2 * num3;
        }
        bool PositiveOrNot()
        {
            Console.WriteLine("Enter a number:");
            double num = Convert.ToDouble(Console.ReadLine());
            return num > 0;
        }
        bool DivisibleByThree()
        {
            Console.WriteLine("Enter a number:");
            double num = Convert.ToDouble(Console.ReadLine());
            return num % 3 == 0;
        }
        bool DivisibleByThreeOrSeven()
        {
            Console.WriteLine("Enter a number:");
            double num = Convert.ToDouble(Console.ReadLine());
            return (num % 3 == 0) || (num % 7 == 0); 
        }
        bool DivisibleOrNot()
        {
            Console.WriteLine("Enter number to divide");
            double first = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter number to divide by:");
            double second = Convert.ToDouble(Console.ReadLine());
            return first % second == 0;
        }
        double CalculateAverage()
        {
            Console.WriteLine("Enter your name");
            string name = Console.ReadLine();
            Console.WriteLine("How many subjects are you studying?");
            int subjects = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[subjects];
            for (int i = 0; i < subjects; i++)
            {
                Console.WriteLine("Enter your grades");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            double sum = 0;
            for (int i = 0; i < subjects; i++)
            {
                sum += arr[i];
            }
            return sum / subjects;
        }
        void SubjectsWithThreshold()
        {
            const int subjectCount = 3;
            const double minimalAcceptanceCriteria = 51;

            string[] subjects = new string[subjectCount];
            double[] scores = new double[subjectCount];
            double sum = 0;

            Console.WriteLine("Enter your name:");
            string studentName = Console.ReadLine();

            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"Enter name of subject {i + 1}:");
                subjects[i] = Console.ReadLine();
                Console.WriteLine($"Enter your score in {subjects[i]}:");
                scores[i] = Convert.ToDouble(Console.ReadLine());
                sum += scores[i];
            }

            Console.WriteLine($"{studentName}, your average is {sum / subjectCount:F2}");

            for (int i = 0; i < subjectCount; i++)
            {
                bool isPassed = scores[i] >= minimalAcceptanceCriteria;
                Console.WriteLine($"{subjects[i]}: {scores[i]} - {(isPassed ? "Passed" : "Failed")}");
            }
        }
        void PersonalPage()
        {
            const int subjectCount = 3;
            const double minimalAcceptancePercent = 51;

            string[] subjects = new string[subjectCount];
            double[] maxScores = new double[subjectCount];
            double[] scores = new double[subjectCount];

            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"Enter name of subject {i + 1}:");
                subjects[i] = Console.ReadLine();
            }

            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"Enter maximum score for {subjects[i]}:");
                maxScores[i] = Convert.ToDouble(Console.ReadLine());
            }

            Console.WriteLine("Enter your name:");
            string studentName = Console.ReadLine();
            for (int i = 0; i < subjectCount; i++)
            {
                Console.WriteLine($"Enter your score in {subjects[i]}:");
                scores[i] = Convert.ToDouble(Console.ReadLine());
            }

            // d. personal page
            double percentSum = 0;
            Console.WriteLine("\n--- Personal page ---");
            Console.WriteLine($"Name: {studentName}");
            Console.WriteLine("Your grades:");
            for (int i = 0; i < subjectCount; i++)
            {
                double percent = scores[i] * 100 / maxScores[i];
                percentSum += percent;
                string result = percent >= minimalAcceptancePercent ? "Passed" : "Failed";
                Console.WriteLine($"{i + 1}. {subjects[i]} - maximum score {maxScores[i]} - you got {percent:F1}%, {scores[i]}/{maxScores[i]} - {result}");
            }
            Console.WriteLine($"Average: {percentSum / subjectCount:F1}%");
        }
    }
}