namespace Simple_School_Management_System.Models
{
    public class Enrollment
    {
        #region -- Properties --

        public Student Student { get; }
        public Course Course { get; }
        public DateTime EnrolledOn { get; }

        #endregion

        #region -- Constructor --

        public Enrollment(Student student, Course course, DateTime enrolledOn)
        {
            ArgumentNullException.ThrowIfNull(student);
            ArgumentNullException.ThrowIfNull(course);

            Student = student;
            Course = course;
            EnrolledOn = enrolledOn;
        }

        #endregion
    }
}
