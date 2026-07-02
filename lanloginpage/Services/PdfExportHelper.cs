using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfFont = iTextSharp.text.Font;

namespace lanloginpage
{
    public static class PdfExportHelper
    {
        public static string ExportMechanicalBom(
            string filePath,
            string projectName,
            string meterLine,
            DateTime generatedAt,
            IReadOnlyCollection<BomGridItem> selectedRows)
        {
            if (selectedRows.Count == 0)
            {
                throw new InvalidOperationException("Select at least one BOM row before generating a PDF.");
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var document = new Document(PageSize.A4.Rotate(), 30f, 30f, 28f, 30f))
            {
                var writer = PdfWriter.GetInstance(document, stream);
                writer.SetPdfVersion(PdfWriter.PDF_VERSION_1_7);
                document.AddTitle("Mechanical Bill of Materials");
                document.AddAuthor("LAN Technologies");
                document.AddSubject(projectName);
                document.Open();

                var navy = new BaseColor(25, 45, 70);
                var steel = new BaseColor(52, 83, 116);
                var lightBlue = new BaseColor(230, 238, 247);
                var white = BaseColor.WHITE;
                var darkText = new BaseColor(35, 45, 55);

                var companyFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    18f,
                    PdfFont.BOLD,
                    navy);
                var titleFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    13f,
                    PdfFont.BOLD,
                    steel);
                var labelFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    9f,
                    PdfFont.BOLD,
                    darkText);
                var valueFont = FontFactory.GetFont(
                    FontFactory.HELVETICA,
                    9f,
                    PdfFont.NORMAL,
                    darkText);
                var headerFont = FontFactory.GetFont(
                    FontFactory.HELVETICA_BOLD,
                    9f,
                    PdfFont.BOLD,
                    white);

                var company = new Paragraph("LAN Technologies", companyFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 3f
                };
                document.Add(company);

                var title = new Paragraph("Engineering: Mechanical BOM Console", titleFont)
                {
                    Alignment = Element.ALIGN_CENTER,
                    SpacingAfter = 14f
                };
                document.Add(title);

                var details = new PdfPTable(4)
                {
                    WidthPercentage = 100f,
                    SpacingAfter = 14f
                };
                details.SetWidths(new[] { 14f, 36f, 14f, 36f });
                AddDetailCell(details, "Project Name", labelFont, lightBlue);
                AddDetailCell(details, projectName, valueFont, white);
                AddDetailCell(details, "Meter Line", labelFont, lightBlue);
                AddDetailCell(details, meterLine, valueFont, white);
                AddDetailCell(details, "Generated", labelFont, lightBlue);
                AddDetailCell(
                    details,
                    generatedAt.ToString("dd-MMM-yyyy hh:mm tt", CultureInfo.InvariantCulture),
                    valueFont,
                    white);
                AddDetailCell(details, "Selected Items", labelFont, lightBlue);
                AddDetailCell(
                    details,
                    selectedRows.Count.ToString(CultureInfo.InvariantCulture),
                    valueFont,
                    white);
                document.Add(details);

                var table = new PdfPTable(5)
                {
                    WidthPercentage = 100f,
                    HeaderRows = 1,
                    SplitLate = false,
                    SplitRows = true
                };
                table.SetWidths(new[] { 7f, 20f, 31f, 11f, 31f });

                AddHeaderCell(table, "S.N", headerFont, steel);
                AddHeaderCell(table, "Part name", headerFont, steel);
                AddHeaderCell(table, "Identification", headerFont, steel);
                AddHeaderCell(table, "Quantity", headerFont, steel);
                AddHeaderCell(table, "Remark", headerFont, steel);

                var index = 0;
                foreach (var row in selectedRows.OrderBy(item => item.SerialNumber))
                {
                    var background = index++ % 2 == 0 ? white : lightBlue;
                    AddBodyCell(
                        table,
                        row.SerialNumber.ToString(CultureInfo.InvariantCulture),
                        valueFont,
                        background,
                        Element.ALIGN_CENTER);
                    AddBodyCell(table, row.PartNo, valueFont, background);
                    AddBodyCell(table, row.Description, valueFont, background);
                    AddBodyCell(
                        table,
                        row.Quantity.ToString("0.####", CultureInfo.InvariantCulture) + " " + row.UnitOfMeasure,
                        valueFont,
                        background,
                        Element.ALIGN_CENTER);
                    AddBodyCell(table, row.MaterialSpec, valueFont, background);
                }

                document.Add(table);

