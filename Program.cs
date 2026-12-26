using Simple_School_Management_System.Interfaces;
using Simple_School_Management_System.Models;

namespace Simple_School_Management_System
{
    // Runs the console demonstrations for the OOP workshop tasks.
    public class Program
    {
        public static void Main(string[] args)
        {
            #region -- Task 1: Create the Console Project --

            // Project created as a .NET console application targeting .NET 10.
            // The generated Program.cs remains the application entry point.

            #endregion

            #region -- Task 2: Create the Folder Structure --

            // Project folders: Models, Services, Interfaces, and Menus.
            // Program.cs remains at the project root.

            #endregion
            #region -- Task 3: Define the Student Class --

            // Student now inherits FullName and Age from Person.
            // The old object initializer is retained as a note because StudentId,
            // FullName, and Age are now protected by encapsulation.

            // Student student = new Student
            // {
            //     StudentId = 1001,
            //     FullName = "Juan Dela Cruz",
            //     Age = 16
            // };

            #endregion
            #region -- Task 4: Add the Student Constructor --

            Student student1 = new Student(1001, "Darryll Pajaganas", 21, "Grade 11", "Rizal");
            Student student2 = new Student(1002, "Alex Cruz", 24, "Grade 12", "Bonifacio");

            Console.WriteLine($"Student ID: {student1.StudentId}");
            Console.WriteLine($"Full Name: {student1.FullName}");
            Console.WriteLine($"Age: {student1.Age}");

            Console.WriteLine($"Student ID: {student2.StudentId}");
            Console.WriteLine($"Full Name: {student2.FullName}");
            Console.WriteLine($"Age: {student2.Age}");

            #endregion
            #region -- Task 5: Define Teacher Class --

            Teacher teacher1 = new Teacher(1001, "Maria Santos", 35, "Mathematics", "Grade 10");

            #endregion
            #region -- Task 6: Protect Student Identity --

            // StudentId is get-only and validated by the constructor.
            // Student invalidStudent = new Student(-1, "Alex Cruz", 16, "Grade 10", "Rizal");

            #endregion
            #region -- Task 7: Validate Student Name --

            Console.WriteLine("\nTask 7: Validate Student Name");
            student1.Rename("Alex Cruz");
            // student1.Rename(" ");
            Console.WriteLine($"Full Name: {student1.FullName}");

            #endregion
            #region -- Task 8: Validate Student Age --

            Console.WriteLine("\nTask 8: Validate Student Age");
            // student1.UpdateAge(4);
            student1.UpdateAge(25);
            Console.WriteLine($"Age: {student1.Age}");

            #endregion
            #region -- Task 9: Encapsulate Teacher Details --

            Console.WriteLine("\n-- Task 9: Encapsulate Teacher Details --");
            Teacher task9Teacher = new Teacher(1, "Jose Mari Chan", 40, "OOP", "Grade 10");
            Console.WriteLine($"Full Name: {task9Teacher.FullName}");
            Console.WriteLine($"Specialty Subject: {task9Teacher.SubjectSpecialty}");
            task9Teacher.ChangeSpecialty("Science");
            // task9Teacher.ChangeSpecialty(" ");
            Console.WriteLine($"Update Specialty Subject: {task9Teacher.SubjectSpecialty}\n");

            #endregion
            #region -- Task 10: Verify Encapsulation Boundaries --

            Student student3 = new Student(1003, "Jamie Lee", 18, "Grade 11", "Mabini");
            Teacher teacher2 = new Teacher(1002, "Carlos Reyes", 40, "History", "Grade 8");

            student3.Rename("Jamie Tan");
            student3.UpdateAge(19);
            teacher2.Rename("Carlos M. Reyes");
            teacher2.ChangeSpecialty("Physics");

            Console.WriteLine("Operation Checker");
            Console.WriteLine($"{student3.FullName} age is: {student3.Age}");

            string studentNameBeforeInvalidUpdate = student3.FullName;
            int studentAgeBeforeInvalidUpdate = student3.Age;

            try
            {
                student3.Rename(" ");
            }
            catch (ArgumentException)
            {
                bool nameUnchanged = student3.FullName == studentNameBeforeInvalidUpdate;
                Console.WriteLine($"Invalid student name rejected; value unchanged: {nameUnchanged}");
            }

            try
            {
                student3.UpdateAge(-4);
            }
            catch (ArgumentOutOfRangeException)
            {
                bool ageUnchanged = student3.Age == studentAgeBeforeInvalidUpdate;
                Console.WriteLine($"Invalid student age rejected; value unchanged: {ageUnchanged}");
            }

            string teacherNameBeforeInvalidUpdate = teacher2.FullName;
            string teacherSpecialtyBeforeInvalidUpdate = teacher2.SubjectSpecialty;

            try
            {
                teacher2.Rename(" ");
            }
            catch (ArgumentException)
            {
                bool nameUnchanged = teacher2.FullName == teacherNameBeforeInvalidUpdate;
                Console.WriteLine($"Invalid teacher name rejected; value unchanged: {nameUnchanged}");
            }

            try
            {
                teacher2.ChangeSpecialty(" ");
            }
            catch (ArgumentException)
            {
                bool specialtyUnchanged = teacher2.SubjectSpecialty == teacherSpecialtyBeforeInvalidUpdate;
                Console.WriteLine($"Invalid teacher specialty rejected; value unchanged: {specialtyUnchanged}");
            }

            #endregion
            #region -- Task 11: Create the Person Base Class --

            //Console.WriteLine("\nTask 11: Create the Person Base Class");
            //Person task11Person = new Person("Alex Cruz", 16);
            //Console.WriteLine($"{task11Person.FullName} | {task11Person.Age}");

            //string personNameBeforeInvalidUpdate = task11Person.FullName;
            //int personAgeBeforeInvalidUpdate = task11Person.Age;

            //try
            //{
            //    task11Person.Rename(" ");
            //}
            //catch (ArgumentException)
            //{
            //    bool nameUnchanged = task11Person.FullName == personNameBeforeInvalidUpdate;
            //    Console.WriteLine($"Invalid person name rejected; value unchanged: {nameUnchanged}");
            //}

            //try
            //{
            //    task11Person.UpdateAge(-4);
            //}
            //catch (ArgumentOutOfRangeException)
            //{
            //    bool ageUnchanged = task11Person.Age == personAgeBeforeInvalidUpdate;
            //    Console.WriteLine($"Invalid person age rejected; value unchanged: {ageUnchanged}");
            //}

            //Console.WriteLine($"{task11Person.FullName} | {task11Person.Age}");

            #endregion

            #region -- Task 12: Student Inheritance --
            Console.WriteLine("\nTask 12: Student Inheritance");
            Student student = new Student(1001, " Alex Cruz ", 16, " Grade 10 ", " Rizal ");
            student.Rename(" Alex Cruz ");
            student.UpdateAge(16);
            student.UpdateSchoolYear(" Grade 10 ");
            student.UpdateSection(" Rizal ");

            Console.WriteLine($"Student: {student.StudentId} | {student.FullName} | Age: {student.Age} | {student.SchoolYear} - {student.Section}");

            try
            {
                student.UpdateSchoolYear(" ");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Blank school year rejected.");
            }

            try
            {
                student.UpdateSection(" ");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Blank section rejected.");
            }

            #endregion

            #region -- Task 13: Teacher Inheritance --
            Console.WriteLine("\nTask 13 : Teacher Inheritance");

            Teacher teacher = new Teacher(501, " Maria Santos ", 35, " Mathematics ", " Grade 10 ");
            teacher.Rename(" Maria Santos ");
            teacher.UpdateAge(35);
            teacher.ChangeSpecialty(" Mathematics ");
            teacher.UpdateYearHandling(" Grade 10 ");

            Console.WriteLine($"Teacher: {teacher.TeacherId} | {teacher.FullName} | Age: {teacher.Age} | {teacher.SubjectSpecialty} (Handling: {teacher.YearHandling})");

            try
            {
                teacher.ChangeSpecialty(" ");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Blank specialty rejected.");
            }

            try
            {
                teacher.UpdateYearHandling(" ");
            }
            catch (ArgumentException)
            {
                Console.WriteLine("Blank year handling rejected.");
            }

            #endregion

            #region -- Task 14: Use Base-Class References --
            Console.WriteLine("\n-- Task 14: Use Base-Class References --");
            Person personReference = new Student(1, "Alex Cruz", 16, "Grade 10", "Rizal");
            Console.WriteLine($"Person reference: {personReference.FullName}");
            Console.WriteLine($"Person age: {personReference.Age}");

            personReference = new Teacher(1, "Maria Santos", 35, "Mathematics", "Grade 10");
            Console.WriteLine($"Person reference: {personReference.FullName}");
            Console.WriteLine($"Person age: {personReference.Age}");

            // personReference.StudentId; // CS1061: derived-only members require a type check.

            #endregion

            #region -- Task 15: Practice Safe Type Checks --
            Console.WriteLine("\n-- Task 15: Practice Safe Type Checks --");

            List<Person> people = new List<Person>
            {
                new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal"),
                new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10")
            };

            foreach (Person person in people)
            {
                if (person is Student s)
                {
                    Console.WriteLine($"Student ID: {s.StudentId} | {s.SchoolYear} - {s.Section}");
                }
                else if (person is Teacher t)
                {
                    Console.WriteLine($"Teacher ID: {t.TeacherId} | Handling: {t.YearHandling}");
                }
            }

            #endregion

            #region -- Task 16: Introduce a Virtual Description --
            Console.WriteLine("\n--Task 16: Introduce a Virtual Description--");
            Person task16_Person = new Teacher(1, "Alex Cruz", 21, "Sex Education", "Grade 12");

            Console.WriteLine(task16_Person.GetDetails());
            #endregion

            #region -- Task 17: Override Student Details -- 
            Console.WriteLine("\n-- Task 17: Override Student Details --");
            Student task17_person1 = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");
            Person task17_person2 = new Student(1002, "Dolfo Batumbakal", 16, "Grade 10", "Rizal");

            Console.WriteLine(task17_person1.GetDetails());
            Console.WriteLine(task17_person2.GetDetails());

            #endregion

            #region -- Task 18: Override Teacher Details --
            Console.WriteLine("\n--Task 18: Override Teacher Details--");
            Teacher task18_person1 = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");
            Person task18_person2 = new Teacher(503, "Maria Isabel", 45, "Science", "Grade 10");

            Console.WriteLine(task18_person1.GetDetails());
            Console.WriteLine(task18_person2.GetDetails());

            #endregion

            #region -- Task 19: Overload Student Constructors --
            Console.WriteLine("\n--Task 19: Overload Student Constructors--");
            Student task_19_student1 = new Student(1002, "Jamie Lee"); // will produce default age, school year, and section 
            Student task_19_student2 = new Student(1002, "Jamie Lee", 24, "Grade 12", "Kamote");

            Console.WriteLine(task_19_student1.GetDetails());
            Console.WriteLine(task_19_student2.GetDetails());

            #endregion

            #region -- Task 20: Run Polymorphism Demonstration

            Console.WriteLine("\n--Task 20: Run Polymorphism Demonstration--\"");
            List<Person> people_task20 = new List<Person>
            {
                new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal"),
                new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10")
            };

            foreach (Person person in people_task20)
            {
                Console.WriteLine(person.GetDetails());
            }

            #endregion

            #region -- Task 23: Implement Role Overrides --
            Console.WriteLine("\n-- Task 23: Implement Role Overrides --");

            Person task_23_Student = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");
            Person task_23_Teacher = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");

            // Call GetRole() through Student and Teacher references (task23Student.GetRole()).
            // Person task23PersonStudent = task_23_Student;
            // Person task23PersonTeacher = task_23_Teacher;

            Console.WriteLine(task_23_Student.GetRole());
            Console.WriteLine(task_23_Teacher.GetRole());

            Console.WriteLine("Role    | Details");
            Console.WriteLine($"{task_23_Student.GetRole()} | {task_23_Student.GetDetails()}");
            Console.WriteLine($"{task_23_Teacher.GetRole()} | {task_23_Teacher.GetDetails()}");

            #endregion

            #region -- Task 24: Test Abstract Polymorphism --
            Console.WriteLine("\n--Task 24: Test Abstract Polymorphism--");
            List<Person> people_task24 = new List<Person>()
            {
                new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal"),
                new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10")
            };

            foreach (Person person in people_task24)
            {
                Console.WriteLine($"{person.GetRole()} | {person.GetDetails()}");
            }

            #endregion

            #region -- Task 26: Implement IDisplayInfo --
            // Demonstrates display behavior through interface references.
            Console.WriteLine("\n-- Task 26: Implement IDisplayInfo --");

            IDisplayInfo task26_Student = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");
            IDisplayInfo task26_Teacher = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");

            Console.WriteLine(task26_Student.GetDisplayInfo());
            Console.WriteLine(task26_Teacher.GetDisplayInfo());

            #endregion

            #region -- Task 28: Implement Student Enrollment --
            // Demonstrates successful, duplicate, and invalid enrollment behavior.
            Console.WriteLine("\n-- Task 28: Implement Student Enrollment --");

            Student task28Student = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");

            Console.WriteLine($"First enrollment: {task28Student.EnrollInCourse(101)}");
            Console.WriteLine($"Duplicate enrollment: {task28Student.EnrollInCourse(101)}");

            // Verify invalid courseId throws ArgumentOutOfRangeException
            try
            {
                task28Student.EnrollInCourse(0);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Rejected invalid course ID: {ex.ParamName}");
            }

            // Verify snapshot cannot mutate internal student state
            IReadOnlyCollection<int> snapshot = task28Student.GetEnrolledCourseIds();
            if (snapshot is int[] arraySnapshot)
            {
                arraySnapshot[0] = 999;
            }
            Console.WriteLine($"Internal state still contains 101: {task28Student.GetEnrolledCourseIds().Contains(101)}");
            #endregion

            #region -- Task 30: Implement Multiple Interface References --

            Console.WriteLine("\n-- Task 30: Implement Multiple Interface References --");
            Teacher task30_Teacher = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");

            IDisplayInfo displayRef1 = task30_Teacher;
            IDisplayInfo displayRef2 = task30_Teacher;
            ITeachCourse teachRef1 = task30_Teacher;
            ITeachCourse teachRef2 = task30_Teacher;

            Console.WriteLine(displayRef1.GetDisplayInfo());
            Console.WriteLine($"Assignment successful: {teachRef1.AssignCourse(501)}");
            Console.WriteLine($"Duplicate assignment: {teachRef2.AssignCourse(501)}");
            Console.WriteLine(displayRef2.GetDisplayInfo());

            #endregion


            #region -- Task 31: Create the Course Entity --

            Console.WriteLine("\n-- Task 31: Create the Course Entity --");
            Course task31_Course = new Course(201, "Mathematics");

            Console.WriteLine($"Course: {task31_Course.CourseId} | {task31_Course.CourseName}");

            task31_Course.Rename("  Advanced Mathematics  ");
            Console.WriteLine($"Course: {task31_Course.CourseId} | {task31_Course.CourseName}");

            try
            {
                _ = new Course(0, "Physics");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Rejected invalid ID: {ex.ParamName}");
            }

            try
            {
                task31_Course.Rename("   ");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Rejected blank name: {ex.ParamName}");
            }

            #endregion

            #region -- Task 32: Link a Teacher to a Course --
            Console.WriteLine("\n-- Task 32: Link a Teacher to a Course --");

            Course task32_Course = new Course(201, "Mathematics");
            Teacher task32_Teacher1 = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");
            Teacher task32_Teacher2 = new Teacher(502, "Jose Reyes", 40, "Applied Math", "Grade 10");

            // Assign first teacher
            task32_Course.AssignTeacher(task32_Teacher1);
            Console.WriteLine($"{task32_Course.CourseName} teacher: {task32_Course.AssignedTeacher?.FullName}");

            // Replace with second teacher
            task32_Course.AssignTeacher(task32_Teacher2);
            Console.WriteLine($"{task32_Course.CourseName} teacher: {task32_Course.AssignedTeacher?.FullName}");

            // Reject null teacher
            try
            {
                task32_Course.AssignTeacher(null!);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Rejected null teacher: {ex.ParamName}");
            }
            #endregion

            #region -- Task 33: Create Enrollment Entity --
            Console.WriteLine("\n-- Task 33: Create Enrollment Entity --");

            Student task33_Student = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");
            Course task33_Course = new Course(201, "Mathematics");
            DateTime task33_EnrolledDate = new DateTime(2026, 12, 26);

            Enrollment task33_Enrollment = new Enrollment(task33_Student, task33_Course, task33_EnrolledDate);

            Console.WriteLine($"Enrollment: {task33_Enrollment.Student.FullName} -> {task33_Enrollment.Course.CourseName}");
            Console.WriteLine($"Same Student reference: {ReferenceEquals(task33_Student, task33_Enrollment.Student)}");
            Console.WriteLine($"Same Course reference: {ReferenceEquals(task33_Course, task33_Enrollment.Course)}");
            Console.WriteLine($"Enrolled On: {task33_Enrollment.EnrolledOn:yyyy-MM-dd}");

            // Verify null student throws ArgumentNullException
            try
            {
                _ = new Enrollment(null!, task33_Course, task33_EnrolledDate);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Rejected null student: {ex.ParamName}");
            }

            // Verify null course throws ArgumentNullException
            try
            {
                _ = new Enrollment(task33_Student, null!, task33_EnrolledDate);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Rejected null course: {ex.ParamName}");
            }
            #endregion

            #region -- Task 34: Create the School Aggregate --
            Console.WriteLine("\n-- Task 34: Create the School Aggregate --");

            School task34_School = new School("  Central High  ");
            Console.WriteLine(task34_School.GetSummary());

            // Verify blank school name throws ArgumentException
            try
            {
                _ = new School("   ");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Rejected blank school name: {ex.ParamName}");
            }

            // Verify external callers cannot cast snapshot to List<Student> to mutate state
            IReadOnlyList<Student> task34_StudentsSnapshot = task34_School.Students;
            Console.WriteLine($"Snapshot is mutable List<Student>: {task34_StudentsSnapshot is List<Student>}");
            Console.WriteLine($"Students count remains: {task34_School.Students.Count}");
            #endregion

            #region -- Task 35: Integrate School Aggregate Workflow --
            Console.WriteLine("\n-- Task 35: Integrate School Aggregate Workflow --");

            School task35_School = new School("Central High");

            Student task35_Student1 = new Student(1001, "Alex Cruz", 16, "Grade 10", "Rizal");
            Teacher task35_Teacher1 = new Teacher(501, "Maria Santos", 35, "Mathematics", "Grade 10");
            Course task35_Course1 = new Course(201, "Mathematics");

            // Link teacher to course
            task35_Course1.AssignTeacher(task35_Teacher1);

            // Add entities to school
            Console.WriteLine($"Added student: {task35_School.AddStudent(task35_Student1)}");
            Console.WriteLine($"Duplicate student: {task35_School.AddStudent(task35_Student1)}");

            Console.WriteLine($"Added teacher: {task35_School.AddTeacher(task35_Teacher1)}");
            Console.WriteLine($"Added course: {task35_School.AddCourse(task35_Course1)}");

            // Create and add enrollment
            Enrollment task35_Enrollment1 = new Enrollment(task35_Student1, task35_Course1, new DateTime(2026, 12, 26));
            Console.WriteLine($"Added enrollment: {task35_School.AddEnrollment(task35_Enrollment1)}");
            Console.WriteLine($"Duplicate enrollment: {task35_School.AddEnrollment(task35_Enrollment1)}");

            // Print summary
            Console.WriteLine(task35_School.GetSummary());
            Console.WriteLine($"Course: {task35_Course1.CourseName} | Teacher: {task35_Course1.AssignedTeacher?.FullName}");
            #endregion
        }
    }
}