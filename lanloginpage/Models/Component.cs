using System;

namespace lanloginpage.Models
{
    public class Component
    {
        public int ComponentID { get; set; }
        public string ComponentCode { get; set; }
        public string ComponentName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Unit { get; set; }
        public decimal Rate { get; set; }
        public string Supplier { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        // Read-only property for binding directly to ComboBox or Search grids
        public string DisplayText => $"[{ComponentCode}] {ComponentName} ({Unit})";
    }
}