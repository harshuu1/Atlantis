using DTOs;
namespace DTOs.ActionItem.CardView
{
    public class ActionItemCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Actioncode
        /// </summary>
        public string Actioncode { get; set; }

        /// <summary>
        /// Sourcemodule
        /// </summary>
        public string Sourcemodule { get; set; }

        /// <summary>
        /// Sourcerecordref
        /// </summary>
        public string Sourcerecordref { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Assignedempid
        /// </summary>
        public Int32 Assignedempid { get; set; }

        /// <summary>
        /// Assignedempid_EmployeeIds
        /// </summary>
        public string? Assignedempid_EmployeeIds { get; set; }

        /// <summary>
        /// Assignedempid_EmployeeIds
        /// </summary>
        public string? Assignedempid_Employee { get; set; }

        /// <summary>
        /// Approverempid
        /// </summary>
        public Int32 Approverempid { get; set; }

        /// <summary>
        /// Approverempid_EmployeeIds
        /// </summary>
        public string? Approverempid_EmployeeIds { get; set; }

        /// <summary>
        /// Approverempid_EmployeeIds
        /// </summary>
        public string? Approverempid_Employee { get; set; }

        /// <summary>
        /// Priorityid
        /// </summary>
        public Int32 Priorityid { get; set; }

        /// <summary>
        /// Priorityid_ActionPriorityIds
        /// </summary>
        public string? Priorityid_ActionPriorityIds { get; set; }

        /// <summary>
        /// Priorityid_ActionPriorityIds
        /// </summary>
        public string? Priorityid_ActionPriority { get; set; }

        /// <summary>
        /// Actiondescription
        /// </summary>
        public string Actiondescription { get; set; }

        /// <summary>
        /// Targetduedate
        /// </summary>
        public DateOnly Targetduedate { get; set; }

        /// <summary>
        /// Extendedduedate
        /// </summary>
        public DateOnly? Extendedduedate { get; set; }

        /// <summary>
        /// Completionevidencenotes
        /// </summary>
        public string? Completionevidencenotes { get; set; }

        /// <summary>
        /// Actionstatus
        /// </summary>
        public string Actionstatus { get; set; }
        /// ApproverSignOff
        public byte[]? ApproverSignOff { get; set; }
        private string? _ApproverSignOffBase64;
        /// <summary>
        /// Gets or sets the ApproverSignOff signature as Base64 encoded string for display.
        /// </summary>
        public string? ApproverSignOffBase64
        {
            get => !string.IsNullOrEmpty(_ApproverSignOffBase64) ? _ApproverSignOffBase64 : (ApproverSignOff != null ? $"data:image/png;base64,{Convert.ToBase64String(ApproverSignOff)}" : null);
            set => _ApproverSignOffBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
