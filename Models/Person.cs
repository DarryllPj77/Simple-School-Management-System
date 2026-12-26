namespace Simple_School_Management_System.Models
{
    // Owns identity and shared behavior inherited by every person type.
    public abstract class Person
    {
        #region -- Properties --

        public string FullName { get; private set; } = string.Empty;
        public int Age { get; private set; }

        #endregion

        #region -- Constructor Parameters --

        protected Person(string fullName, int age)
        {
            Rename(fullName);
            UpdateAge(age);
        }

        #endregion

        #region -- Methods --

        public void Rename(string newName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(newName);
            FullName = newName.Trim();
        }

        public void UpdateAge(int newAge)
        {
            if (newAge is < 5 or > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(newAge), "Age must be between 5 and 100.");
            }

            Age = newAge;
        }

        #endregion

        #region -- Introduce a virtual description --

        public virtual string GetDetails()
        {
            return $"Name: {FullName} | Age: {Age}";
        }

        #endregion

        #region -- Define Abstract Role --

        public abstract string GetRole();

        #endregion


    }
}
