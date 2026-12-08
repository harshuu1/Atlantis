namespace DTOs.ActionItem.List
{
    public class ActionItemListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Actioncode
        /// </summary>
        public string? Actioncode { get; set; }

        /// <summary>
        /// Sourcemodule
        /// </summary>
        public string? Sourcemodule { get; set; }

        /// <summary>
        /// Sourcerecordref
        /// </summary>
        public string? Sourcerecordref { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32? Plantid { get; set; }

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
        public Int32? Assignedempid { get; set; }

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
        public Int32? Approverempid { get; set; }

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
        public Int32? Priorityid { get; set; }

        /// <summary>
        /// Priorityid_ActionPriorityIds
        /// </summary>
        public string? Priorityid_ActionPriorityIds { get; set; }

        /// <summary>
        /// Priorityid_ActionPriorityIds
        /// </summary>
        public string? Priorityid_ActionPriority { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
