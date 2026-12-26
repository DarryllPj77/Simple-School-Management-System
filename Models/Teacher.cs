using Simple_School_Management_System.Interfaces;

namespace Simple_School_Management_System.Models
{
    // Represents a teacher, including teaching specialty and assigned year.
    public class Teacher : Person, IDisplayInfo, ITeachCourse
    {
        #region -- Properties --

        public int TeacherId { get; }
        public string SubjectSpecialty { get; private set; } = string.Empty;
        public string YearHandling { get; private set; } = string.Empty;
        private readonly HashSet<int> _assignedCourseIds = new HashSet<int>();

        #endregion

        #region -- Constructor Parameters --

        public Teacher(int teacherId, string fullName, int age, string subjectSpecialty, string yearHandling)
            : base(fullName, age)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(teacherId);
            TeacherId = teacherId;

            ChangeSpecialty(subjectSpecialty);
            UpdateYearHandling(yearHandling);
        }

        #endregion

        #region -- Methods --

        public void ChangeSpecialty(string specialty)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(specialty);
            SubjectSpecialty = specialty.Trim();
        }

        public void UpdateYearHandling(string newYearHandling)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newYearHandling);
            YearHandling = newYearHandling.Trim();
        }

        #endregion

        #region Override Teacher Details

        public override string GetDetails()
        {
            return $"Teacher: {TeacherId} | {FullName} | Age : {Age} | {SubjectSpecialty} (Handling : {YearHandling})";
        }

        #endregion

        #region -- Implement Role Overrides --

        public override string GetRole()
        {
            return "Teacher";
        }

        #endregion

        #region -- Implement IDisplayInfo --

        // Provides the teacher's formatted details through the display contract.
        public string GetDisplayInfo()
        {
            return GetDetails();
        }

        #endregion

        #region -- Implement Multiple Interface References --

        public bool AssignCourse(int courseId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(courseId);
            return _assignedCourseIds.Add(courseId);
        }

        public IReadOnlyCollection<int> GetAssignedCourseIds()
        {
            return _assignedCourseIds.ToArray();
        }

        #endregion
    }
}