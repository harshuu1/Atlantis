using System;
using System.Collections.Generic;

namespace Entities.Models.RiskAssessment
{
    /// <summary>
    /// Represents the data model for RiskAssessment entity.
    /// </summary>
    public class RiskAssessmentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Assessmentcode text value.
        /// </summary>
        public string Assessmentcode { get; set; }

        /// <summary>
        /// Gets or sets the Methodologytype text value.
        /// </summary>
        public string Methodologytype { get; set; }

        /// <summary>
        /// Gets or sets the Documentrefno text value.
        /// </summary>
        public string? Documentrefno { get; set; }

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
        /// Gets or sets the Assessorempid identifier from Employee.
        /// </summary>
        public Int32 Assessorempid { get; set; }

        /// <summary>
        /// Gets or sets the Assessorempid display value from Employee.
        /// </summary>
        public string? Assessorempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Assessmentdate date/time value.
        /// </summary>
        public DateOnly Assessmentdate { get; set; }

        /// <summary>
        /// Gets or sets the Reviewduedate date/time value.
        /// </summary>
        public DateOnly Reviewduedate { get; set; }

        /// <summary>
        /// Gets or sets the Taskscope text value.
        /// </summary>
        public string Taskscope { get; set; }

        /// <summary>
        /// Gets or sets the Initialriskscore value.
        /// </summary>
        public int Initialriskscore { get; set; }

        /// <summary>
        /// Gets or sets the Residualriskscore value.
        /// </summary>
        public int Residualriskscore { get; set; }

        /// <summary>
        /// Gets or sets the Riskreductionpct decimal value.
        /// </summary>
        public decimal? Riskreductionpct { get; set; }

        /// <summary>
        /// Gets or sets the Alarpjustified boolean value.
        /// </summary>
        public bool Alarpjustified { get; set; }

        /// <summary>
        /// Gets or sets the Assessmentstatus text value.
        /// </summary>
        public string Assessmentstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for RiskAssessment entity with related data and hierarchical information.
    /// </summary>
    public class RiskAssessmentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the RiskAssessment identifier.
        /// </summary>
        public Int32 RiskAssessmentId { get; set; }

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
        /// Gets or sets the comma-separated names from RiskAssessment.
        /// </summary>
      public string RiskAssessmentNames { get; set; }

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
