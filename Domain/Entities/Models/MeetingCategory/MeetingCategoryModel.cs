using System;
using System.Collections.Generic;

namespace Entities.Models.MeetingCategory
{
    /// <summary>
    /// Represents the data model for MeetingCategory entity.
    /// </summary>
    public class MeetingCategoryModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Meetingtypecode text value.
        /// </summary>
        public string Meetingtypecode { get; set; }

        /// <summary>
        /// Gets or sets the Meetingtypename text value.
        /// </summary>
        public string Meetingtypename { get; set; }

        /// <summary>
        /// Gets or sets the Cadence text value.
        /// </summary>
        public string Cadence { get; set; }

        /// <summary>
        /// Gets or sets the Ishighlevel boolean value.
        /// </summary>
        public bool Ishighlevel { get; set; }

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
    /// Represents the reference response model for MeetingCategory entity with related data and hierarchical information.
    /// </summary>
    public class MeetingCategoryReferenceResponse
    {

        /// <summary>
        /// Gets or sets the MeetingCategory identifier.
        /// </summary>
        public Int32 MeetingCategoryId { get; set; }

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
        /// Gets or sets the comma-separated names from MeetingCategory.
        /// </summary>
      public string MeetingCategoryNames { get; set; }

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
