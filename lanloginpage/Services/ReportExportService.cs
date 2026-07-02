using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using lanloginpage.Models;

namespace lanloginpage.Services
{
    public class ReportExportService
    {
        /// <summary>
        /// Marshals an engineering Mechanical BOM configuration and saves it as an Excel-compatible spreadsheet.
        /// </summary>
        public static bool ExportBomToExcelFile(BomHeader bom, string destinationPath)
        {
            if (bom == null || bom.Details == null) return false;

            var sb = new StringBuilder();

            // Establish corporate documentation standards headers matching uploaded files
            sb.AppendLine("LAN ENGINEERING & TECHNOLOGIES PVT LTD NOIDA");
            sb.AppendLine($"Document Name:,Mechanical Bill of Materials Layout Spreadsheet,Format No:,LAN/MECH/BOM-F01");
            sb.AppendLine($"BOM Reference Serial:,{bom.BomNumber},Revision Tracking Number:,{bom.RevisionNumber:D2}");
            sb.AppendLine($"Target Project:,{bom.ProjectName},Meter Profile Association:,{bom.MeterType}");
            sb.AppendLine($"Base Design Scale Milestones:,{bom.BaseMeterLength:F2} Meters,Compilation Timestamp:,{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Internal Engineering Notes:,{(string.IsNullOrEmpty(bom.Notes) ? "None Recorded" : bom.Notes.Replace(",", ";"))}");
            sb.AppendLine();

            // Inject structural layout columns
            sb.AppendLine("S.No.,Component Code,Material Component Name,UOM,Base Qty (per Meter),Calculated Qty,Manual Override Qty,Final Target Demand Qty,Row Remarks");

            int serialCounter = 1;
            foreach (var line in bom.Details)
            {
                string overrideStr = line.OverrideQty.HasValue ? line.OverrideQty.Value.ToString("F4") : "None";
                string remarkClean = string.IsNullOrEmpty(line.Remarks) ? "" : line.Remarks.Replace(",", " ").Replace("\r", " ").Replace("\n", " ");

                sb.AppendLine($"{serialCounter}," +
                              $"\"{line.ComponentCode}\"," +
                              $"\"{line.ComponentName}\"," +
                              $"\"{line.Unit}\"," +
                              $"{line.BaseQuantity:F6}," +
                              $"{line.CalculatedQty:F4}," +
                              $"{overrideStr}," +
                              $"{line.FinalTargetQuantity:F4}," +
                              $"\"{remarkClean}\"");
                serialCounter++;
            }

            try
            {
                File.WriteAllText(destinationPath, sb.ToString(), Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"File system write block error: {ex.Message}", "Export Aborted", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Converts shop floor material requisition slips directly into a compliance file format matching corporate schema styles.
        /// </summary>
        public static bool ExportRequisitionToExcelFile(RequisitionHeader slip, string destinationPath)
        {
            if (slip == null || slip.Details == null) return false;

            var sb = new StringBuilder();

            // Mirror matching parameters extracted out of your 'LAN/STR/F-05' standard layout sheet template
            sb.AppendLine("LAN ENGINEERING & TECHNOLOGIES PVT LTD NOIDA");
            sb.AppendLine("Format No.:,LAN/STR/F-05,Rev. No:,00,Rev. Date:,01.04.2023");
            sb.AppendLine("Material Requisition Slip File Layout Tracker");
            sb.AppendLine();
            sb.AppendLine($"Requisition Slip No.:,{slip.ReqNumber},Target Batch Sizing (Kit),{slip.TargetMeter:F2},Date:,{DateTime.Now:yyyy-MM-dd}");
            sb.AppendLine($"Requesting Department:,Production,Product Name:,Energy Meter,Project Association:,{slip.ProjectName}");
            sb.AppendLine($"Current Lifecycle Workflow State:,{slip.Status.ToUpper()}");
            sb.AppendLine();

            // Tabular metadata header block mappings
            sb.AppendLine("S.No.,Material Component Description,Identification Code,UOM,Formula Scaled Qty,Target Demand Qty,Issued Warehouse Qty,Remaining Delta Balance,Line Tracking Remarks");

            int index = 1;
            foreach (var line in slip.Details)
            {
                string commentClean = string.IsNullOrEmpty(line.Remarks) ? "" : line.Remarks.Replace(",", " ").Replace("\r", " ").Replace("\n", " ");

                sb.AppendLine($"{index}," +
                              $"\"{line.ComponentName}\"," +
                              $"\"{line.ComponentCode}\"," +
                              $"\"{line.Unit}\"," +
                              $"{line.ScaledRequiredQty:F4}," +
                              $"{line.ModifiedQty:F4}," +
                              $"{line.IssuedQty:F4}," +
                              $"{line.RemainingQty:F4}," +
                              $"\"{commentClean}\"");
                index++;
            }

            try
            {
                File.WriteAllText(destinationPath, sb.ToString(), Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"IO system access violation: {ex.Message}", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}