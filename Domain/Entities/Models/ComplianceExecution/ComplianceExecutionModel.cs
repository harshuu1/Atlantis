using System;
using System.Collections.Generic;

namespace Entities.Models.ComplianceExecution
{
    /// <summary>
    /// Represents the data model for ComplianceExecution entity.
    /// </summary>
    public class ComplianceExecutionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Executioncode text value.
        /// </summary>
        public string Executioncode { get; set; }

        /// <summary>
        /// Gets or sets the Templateid identifier from ComplianceTemplate.
        /// </summary>
        public Int32 Templateid { get; set; }

        /// <summary>
        /// Gets or sets the Templateid display value from ComplianceTemplate.
        /// </summary>
        public string? Templateid_ComplianceTemplate { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Siteid identifier from OperationalSite.
        /// </summary>
        public Int32 Siteid { get; set; }

        /// <summary>
        /// Gets or sets the Siteid display value from OperationalSite.
        /// </summary>
        public string? Siteid_OperationalSite { get; set; }

        /// <summary>
        /// Gets or sets the Auditorempid identifier from Employee.
        /// </summary>
        public Int32 Auditorempid { get; set; }

        /// <summary>
        /// Gets or sets the Auditorempid display value from Employee.
        /// </summary>
        public string? Auditorempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Approverempid identifier from Employee.
        /// </summary>
        public Int32 Approverempid { get; set; }

        /// <summary>
        /// Gets or sets the Approverempid display value from Employee.
        /// </summary>
        public string? Approverempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Scheduleddate date/time value.
        /// </summary>
        public DateOnly Scheduleddate { get; set; }

        /// <summary>
        /// Gets or sets the Completeddate date/time value.
        /// </summary>
        public DateOnly? Completeddate { get; set; }

        /// <summary>
        /// Gets or sets the Questionschecked value.
        /// </summary>
        public int Questionschecked { get; set; }

        /// <summary>
        /// Gets or sets the Questionscompliant value.
        /// </summary>
        public int Questionscompliant { get; set; }

        /// <summary>
        /// Gets or sets the Compliancepercent decimal value.
        /// </summary>
        public decimal? Compliancepercent { get; set; }

        /// <summary>
        /// Gets or sets the Executionstatus text value.
        /// </summary>
        public string Executionstatus { get; set; }

        /// <summary>
        /// Gets or sets the AuditorSignature signature as byte array.
        /// </summary>
        public byte[]? AuditorSignature { get; set; }

        private string? _AuditorSignatureBase64;
        /// <summary>
        /// Gets or sets the AuditorSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? AuditorSignatureBase64
        {
            get => !string.IsNullOrEmpty(_AuditorSignatureBase64) ? _AuditorSignatureBase64 : (AuditorSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(AuditorSignature)}" : null);
            set => _AuditorSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ComplianceExecution entity with related data and hierarchical information.
    /// </summary>
    public class ComplianceExecutionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ComplianceExecution identifier.
        /// </summary>
        public Int32 ComplianceExecutionId { get; set; }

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
        /// Gets or sets the comma-separated names from ComplianceExecution.
        /// </summary>
      public string ComplianceExecutionNames { get; set; }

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
