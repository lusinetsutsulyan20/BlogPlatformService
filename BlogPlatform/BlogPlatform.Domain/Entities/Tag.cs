using System.Collections.Generic;

namespace BlogPlatform.Domain.Entities
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public List<Post> Posts { get; set; } = new();
    }
}