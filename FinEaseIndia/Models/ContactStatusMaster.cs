using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace FinEaseIndia.Models
{
    public class ContactStatusMaster
    {
        [BsonId]
        [BsonRepresentation(BsonType.Int32)]
        public int Id { get; set; } 

        [BsonElement("StatusName")]
        public string StatusName { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
