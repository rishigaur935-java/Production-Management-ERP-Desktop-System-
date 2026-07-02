using System;
using System.Collections.Generic;
using lanloginpage.Models;
using lanloginpage.Repositories;

namespace lanloginpage.Services
{
    public class RequisitionService
    {
        private readonly RequisitionRepository _reqRepo = new RequisitionRepository();

        public List<RequisitionHeader> LocateRequisitionRecords(string project, string slipNum) =>
            _reqRepo.FilterRequisitions(project, slipNum);

        public List<RequisitionDetail> ExtractSlipLines(int reqId) => _reqRepo.GetRequisitionDetails(reqId);

        public List<RequisitionFinalHistory> LoadComponentLedger(string proj, string code, string slip) =>
            _reqRepo.GetComponentTrackingMatrix(proj, code, slip);

        public RequisitionHeader CompileRequisitionFromBom(BomHeader bom, decimal targetRunMeter)
        {
            var document = new RequisitionHeader
            {
                RequisitionID = 0,
                BomID = bom.BomID,
                BomNumber = bom.BomNumber,
                ProjectName = bom.ProjectName,
                TargetMeter = targetRunMeter,
                Status = "Draft",
                ReqNumber = "REQ-" + DateTime.Now.ToString("yyyyMMdd-HHmmss")
            };

            foreach (var item in bom.Details)
            {
                decimal optimizedScaleOutput = item.BaseQuantity * targetRunMeter;

                document.Details.Add(new RequisitionDetail
                {
                    ReqDetailID = 0,
                    ComponentID = item.ComponentID,
                    ComponentCode = item.ComponentCode,
                    ComponentName = item.ComponentName,
                    Unit = item.Unit,
                    ScaledRequiredQty = optimizedScaleOutput,
                    ModifiedQty = optimizedScaleOutput,
                    IssuedQty = 0,
                    Remarks = $"Derived using factor validation footprint logic rule metric from {bom.BomNumber}"
                });
            }

            return document;
        }

        public bool SaveDraftRequisition(RequisitionHeader document)
        {
            document.Status = "Draft";
            return _reqRepo.SaveRequisition(document);
        }

        public bool RouteToApprovalWorkflow(RequisitionHeader document)
        {
            document.Status = "Pending";
            return _reqRepo.SaveRequisition(document);
        }

        public bool EnforceFulfillmentApproval(RequisitionHeader document, out string analyticalFeedback)
        {
            if (document.RequisitionID == 0)
            {
                analyticalFeedback = "Cannot authorize uncommitted transient document blocks.";
                return false;
            }

            document.Status = "Approved";

            List<RequisitionDetail> stagingAllocationBlock = new List<RequisitionDetail>();

            foreach (var row in document.Details)
            {
                row.IssuedQty = row.ModifiedQty;

                stagingAllocationBlock.Add(new RequisitionDetail
                {
                    ComponentID = row.ComponentID,
                    IssuedQty = row.ModifiedQty
                });
            }

            try
            {
                bool statusUpdateCheck = _reqRepo.SaveRequisition(document);
                bool dispatchValidationCheck = _reqRepo.IssueInventoryStock(document.RequisitionID, stagingAllocationBlock);

                if (statusUpdateCheck && dispatchValidationCheck)
                {
                    analyticalFeedback = "Transaction authorized. Inventory units pulled securely.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                analyticalFeedback = $"Transaction processing failure: {ex.Message}";
                return false;
            }

            analyticalFeedback = "Relational pipeline failure.";
            return false;
        }

        public bool RejectRequisition(RequisitionHeader document)
        {
            document.Status = "Rejected";
            return _reqRepo.SaveRequisition(document);
        }
    }
}