namespace Simple_School_Management_System.Models
{
    // Parent / Base Class
    public class Teacher
    {
        #region -- Properties --

        public int TeacherId { get; set; }
        public string FullName { get; set; } = "";
        public string SubjectSpecialty { get; set; } = "";

        #endregion

        #region -- Constructors Parameters --

        public Teacher(int teacherid, string fullname, string subjectspecialty)
        {
            TeacherId = teacherid;
            FullName = fullname;
            SubjectSpecialty = subjectspecialty;
        }

        #endregion

    }
}
