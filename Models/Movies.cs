using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Movies
    {
        [Key]
        public int MovieId { get; set; }
        public string Title { get; set; } = "";
        public string Director { get; set; } = "";
        public DateTime ReleaseDate { get; set; }
        public string Genre { get; set; } = "";

        public Movies() { }
        public Movies(string title, string director, DateTime releaseDate, string genre)
        {
            Title = title;
            Director = director;
            ReleaseDate = releaseDate;
            Genre = genre;
        }
    }
}
