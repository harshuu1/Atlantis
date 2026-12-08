using System;
using System.Collections.Generic;

namespace Entities.Models.PermitPrecaution
{
    /// <summary>
    /// Represents the data model for PermitPrecaution entity.
    /// </summary>
    public class PermitPrecautionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Precautioncode text value.
        /// </summary>
        public string Precautioncode { get; set; }

        /// <summary>
        /// Gets or sets the Precautiontitle text value.
        /// </summary>
        public string Precautiontitle { get; set; }

        /// <summary>
        /// Gets or sets the Precautiongroup text value.
        /// </summary>
        public string Precautiongroup { get; set; }

        /// <summary>
        /// Gets or sets the Permittypeid identifier from PermitTypeMaster.
        /// </summary>
        public Int32 Permittypeid { get; set; }

        /// <summary>
        /// Gets or sets the Permittypeid display value from PermitTypeMaster.
        /// </summary>
        public string? Permittypeid_PermitTypeMaster { get; set; }

        /// <summary>
        /// Gets or sets the Isactive boolean value.
        /// </summary>
        public bool Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PermitPrecaution entity with related data and hierarchical information.
    /// </summary>
    public class PermitPrecautionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PermitPrecaution identifier.
        /// </summary>
        public Int32 PermitPrecautionId { get; set; }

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
        /// Gets or sets the comma-separated names from PermitPrecaution.
        /// </summary>
      public string PermitPrecautionNames { get; set; }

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
