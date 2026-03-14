using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FinEaseIndia.Models
{
   
    public class ApplyForLoan
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string? Id { get; set; }
        public string FullName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;
        public string? AlternateContactNumber { get; set; } 
        public string LoanType { get; set; } = null!;
        public decimal LoanAmount { get; set; }
        public decimal MonthlyIncome { get; set; } 
        public string CurrentAddress { get; set; } = null!;
        public string LoanPurpose { get; set; } = null!;
        public string EmploymentType { get; set; } = null!;
        [BsonRepresentation(BsonType.String)]
        public int StatusId { get; set; } = 1; // 1 = Pending by default
        public bool Seen { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }
    public class ApplyForLoanDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string? AlternateContactNumber { get; set; }
        public string LoanType { get; set; } = string.Empty;
        public decimal LoanAmount { get; set; }
        public decimal MonthlyIncome { get; set; }
        public string CurrentAddress { get; set; } = string.Empty;
        public string LoanPurpose { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public int StatusId { get; set; } = 1; // 1 = Pending by default
        public bool Seen { get; set; } = false;
        public DateTime CreatedDate { get; set; }
    }
}
