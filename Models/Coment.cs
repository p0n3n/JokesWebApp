using System;
using System.ComponentModel.DataAnnotations;

namespace ASP.NET_MVC.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required] // ❗ cannot be null
        [MinLength(1)] // ❗ cannot be empty
        public string Content { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relationship
        public int JokeId { get; set; }
        public Joke Joke { get; set; }
    }
}