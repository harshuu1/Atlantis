using System;
using System.Collections.Generic;

namespace Entities.Models.ChangeManagement
{
    /// <summary>
    /// Represents the data model for ChangeManagement entity.
    /// </summary>
    public class ChangeManagementModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Mocnumber text value.
        /// </summary>
        public string Mocnumber { get; set; }

        /// <summary>
        /// Gets or sets the Mocvariant text value.
        /// </summary>
        public string Mocvariant { get; set; }

        /// <summary>
        /// Gets or sets the Requestdate date/time value.
        /// </summary>
        public DateOnly Requestdate { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Coordinatorempid identifier from Employee.
        /// </summary>
        public Int32 Coordinatorempid { get; set; }

        /// <summary>
        /// Gets or sets the Coordinatorempid display value from Employee.
        /// </summary>
        public string? Coordinatorempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Changetitle text value.
        /// </summary>
        public string Changetitle { get; set; }

        /// <summary>
        /// Gets or sets the Reasonforchange text value.
        /// </summary>
        public string Reasonforchange { get; set; }

        /// <summary>
        /// Gets or sets the Impactreview rich text content / color value.
        /// </summary>
        public string? Impactreview { get; set; }

        /// <summary>
        /// Gets or sets the Isreplacement boolean value.
        /// </summary>
        public bool Isreplacement { get; set; }

        /// <summary>
        /// Gets or sets the Affectedareas values from WorkLocation.
        /// </summary>
        public string? Affectedareas_WorkLocation { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Affectedareas from WorkLocation.
        /// </summary>
        public string? Affectedareas_WorkLocationIds { get; set; }

        /// <summary>
        /// Gets or sets the Riskmatrixid identifier from RiskMatrixBand.
        /// </summary>
        public Int32 Riskmatrixid { get; set; }

        /// <summary>
        /// Gets or sets the Riskmatrixid display value from RiskMatrixBand.
        /// </summary>
        public string? Riskmatrixid_RiskMatrixBand { get; set; }

        /// <summary>
        /// Gets or sets the Authorizerempid identifier from Employee.
        /// </summary>
        public Int32 Authorizerempid { get; set; }

        /// <summary>
        /// Gets or sets the Authorizerempid display value from Employee.
        /// </summary>
        public string? Authorizerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Mocstatus text value.
        /// </summary>
        public string Mocstatus { get; set; }

        /// <summary>
        /// Gets or sets the AuthorizerSignOff signature as byte array.
        /// </summary>
        public byte[]? AuthorizerSignOff { get; set; }

        private string? _AuthorizerSignOffBase64;
        /// <summary>
        /// Gets or sets the AuthorizerSignOff signature as Base64 encoded string for display.
        /// </summary>
        public string? AuthorizerSignOffBase64
        {
            get => !string.IsNullOrEmpty(_AuthorizerSignOffBase64) ? _AuthorizerSignOffBase64 : (AuthorizerSignOff != null ? $"data:image/png;base64,{Convert.ToBase64String(AuthorizerSignOff)}" : null);
            set => _AuthorizerSignOffBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ChangeManagement entity with related data and hierarchical information.
    /// </summary>
    public class ChangeManagementReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ChangeManagement identifier.
        /// </summary>
        public Int32 ChangeManagementId { get; set; }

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
        /// Gets or sets the comma-separated names from ChangeManagement.
        /// </summary>
      public string ChangeManagementNames { get; set; }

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
