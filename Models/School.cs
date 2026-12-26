namespace Simple_School_Management_System.Models
{
    public class School
    {
        #region -- Fields --

        private readonly List<Student> _students = new List<Student>();
        private readonly List<Teacher> _teachers = new List<Teacher>();
        private readonly List<Course> _courses = new List<Course>();
        private readonly List<Enrollment> _enrollments = new List<Enrollment>();

        #endregion

        #region -- Properties --

        public string Name { get; } = string.Empty;
        public IReadOnlyList<Student> Students => _students.ToArray();
        public IReadOnlyList<Teacher> Teachers => _teachers.ToArray();
        public IReadOnlyList<Course> Courses => _courses.ToArray();
        public IReadOnlyList<Enrollment> Enrollments => _enrollments.ToArray();

        #endregion

        #region -- Constructor --

        public School(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name.Trim();
        }

        #endregion

        #region -- Methods --

        public string GetSummary()
        {
            return $"School: {Name} | Students: {_students.Count} | Teachers: {_teachers.Count} | Courses: {_courses.Count} | Enrollments: {_enrollments.Count}";
        }

        public bool AddStudent(Student student)
        {
            ArgumentNullException.ThrowIfNull(student);

            foreach (Student existingStudent in _students)
            {
                if (existingStudent.StudentId == student.StudentId)
                {
                    return false;
                }
            }

            _students.Add(student);
            return true;
        }

        public bool AddTeacher(Teacher teacher)
        {
            ArgumentNullException.ThrowIfNull(teacher);

            foreach (Teacher existingTeacher in _teachers)
            {
                if (existingTeacher.TeacherId == teacher.TeacherId)
                {
                    return false;
                }
            }

            _teachers.Add(teacher);
            return true;
        }

        public bool AddCourse(Course course)
        {
            ArgumentNullException.ThrowIfNull(course);

            foreach (Course existingCourse in _courses)
            {
                if (existingCourse.CourseId == course.CourseId)
                {
                    return false;
                }
            }

            _courses.Add(course);
            return true;
        }

        public bool AddEnrollment(Enrollment enrollment)
        {
            ArgumentNullException.ThrowIfNull(enrollment);

            foreach (Enrollment existingEnrollment in _enrollments)
            {
                if (existingEnrollment.Student.StudentId == enrollment.Student.StudentId &&
                    existingEnrollment.Course.CourseId == enrollment.Course.CourseId)
                {
                    return false;
                }
            }

            _enrollments.Add(enrollment);
            return true;
        }

        #endregion
    }
}
