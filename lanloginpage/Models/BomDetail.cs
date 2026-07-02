namespace lanloginpage.Models
{
    public class BomDetail
    {
        public int BomDetailID { get; set; }
        public int BomID { get; set; }
        public int ComponentID { get; set; }
        public decimal BaseQuantity { get; set; } // Up to 6 decimal places for precision calculations (e.g., CRC Spray = 0.002857)
        public decimal CalculatedQty { get; set; }
        public decimal? OverrideQty { get; set; }   // Tracks manual engineering quantity adjustments
        public string Remarks { get; set; }

        // Metadata referenced during Grid Layout data loops
        public string ComponentCode { get; set; }
        public string ComponentName { get; set; }
        public string Unit { get; set; }

        // Dynamic formula property to extract the absolute operational target value
        public decimal FinalTargetQuantity => OverrideQty.HasValue ? OverrideQty.Value : CalculatedQty;
    }
}