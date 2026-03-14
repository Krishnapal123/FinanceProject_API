using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FinEaseIndia.Models
{
    public class LoanSolution
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonIgnore]
        public string? Id { get; set; }
        public string Slug { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImagePath { get; set; } = null!;

        public List<string> ShortFeatures { get; set; } = new();
        public List<string> Features { get; set; } = new();
        public List<string> Details { get; set; } = new();

        // Loan Info Section
        public LoanInfo LoanInformation { get; set; } = new();

        // Audit Fields
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }

    public class LoanInfo
    {
        public string UpdatedOn { get; set; } = null!;
        public List<LoanSection> Sections { get; set; } = new();
        public List<string> Notes { get; set; } = new();
    }
    public class LoanSection
    {
        public string Title { get; set; } = null!;
        public List<string> Items { get; set; } = new();
    }

    //public class LoanSolution
    //{
    //    [BsonId]
    //    [BsonRepresentation(BsonType.ObjectId)]
    //    [JsonIgnore]
    //    public string? Id { get; set; }
    //    public string Name { get; set; } = null!;
    //    public string Description { get; set; } = null!;
    //    public List<string> BulletPoints { get; set; } = new();
    //    public string ImagePath { get; set; } = null!;
    //    public string Summary { get; set; } = null!;
    //    public string InterestRate { get; set; }        
    //    public string ProcessingFee { get; set; }       
    //    public string MaxTenure { get; set; }           

    //    public List<string> Benefits { get; set; } = new();   
    //    public List<string> Eligibility { get; set; } = new();           
    //    public List<string> IncomeRequirements { get; set; } = new();    
    //    public List<string> IdentityDocuments { get; set; } = new();   
    //    public List<string> IncomeDocuments { get; set; } = new();      

    //    public string ProcessingTime { get; set; }      
    //    public string SecurityCollateral { get; set; }   
    //    public string PrepaymentOptions { get; set; }   

    //    public List<FAQItem> FAQs { get; set; } = new(); 

    //    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    //    public DateTime? ModifiedDate { get; set; }
    //    public string? CreatedBy { get; set; }
    //    public string? ModifiedBy { get; set; }

    //    public class FAQItem
    //    {
    //        public string Question { get; set; }
    //        public string Answer { get; set; }
    //    }
    //}
}
