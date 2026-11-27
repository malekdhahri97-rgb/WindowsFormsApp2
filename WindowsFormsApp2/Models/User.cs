namespace WindowsFormsApp2.Models
{
    /// <summary>A person who logs in. Stored in the table Student of the MLD; Role = Student, Manager or Admin.</summary>
    public class User
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public override string ToString() { return FullName; }
    }
}
