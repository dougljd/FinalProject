using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Members
    {
        [Key]
        public int MemberId { get; set; }
        public string FullName { get; set; } = "";
        public DateTime Birthdate { get; set; }
        public string CollegeProgram { get; set; } = "";
        public string YearInProgram { get; set; } = "";
    }
}