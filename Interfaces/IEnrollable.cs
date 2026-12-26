namespace Simple_School_Management_System.Interfaces
{
    #region -- Create IEnrollable
    // Defines the ability to enroll in a course and report whether it was added.
    public interface IEnrollable
    {
        // Returns true only when the course was newly added to the enrollment.
        bool EnrollInCourse(int courseId);
    }
    #endregion
}
