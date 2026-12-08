using System;
using System.Collections.Generic;

namespace Entities.Models.MeetingMinuteItem
{
    /// <summary>
    /// Represents the data model for MeetingMinuteItem entity.
    /// </summary>
    public class MeetingMinuteItemModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Itemorder value.
        /// </summary>
        public int Itemorder { get; set; }

        /// <summary>
        /// Gets or sets the Discussiontopic text value.
        /// </summary>
        public string Discussiontopic { get; set; }

        /// <summary>
        /// Gets or sets the Decisionsummary text value.
        /// </summary>
        public string Decisionsummary { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid identifier from Employee.
        /// </summary>
        public Int32 Ownerempid { get; set; }

        /// <summary>
        /// Gets or sets the Ownerempid display value from Employee.
        /// </summary>
        public string? Ownerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Targetdate date/time value.
        /// </summary>
        public DateOnly Targetdate { get; set; }

        /// <summary>
        /// Gets or sets the Actioncreated boolean value.
        /// </summary>
        public bool Actioncreated { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to SafetyMeeting.
        /// </summary>
        public Int32 SafetyMeetingId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for MeetingMinuteItem entity with related data and hierarchical information.
    /// </summary>
    public class MeetingMinuteItemReferenceResponse
    {

        /// <summary>
        /// Gets or sets the MeetingMinuteItem identifier.
        /// </summary>
        public Int32 MeetingMinuteItemId { get; set; }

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
        /// Gets or sets the comma-separated names from MeetingMinuteItem.
        /// </summary>
      public string MeetingMinuteItemNames { get; set; }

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
