using System;

namespace lanloginpage.Models
{
    public class Project
    {
        public int ProjectID { get; set; }
        public string ProjectNumber { get; set; }
        public string ProjectName { get; set; }
        public string MeterType { get; set; } // Matches options: 5000 Meter, 10000 Meter, etc.
        public string Status { get; set; }     // Restricted to "Open" or "Closed"
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}