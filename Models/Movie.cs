namespace tjmodul9_103082400028.Models
{
    public class Movie
    {
        public string Title { get; set; } = string.Empty;

        public string Director { get; set; } = string.Empty;

        public List<string> Stars { get; set; } = new List<string>();

        public string Description { get; set; } = string.Empty;
    }
}