using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace FinEaseIndia.Models
{
   
    public class ContactUs
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string? Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;    
        public string LoanTypeOfInterest { get; set; } = null!;
        public string Message { get; set; }

        [BsonRepresentation(BsonType.String)]
        public int StatusId { get; set; } = 1; // 1 = Pending by default
        public bool Seen { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }

    public class ContactUsDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string LoanTypeOfInterest { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int StatusId { get; set; } = 1; // Pending, FollowUp, OnlySeen
        public bool Seen { get; set; } = false;
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
