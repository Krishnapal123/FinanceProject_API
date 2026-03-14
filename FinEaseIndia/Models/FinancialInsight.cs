using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FinEaseIndia.Models
{
    public class FinancialInsight
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string? Id { get; set; }
        public string Slug { get; set; } = null!;
        public string Tag { get; set; } = null!;
        public string TagClass { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Excerpt { get; set; } = null!;
        public string date { get; set; }
        public string Read { get; set; } = null!;
        public string Author { get; set; } = null!;        
        public string? AuthorAvatar { get; set; }
        public string Image { get; set; } = null!;
        public bool? Featured { get; set; }
        public string? Category { get; set; }

        // IMPORTANT: Store as numeric for sorting
        public string? Views { get; set; }
        public string? Likes { get; set; }
        public List<string> Body { get; set; } = new();

        // Better to store as DateTime (not string)       
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }

    //public class FinancialInsight
    //{

    //    [BsonId]
    //    [BsonRepresentation(BsonType.ObjectId)]
    //    [JsonIgnore]
    //    public string? Id { get; set; }
    //    public string Title { get; set; } = null!;
    //    public string Heading { get; set; } = null!;
    //    public string Description { get; set; } = null!;
    //    public string ImagePath { get; set; } = null!;
    //    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    //    public DateTime? ModifiedDate { get; set; }
    //    public string? CreatedBy { get; set; }
    //    public string? ModifiedBy { get; set; }
    //}
}
