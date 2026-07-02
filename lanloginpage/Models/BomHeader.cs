using System;
using System.Collections.Generic;

namespace lanloginpage.Models
{
    public class BomHeader
    {
        public int BomID { get; set; }
        public int ProjectID { get; set; }
        public string BomNumber { get; set; }
        public decimal BaseMeterLength { get; set; } // The layout design length milestone (e.g., 3000, 5000)
        public int RevisionNumber { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Flattened Lookup Join Fields for simplified UI Binding
        public string ProjectName { get; set; }
        public string MeterType { get; set; }

        // Strongly typed sub-collection representing child details
        public List<BomDetail> Details { get; set; } = new List<BomDetail>();
    }
}