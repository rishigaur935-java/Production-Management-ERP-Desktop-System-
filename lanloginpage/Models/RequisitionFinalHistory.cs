using System;

namespace lanloginpage.Models
{
    public class RequisitionFinalHistory
    {
        public int FinalHistoryID { get; set; }
        public int RequisitionID { get; set; }
        public int ComponentID { get; set; }
        public decimal QuantityIssued { get; set; }
        public DateTime TransactionDate { get; set; }

        // Aggregate Report-Specific Metadata variables
        public string ReqNumber { get; set; }
        public string ProjectName { get; set; }
        public string ComponentCode { get; set; }
        public string ComponentName { get; set; }
        public string Unit { get; set; }
    }
}