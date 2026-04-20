namespace ASP.NET_MVC.Models
{
    public class Joke
    {
        public int Id { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }

        public int Likes { get; set; } = 0;

        public List<Comment> Comments { get; set; }
    }
}