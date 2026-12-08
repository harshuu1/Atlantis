using System;
using System.Collections.Generic;

namespace Entities.Models.NonConformance
{
    /// <summary>
    /// Represents the data model for NonConformance entity.
    /// </summary>
    public class NonConformanceModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Ncnumber text value.
        /// </summary>
        public string Ncnumber { get; set; }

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
        /// Gets or sets the Nccategoryid identifier from IncidentCategory.
        /// </summary>
        public Int32 Nccategoryid { get; set; }

        /// <summary>
        /// Gets or sets the Nccategoryid display value from IncidentCategory.
        /// </summary>
        public string? Nccategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Gets or sets the Affectedsystem text value.
        /// </summary>
        public string Affectedsystem { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid identifier from Employee.
        /// </summary>
        public Int32 Ownerempid { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid display value from Employee.
        /// </summary>
        public string? Ownerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Possiblecauseid identifier from RootCauseFactor.
        /// </summary>
        public Int32? Possiblecauseid { get; set; }

        /// <summary>
        /// Gets or sets the Possiblecauseid display value from RootCauseFactor.
        /// </summary>
        public string? Possiblecauseid_RootCauseFactor { get; set; }

        /// <summary>
        /// Gets or sets the Ncdescription rich text content / color value.
        /// </summary>
        public string? Ncdescription { get; set; }

        /// <summary>
        /// Gets or sets the Immediatecontainment text value.
        /// </summary>
        public string Immediatecontainment { get; set; }

        /// <summary>
        /// Gets or sets the Ncstatus text value.
        /// </summary>
        public string Ncstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for NonConformance entity with related data and hierarchical information.
    /// </summary>
    public class NonConformanceReferenceResponse
    {

        /// <summary>
        /// Gets or sets the NonConformance identifier.
        /// </summary>
        public Int32 NonConformanceId { get; set; }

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
        /// Gets or sets the comma-separated names from NonConformance.
        /// </summary>
      public string NonConformanceNames { get; set; }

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
