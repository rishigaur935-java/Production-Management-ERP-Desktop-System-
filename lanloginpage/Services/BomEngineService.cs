using System;
using System.Collections.Generic;
using lanloginpage.Models;
using lanloginpage.Repositories;

namespace lanloginpage.Services
{
    public class BomEngineService
    {
        private readonly BomRepository _bomRepo = new BomRepository();

        public List<BomHeader> LocateBoms(string project, string bomNumber) =>
            _bomRepo.SearchBOMs(project, bomNumber);

        public BomHeader FetchBomStructure(int bomId) => _bomRepo.GetByID(bomId);

        /// <summary>
        /// Computes explicit volume outcomes scaling proportional benchmarks across 
        /// the engineering design layouts provided in the source datasets.
        /// </summary>
        public void ProcessCalculatedQuantities(BomHeader header)
        {
            if (header.BaseMeterLength <= 0) return;

            foreach (var detail in header.Details)
            {
                // Core industrial calculation mapping variables matching production rules:
                // BaseQuantity represents the fractional use metric per individual unit.
                detail.CalculatedQty = detail.BaseQuantity * header.BaseMeterLength;
            }
        }

        public bool CommitMechanicalBom(BomHeader header, out string operationalLog)
        {
            if (header.ProjectID <= 0)
            {
                operationalLog = "BOM binding tracking constraint violation: Target Project lookup missing.";
                return false;
            }
            if (header.Details.Count == 0)
            {
                operationalLog = "Cannot finalize configuration: Document contains empty engineering layout details.";
                return false;
            }

            // Enforce scaling normalization pass
            ProcessCalculatedQuantities(header);

            try
            {
                bool dynamicResult = _bomRepo.SaveBOM(header);
                operationalLog = dynamicResult ? "BOM compiled into database." : "Data tracking validation engine failure.";
                return dynamicResult;
            }
            catch (Exception ex)
            {
                operationalLog = $"System transaction execution rollback triggered: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Replicates a targeted mechanical BOM configuration layout, creating an incremental revision track.
        /// </summary>
        public BomHeader DuplicateAsNewRevision(int sourceBomId)
        {
            BomHeader parent = _bomRepo.GetByID(sourceBomId);
            if (parent == null) return null;

            var structuralCopy = new BomHeader
            {
                BomID = 0, // Cleared out identification variables to trigger database identity generation
                ProjectID = parent.ProjectID,
                ProjectName = parent.ProjectName,
                MeterType = parent.MeterType,
                BomNumber = parent.BomNumber + "-REV" + (parent.RevisionNumber + 1),
                BaseMeterLength = parent.BaseMeterLength,
                RevisionNumber = parent.RevisionNumber + 1,
                IsActive = true,
                Notes = $"System auto-cloned version trace from ancestral blueprint baseline index: {parent.BomNumber}"
            };

            foreach (var oldLine in parent.Details)
            {
                structuralCopy.Details.Add(new BomDetail
                {
                    BomDetailID = 0,
                    ComponentID = oldLine.ComponentID,
                    ComponentCode = oldLine.ComponentCode,
                    ComponentName = oldLine.ComponentName,
                    Unit = oldLine.Unit,
                    BaseQuantity = oldLine.BaseQuantity,
                    CalculatedQty = oldLine.CalculatedQty,
                    OverrideQty = oldLine.OverrideQty,
                    Remarks = oldLine.Remarks
                });
            }

            return structuralCopy;
        }
    }
}