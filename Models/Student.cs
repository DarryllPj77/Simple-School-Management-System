namespace Simple_School_Management_System.Models
{
    public class Student : Person
    {
        #region -- Properties --

        public int StudentId { get; }
        public string SchoolYear { get; private set; } = string.Empty;
        public string Section { get; private set; } = string.Empty;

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
    }
}