using System;
using System.Collections.Generic;

namespace lanloginpage.Models
{
    public class RequisitionHeader
    {
        public int RequisitionID { get; set; }
        public int BomID { get; set; }
        public string ReqNumber { get; set; }
        public decimal TargetMeter { get; set; } // Specific production run size requested (e.g., 500 out of a 3000 master base)
        public string Status { get; set; }        // Draft, Pending, Approved, Rejected, Closed
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Joined Tracking Parameters
        public string ProjectName { get; set; }
        public string BomNumber { get; set; }

        // Row details breakdown for transactional fulfillment tracking
        public List<RequisitionDetail> Details { get; set; } = new List<RequisitionDetail>();
    }
}