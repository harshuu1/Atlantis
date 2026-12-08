using System;
using System.Collections.Generic;

namespace Entities.Models.ControlledLibraryDoc
{
    /// <summary>
    /// Represents the data model for ControlledLibraryDoc entity.
    /// </summary>
    public class ControlledLibraryDocModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Docnumber text value.
        /// </summary>
        public string Docnumber { get; set; }

        /// <summary>
        /// Gets or sets the Doctitle text value.
        /// </summary>
        public string Doctitle { get; set; }

        /// <summary>
        /// Gets or sets the Doccategory text value.
        /// </summary>
        public string Doccategory { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Versionno text value.
        /// </summary>
        public string Versionno { get; set; }

        /// <summary>
        /// Gets or sets the Effectivedate date/time value.
        /// </summary>
        public DateOnly Effectivedate { get; set; }

        /// <summary>
        /// Gets or sets the Reviewdate date/time value.
        /// </summary>
        public DateOnly Reviewdate { get; set; }

        /// <summary>
        /// Gets or sets the Documentlink value.
        /// </summary>
        public string? Documentlink { get; set; }
        /// <summary>
        /// Gets or sets the Documentlink values from .
        /// </summary>
        public string? Documentlink_ { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid identifier from Employee.
        /// </summary>
        public Int32 Ownerempid { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid display value from Employee.
        /// </summary>
        public string? Ownerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Docstatus text value.
        /// </summary>
        public string Docstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ControlledLibraryDoc entity with related data and hierarchical information.
    /// </summary>
    public class ControlledLibraryDocReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ControlledLibraryDoc identifier.
        /// </summary>
        public Int32 ControlledLibraryDocId { get; set; }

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
        /// Gets or sets the comma-separated names from ControlledLibraryDoc.
        /// </summary>
      public string ControlledLibraryDocNames { get; set; }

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
