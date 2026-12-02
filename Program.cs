using Simple_School_Management_System.Models;

namespace Simple_School_Management_System
{
    public class Program
    {
        static void Main(string[] args)
        {

            #region -- Task 3: Define the Student Class --

            // Cannot Run since we already have constructor implemented in task 4

            // 1. Instantiate Student
            //Student student = new Student
            //{
            //    StudentId = 1001,
            //    FullName = "Juan Dela Cruz",
            //    Age = 16
            //};

            //// 2. Read and display each property
            //Console.WriteLine($"Student ID: {student.StudentId}");
            //Console.WriteLine($"Full Name: {student.FullName}");
            //Console.WriteLine($"Age: {student.Age}");

            #endregion

            #region -- Task 4: Add the Student Constructor -- 

            Student student1 = new Student(1001, "Darryll Pajaganas", 21);
            Student student2 = new Student(1002, "Alex Cruz", 24);

            Console.WriteLine($"Student ID: {student1.StudentId}");
            Console.WriteLine($"Full Name: {student1.FullName}");
            Console.WriteLine($"Age: {student1.Age}");

            Console.WriteLine($"Student ID: {student2.StudentId}");
            Console.WriteLine($"Full Name: {student2.FullName}");
            Console.WriteLine($"Age: {student2.Age}");

            #endregion

            #region -- Task 5: Define Teacher Class --

            Teacher teacher1 = new Teacher(1001, "Maria Santos", "Mathematics");

            #endregion


        }
    }
}
