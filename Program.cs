using SMS.Entity;

namespace SMS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.StudentId = 101;
            s1.StudentName = "Arun";
            s1.Age = 20;
            s1.Course = "CSE";

            Student s2 = new Student();
            s2.StudentId = 102;
            s2.StudentName = "Priya";
            s2.Age = 21;
            s2.Course = "ECE";

            Console.WriteLine("Student 1");
            Console.WriteLine($"ID: {s1.StudentId}");
            Console.WriteLine($"Name: {s1.StudentName}");
            Console.WriteLine($"Age: {s1.Age}");
            Console.WriteLine($"Course: {s1.Course}");
            Console.WriteLine();
            Console.WriteLine("Student 2");
            Console.WriteLine($"ID: {s2.StudentId}");
            Console.WriteLine($"Name: {s2.StudentName}");
            Console.WriteLine($"Age: {s2.Age}");
            Console.WriteLine($"Course: {s2.Course}");

        }
    }
}
