namespace Simple_School_Management_System.Models
{
    public class Course
    {
        #region -- Properties --

        public int CourseId { get; }
        public string CourseName { get; private set; } = string.Empty;

        public Teacher? AssignedTeacher { get; private set; }

        #endregion

        #region -- Constructor --

        public Course(int courseId, string courseName)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(courseId);
            CourseId = courseId;
            Rename(courseName);
        }

        #endregion

        #region -- Methods --

        public void Rename(string newName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newName);
            CourseName = newName.Trim();
        }

        public void AssignTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);
            AssignedTeacher = teacher;
        }
        #endregion
    }
}
