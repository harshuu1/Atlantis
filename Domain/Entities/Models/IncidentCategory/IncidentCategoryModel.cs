using System;
using System.Collections.Generic;

namespace Entities.Models.IncidentCategory
{
    /// <summary>
    /// Represents the data model for IncidentCategory entity.
    /// </summary>
    public class IncidentCategoryModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Categorycode text value.
        /// </summary>
        public string Categorycode { get; set; }

        /// <summary>
        /// Gets or sets the Categoryname text value.
        /// </summary>
        public string Categoryname { get; set; }

        /// <summary>
        /// Gets or sets the Moduledomain text value.
        /// </summary>
        public string Moduledomain { get; set; }

        /// <summary>
        /// Gets or sets the Defaulthipo boolean value.
        /// </summary>
        public bool Defaulthipo { get; set; }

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
    /// Represents the reference response model for IncidentCategory entity with related data and hierarchical information.
    /// </summary>
    public class IncidentCategoryReferenceResponse
    {

        /// <summary>
        /// Gets or sets the IncidentCategory identifier.
        /// </summary>
        public Int32 IncidentCategoryId { get; set; }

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
        /// Gets or sets the comma-separated names from IncidentCategory.
        /// </summary>
      public string IncidentCategoryNames { get; set; }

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
