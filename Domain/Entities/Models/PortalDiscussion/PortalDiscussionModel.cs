using System;
using System.Collections.Generic;

namespace Entities.Models.PortalDiscussion
{
    /// <summary>
    /// Represents the data model for PortalDiscussion entity.
    /// </summary>
    public class PortalDiscussionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Topiccode text value.
        /// </summary>
        public string Topiccode { get; set; }

        /// <summary>
        /// Gets or sets the Topictitle text value.
        /// </summary>
        public string Topictitle { get; set; }

        /// <summary>
        /// Gets or sets the Posttype text value.
        /// </summary>
        public string Posttype { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Authorempid identifier from Employee.
        /// </summary>
        public Int32 Authorempid { get; set; }

        /// <summary>
        /// Gets or sets the Authorempid display value from Employee.
        /// </summary>
        public string? Authorempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Bodycontent rich text content / color value.
        /// </summary>
        public string? Bodycontent { get; set; }

        /// <summary>
        /// Gets or sets the Posteddate date/time value.
        /// </summary>
        public DateTime Posteddate { get; set; }

        /// <summary>
        /// Gets or sets the Ispinned boolean value.
        /// </summary>
        public bool Ispinned { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PortalDiscussion entity with related data and hierarchical information.
    /// </summary>
    public class PortalDiscussionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PortalDiscussion identifier.
        /// </summary>
        public Int32 PortalDiscussionId { get; set; }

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
        /// Gets or sets the comma-separated names from PortalDiscussion.
        /// </summary>
      public string PortalDiscussionNames { get; set; }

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
