using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Hobby
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SkillLevel { get; set; }
    }
}