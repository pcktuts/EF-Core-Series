using System.ComponentModel.DataAnnotations;

namespace EF_Core_Series.Model
{
    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        [EmailAddress]
        public required string Email { get; set; }

    }
}
