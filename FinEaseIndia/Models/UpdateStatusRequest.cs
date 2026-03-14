using System.Text.Json.Serialization;

namespace FinEaseIndia.Models
{
    public class UpdateStatusRequest
    {
       public int StatusId { get; set; } = 1; // Default = Pending
       public bool Seen { get; set; } = false;
    }

    public class UpdateStatusRequestForAdmin
    {
        public int StatusId { get; set; } // 1 = Pending, 2 = Followup, 3 = OnlySeen
        
    }
}
