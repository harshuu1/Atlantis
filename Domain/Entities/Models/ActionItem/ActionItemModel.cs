using System;
using System.Collections.Generic;

namespace Entities.Models.ActionItem
{
    /// <summary>
    /// Represents the data model for ActionItem entity.
    /// </summary>
    public class ActionItemModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Actioncode text value.
        /// </summary>
        public string Actioncode { get; set; }

        /// <summary>
        /// Gets or sets the Sourcemodule text value.
        /// </summary>
        public string Sourcemodule { get; set; }

        /// <summary>
        /// Gets or sets the Sourcerecordref text value.
        /// </summary>
        public string Sourcerecordref { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Assignedempid identifier from Employee.
        /// </summary>
        public Int32 Assignedempid { get; set; }

        /// <summary>
        /// Gets or sets the Assignedempid display value from Employee.
        /// </summary>
        public string? Assignedempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Approverempid identifier from Employee.
        /// </summary>
        public Int32 Approverempid { get; set; }

        /// <summary>
        /// Gets or sets the Approverempid display value from Employee.
        /// </summary>
        public string? Approverempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Priorityid identifier from ActionPriority.
        /// </summary>
        public Int32 Priorityid { get; set; }

        /// <summary>
        /// Gets or sets the Priorityid display value from ActionPriority.
        /// </summary>
        public string? Priorityid_ActionPriority { get; set; }

        /// <summary>
        /// Gets or sets the Actiondescription text value.
        /// </summary>
        public string Actiondescription { get; set; }

        /// <summary>
        /// Gets or sets the Targetduedate date/time value.
        /// </summary>
        public DateOnly Targetduedate { get; set; }

        /// <summary>
        /// Gets or sets the Extendedduedate date/time value.
        /// </summary>
        public DateOnly? Extendedduedate { get; set; }

        /// <summary>
        /// Gets or sets the Completionevidencenotes text value.
        /// </summary>
        public string? Completionevidencenotes { get; set; }

        /// <summary>
        /// Gets or sets the Actionstatus text value.
        /// </summary>
        public string Actionstatus { get; set; }

        /// <summary>
        /// Gets or sets the ApproverSignOff signature as byte array.
        /// </summary>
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

    /// <summary>
    /// Represents the reference response model for ActionItem entity with related data and hierarchical information.
    /// </summary>
    public class ActionItemReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ActionItem identifier.
        /// </summary>
        public Int32 ActionItemId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier for hierarchical relationships.
        /// </summary>
       public Int32 ParentIdColumn { get; set; }

        /// <summary>
        /// Gets or sets the list of document names associated with this entity.
        /// </summary>
       public List<string> DocumentName { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether this is a parent table.
        /// </summary>
       public bool IsParentTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this entity has child references.
        /// </summary>
       public bool HasChildReferences { get; set; }

        /// <summary>
        /// Gets or sets the list of child table names.
        /// </summary>
       public List<string> ChildTableNames { get; set; } = new();

        /// <summary>
        /// Gets or sets the comma-separated names from .
        /// </summary>
      public string Names { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from ActionItem.
        /// </summary>
      public string ActionItemNames { get; set; }

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their associated name lists.
        /// </summary>
       public Dictionary<string, List<string>> NamesByTable { get; set; } = new();

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their additional item counts.
        /// </summary>
       public Dictionary<string, int> MoreCountByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the list of parent field names
        /// </summary>
       public Dictionary<string, List<string>> ParentFieldByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the display column name
        /// </summary>
       public Dictionary<string, string> DisplayColumnByTable { get; set; }
    }
}
