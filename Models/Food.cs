using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Food
    {
        [Key]
        public int FoodId { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Cuisine { get; set; } = "";
        public int Calories { get; set; }
        public bool IsVegetarian { get; set; }
    }
}
