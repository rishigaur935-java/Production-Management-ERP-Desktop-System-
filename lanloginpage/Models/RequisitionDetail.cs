namespace lanloginpage.Models
{
    public class RequisitionDetail
    {
        public int ReqDetailID { get; set; }
        public int RequisitionID { get; set; }
        public int ComponentID { get; set; }
        public decimal ScaledRequiredQty { get; set; } // Result of formula engine auto-calculation
        public decimal ModifiedQty { get; set; }       // User-editable field tracking field overrides
        public decimal IssuedQty { get; set; }         // Material physically distributed out of the warehouse
        public string Remarks { get; set; }

        // Flattened lookup properties for DataGridView presentation
        public string ComponentCode { get; set; }
        public string ComponentName { get; set; }
        public string Unit { get; set; }

        // Read-only validation rule parameter evaluating balance states
        public decimal RemainingQty => ModifiedQty - IssuedQty;
    }
}