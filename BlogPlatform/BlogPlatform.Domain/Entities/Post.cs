using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogPlatform.Domain.Entities
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int AuthorId { get; set; }

        // Navigation
        [ForeignKey(nameof(AuthorId))]
        public User Author { get; set; } = null!;

        public List<Comment> Comments { get; set; } = new();
        public List<Tag> Tags { get; set; } = new();
    }
}