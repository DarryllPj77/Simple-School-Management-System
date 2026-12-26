



using Simple_School_Management_System.Interfaces;

namespace Simple_School_Management_System.Models
{
    // Represents a student, including academic placement and course enrollment.
    public class Student : Person, IDisplayInfo, IEnrollable
    {
        #region -- Properties --

        public int StudentId { get; }
        public string SchoolYear { get; private set; } = string.Empty;
        public string Section { get; private set; } = string.Empty;

        // Stores unique course IDs for this student's enrollments.
        private readonly HashSet<int> _courseIds = new HashSet<int>();

        #endregion

        #region -- Constructor Parameters --

        public Student(int studentId, string fullName, int age, string schoolYear, string section)
            : base(fullName, age)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(studentId);
            StudentId = studentId;

            UpdateSchoolYear(schoolYear);
            UpdateSection(section);
        }

        #endregion

        #region -- Add the 2-Argument Constructor --
        public Student(int studentId, string fullName)
            : this(studentId, fullName, 16, "Grade 10", "Unassigned")
        {
        }

        #endregion

        #region -- Methods --

        public void UpdateSchoolYear(string newSchoolYear)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newSchoolYear);
            SchoolYear = newSchoolYear.Trim();
        }

        public void UpdateSection(string newSection)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newSection);
            Section = newSection.Trim();
        }

        #endregion

        #region -- Override Student Details --

        public override string GetDetails()
        {
            return $"Student: {StudentId} | {FullName} | Age: {Age} | {SchoolYear} - {Section}";
        }

        #endregion

        #region -- Implement Role Overrides --

        public override string GetRole()
        {
            return "Student";
        }

        #endregion

        #region -- Implement IDisplayInfo --

        // Provides the student's formatted details through the display contract.
        public string GetDisplayInfo()
        {
            return GetDetails();
        }

        #endregion

        #region -- Implement Student Enrollment --

        // Adds a course once and reports whether the enrollment was new.
        public bool EnrollInCourse(int courseId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(courseId);
            return _courseIds.Add(courseId);
        }

        // Returns a snapshot so callers cannot change the internal enrollment set.
        public IReadOnlyCollection<int> GetEnrolledCourseIds()
        {
            return _courseIds.ToArray();
        }

        #endregion
    }
}