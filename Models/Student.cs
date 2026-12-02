namespace Simple_School_Management_System.Models
{
    // Parent / Base Class
    public class Student
    {
        #region -- Properties --
        public int StudentId { get; set; }
        public string FullName { get; set; } = " ";
        public int Age { get; set; }
        #endregion

        #region -- Constructor Parameters

        public Student(int studentid, string fullname, int age)
        {
            StudentId = studentid;
            FullName = fullname;
            Age = age;
        }

        #endregion

    }


}