                var footer = new Paragraph(
                    "This document was generated from the LAN Technologies Mechanical BOM control station.",
                    FontFactory.GetFont(
                        FontFactory.HELVETICA_OBLIQUE,
                        8f,
                        PdfFont.ITALIC,
                        new BaseColor(105, 105, 105)))
                {
                    Alignment = Element.ALIGN_RIGHT,
                    SpacingBefore = 12f
                };
                document.Add(footer);
                document.Close();
            }

            return filePath;
        }

        public static string ExportRequisitionSlip(
            string filePath,
            RequisitionSlipInfo slip,
            IReadOnlyCollection<RequisitionSlipLine> lines)
        {
            if (lines.Count == 0)
            {
                throw new InvalidOperationException("No requisition lines are available for PDF export.");
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var document = new Document(PageSize.A4.Rotate(), 24f, 24f, 24f, 24f))
            {
                var writer = PdfWriter.GetInstance(document, stream);
                writer.SetPdfVersion(PdfWriter.PDF_VERSION_1_7);
                document.AddTitle("Material Requisition Slip");
                document.AddAuthor("LAN Engineering & Technologies");
                document.Open();

                var navy = new BaseColor(25, 45, 70);
                var steel = new BaseColor(52, 83, 116);
                var light = new BaseColor(232, 238, 244);
                var white = BaseColor.WHITE;
                var text = new BaseColor(35, 45, 55);

                var companyFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16f, PdfFont.BOLD, navy);
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13f, PdfFont.BOLD, steel);
                var smallBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8.5f, PdfFont.BOLD, text);
                var small = FontFactory.GetFont(FontFactory.HELVETICA, 8.5f, PdfFont.NORMAL, text);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8.5f, PdfFont.BOLD, white);

                AddCompanyHeader(document, companyFont, titleFont, "Material Requisition Slip");

                var details = new PdfPTable(6) { WidthPercentage = 100f, SpacingAfter = 10f };
                details.SetWidths(new[] { 14f, 20f, 12f, 16f, 14f, 24f });
                AddDetailCell(details, "Format No", smallBold, light);
                AddDetailCell(details, "LAN/MRS/01", small, white);
                AddDetailCell(details, "Rev No", smallBold, light);
                AddDetailCell(details, "00", small, white);
                AddDetailCell(details, "Rev Date", smallBold, light);
                AddDetailCell(details, slip.SlipDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), small, white);
                AddDetailCell(details, "Slip No.", smallBold, light);
                AddDetailCell(details, slip.SlipNumber, small, white);
                AddDetailCell(details, "Kit Quantity", smallBold, light);
                AddDetailCell(details, slip.KitQuantity.ToString("0.####", CultureInfo.InvariantCulture), small, white);
                AddDetailCell(details, "Date", smallBold, light);
                AddDetailCell(details, slip.SlipDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), small, white);
                AddDetailCell(details, "Project", smallBold, light);
                AddDetailCell(details, slip.ProjectName, small, white);
                AddDetailCell(details, "Department", smallBold, light);
                AddDetailCell(details, slip.RequestingDepartment, small, white);
                AddDetailCell(details, "Product", smallBold, light);
                AddDetailCell(details, string.IsNullOrWhiteSpace(slip.ProductName) ? slip.MeterTypeName : slip.ProductName, small, white);
                document.Add(details);

                var table = new PdfPTable(8) { WidthPercentage = 100f, HeaderRows = 1, SplitLate = false, SplitRows = true };
                table.SetWidths(new[] { 6f, 24f, 20f, 10f, 8f, 14f, 14f, 18f });
                AddHeaderCell(table, "S.No.", headerFont, steel);
                AddHeaderCell(table, "Material Description", headerFont, steel);
                AddHeaderCell(table, "Identification", headerFont, steel);
                AddHeaderCell(table, "Quantity", headerFont, steel);
                AddHeaderCell(table, "UOM", headerFont, steel);
                AddHeaderCell(table, "Quantity Required", headerFont, steel);
                AddHeaderCell(table, "Quantity Issued", headerFont, steel);
                AddHeaderCell(table, "Remark", headerFont, steel);

                var index = 0;
                foreach (var line in lines.OrderBy(item => item.SerialNumber))
                {
                    var background = index++ % 2 == 0 ? white : light;
                    AddBodyCell(table, line.SerialNumber.ToString(CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.MaterialDescription, small, background);
                    AddBodyCell(table, line.Identification, small, background);
                    AddBodyCell(table, line.BomQuantity.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.UnitOfMeasure, small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.RequiredQuantity.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.QuantityIssued.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.Remark, small, background);
                }

                document.Add(table);
                AddSignatureBlock(document, smallBold);
                document.Close();
            }

            return filePath;
        }

        public static string ExportRequisitionFinal(
            string filePath,
            string projectName,
            IReadOnlyCollection<RequisitionFinalLine> lines)
        {
            if (lines.Count == 0)
            {
                throw new InvalidOperationException("No requisition final rows are available for PDF export.");
            }

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var document = new Document(PageSize.A4.Rotate(), 24f, 24f, 24f, 24f))
            {
                var writer = PdfWriter.GetInstance(document, stream);
                writer.SetPdfVersion(PdfWriter.PDF_VERSION_1_7);
                document.AddTitle("Material Requisition Final");
                document.AddAuthor("LAN Engineering & Technologies");
                document.Open();

                var navy = new BaseColor(25, 45, 70);
                var steel = new BaseColor(52, 83, 116);
                var light = new BaseColor(232, 238, 244);
                var white = BaseColor.WHITE;
                var text = new BaseColor(35, 45, 55);

                var companyFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16f, PdfFont.BOLD, navy);
                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 13f, PdfFont.BOLD, steel);
                var smallBold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8.5f, PdfFont.BOLD, text);
                var small = FontFactory.GetFont(FontFactory.HELVETICA, 8.5f, PdfFont.NORMAL, text);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8.5f, PdfFont.BOLD, white);

                AddCompanyHeader(document, companyFont, titleFont, "Material Requisition Final");

                var details = new PdfPTable(4) { WidthPercentage = 100f, SpacingAfter = 10f };
                details.SetWidths(new[] { 15f, 35f, 15f, 35f });
                AddDetailCell(details, "Project", smallBold, light);
                AddDetailCell(details, projectName, small, white);
                AddDetailCell(details, "Generated", smallBold, light);
                AddDetailCell(details, DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt", CultureInfo.InvariantCulture), small, white);
                document.Add(details);

                var table = new PdfPTable(8) { WidthPercentage = 100f, HeaderRows = 1, SplitLate = false, SplitRows = true };
                table.SetWidths(new[] { 6f, 18f, 24f, 18f, 8f, 14f, 14f, 14f });
                AddHeaderCell(table, "S.No.", headerFont, steel);
                AddHeaderCell(table, "Project Name", headerFont, steel);
                AddHeaderCell(table, "Material Description", headerFont, steel);
                AddHeaderCell(table, "Identification", headerFont, steel);
                AddHeaderCell(table, "UOM", headerFont, steel);
                AddHeaderCell(table, "Total Required", headerFont, steel);
                AddHeaderCell(table, "Total Issued", headerFont, steel);
                AddHeaderCell(table, "Balance", headerFont, steel);

                var index = 0;
                foreach (var line in lines.OrderBy(item => item.SerialNumber))
                {
                    var background = index++ % 2 == 0 ? white : light;
                    AddBodyCell(table, line.SerialNumber.ToString(CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.ProjectName, small, background);
                    AddBodyCell(table, line.MaterialDescription, small, background);
                    AddBodyCell(table, line.Identification, small, background);
                    AddBodyCell(table, line.UnitOfMeasure, small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.TotalRequired.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.TotalIssued.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                    AddBodyCell(table, line.Balance.ToString("0.####", CultureInfo.InvariantCulture), small, background, Element.ALIGN_CENTER);
                }

                document.Add(table);
                AddSignatureBlock(document, smallBold);
                document.Close();
            }

            return filePath;
        }

        private static void AddDetailCell(
            PdfPTable table,
            string text,
            PdfFont font,
            BaseColor background)
        {
            table.AddCell(new PdfPCell(new Phrase(text ?? string.Empty, font))
            {
                BackgroundColor = background,
                BorderColor = new BaseColor(190, 202, 215),
                Padding = 7f,
                VerticalAlignment = Element.ALIGN_MIDDLE
            });
        }

        private static void AddHeaderCell(
            PdfPTable table,
            string text,
            PdfFont font,
            BaseColor background)
        {
            table.AddCell(new PdfPCell(new Phrase(text, font))
            {
                BackgroundColor = background,
                BorderColor = background,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Padding = 8f
            });
        }

        private static void AddBodyCell(
            PdfPTable table,
            string text,
            PdfFont font,
            BaseColor background,
            int alignment = Element.ALIGN_LEFT)
        {
            table.AddCell(new PdfPCell(new Phrase(text ?? string.Empty, font))
            {
                BackgroundColor = background,
                BorderColor = new BaseColor(205, 214, 223),
                HorizontalAlignment = alignment,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Padding = 7f
            });
        }

        private static void AddCompanyHeader(
            Document document,
            PdfFont companyFont,
            PdfFont titleFont,
            string titleText)
        {
            var company = new Paragraph("LAN Engineering & Technologies", companyFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 2f
            };
            document.Add(company);

            var address = new Paragraph(
                "Noida, Uttar Pradesh",
                FontFactory.GetFont(FontFactory.HELVETICA, 9f, PdfFont.NORMAL, new BaseColor(70, 80, 90)))
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 5f
            };
            document.Add(address);

            var title = new Paragraph(titleText, titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 12f
            };
            document.Add(title);
        }

        private static void AddSignatureBlock(Document document, PdfFont font)
        {
            var signatures = new PdfPTable(3)
            {
                WidthPercentage = 100f,
                SpacingBefore = 18f
            };
            signatures.SetWidths(new[] { 33f, 33f, 34f });
            AddSignatureCell(signatures, "Signature Requestor", font);
            AddSignatureCell(signatures, "Signature Approver", font);
            AddSignatureCell(signatures, "Store In-Charge Signature", font);
            document.Add(signatures);

            var note = new Paragraph(
                "Note: Quantities must be verified by production and store before issue.",
                FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8f, PdfFont.ITALIC, new BaseColor(90, 90, 90)))
            {
                SpacingBefore = 8f
            };
            document.Add(note);
        }

        private static void AddSignatureCell(PdfPTable table, string text, PdfFont font)
        {
            table.AddCell(new PdfPCell(new Phrase("\n\n" + text, font))
            {
                BorderColor = new BaseColor(185, 195, 205),
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_BOTTOM,
                Padding = 8f,
                MinimumHeight = 54f
            });
        }
    }
}
