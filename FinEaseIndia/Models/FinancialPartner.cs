using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FinEaseIndia.Models
{
    public class FinancialPartner
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string? Id { get; set; }
        public int HappyClients { get; set; }
        public int LoansDisbursed { get; set; }
        public int PartnerBanks { get; set; }
        public double ApprovalRate { get; set; }  // percentage
        public int YearsOfTrust { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
