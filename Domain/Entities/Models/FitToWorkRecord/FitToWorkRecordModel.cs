using System;
using System.Collections.Generic;

namespace Entities.Models.FitToWorkRecord
{
    /// <summary>
    /// Represents the data model for FitToWorkRecord entity.
    /// </summary>
    public class FitToWorkRecordModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Ftwcode text value.
        /// </summary>
        public string Ftwcode { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid identifier from Employee.
        /// </summary>
        public Int32 Employeeid { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid display value from Employee.
        /// </summary>
        public string? Employeeid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Screeningdate date/time value.
        /// </summary>
        public DateOnly Screeningdate { get; set; }

        /// <summary>
        /// Gets or sets the Validuntildate date/time value.
        /// </summary>
        public DateOnly Validuntildate { get; set; }

        /// <summary>
        /// Gets or sets the Medicalclearance text value.
        /// </summary>
        public string Medicalclearance { get; set; }

        /// <summary>
        /// Gets or sets the Tempcheckcelsius decimal value.
        /// </summary>
        public decimal? Tempcheckcelsius { get; set; }

        /// <summary>
        /// Gets or sets the Doctornotes text value.
        /// </summary>
        public string? Doctornotes { get; set; }

        /// <summary>
        /// Gets or sets the Iscleared boolean value.
        /// </summary>
        public bool Iscleared { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FitToWorkRecord entity with related data and hierarchical information.
    /// </summary>
    public class FitToWorkRecordReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FitToWorkRecord identifier.
        /// </summary>
        public Int32 FitToWorkRecordId { get; set; }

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
        /// Gets or sets the comma-separated names from FitToWorkRecord.
        /// </summary>
      public string FitToWorkRecordNames { get; set; }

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
