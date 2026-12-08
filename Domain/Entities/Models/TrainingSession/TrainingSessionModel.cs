using System;
using System.Collections.Generic;

namespace Entities.Models.TrainingSession
{
    /// <summary>
    /// Represents the data model for TrainingSession entity.
    /// </summary>
    public class TrainingSessionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sessioncode text value.
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Gets or sets the Courseid identifier from TrainingCourse.
        /// </summary>
        public Int32 Courseid { get; set; }

        /// <summary>
        /// Gets or sets the Courseid display value from TrainingCourse.
        /// </summary>
        public string? Courseid_TrainingCourse { get; set; }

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
        /// Gets or sets the Instructorname text value.
        /// </summary>
        public string Instructorname { get; set; }

        /// <summary>
        /// Gets or sets the Sessiondate date/time value.
        /// </summary>
        public DateOnly Sessiondate { get; set; }

        /// <summary>
        /// Gets or sets the Durationhours date/time value.
        /// </summary>
        public TimeSpan Durationhours { get; set; }

        /// <summary>
        /// Gets or sets the Enrolledcount value.
        /// </summary>
        public int Enrolledcount { get; set; }

        /// <summary>
        /// Gets or sets the Costperparticipant money value.
        /// </summary>
        public decimal Costperparticipant { get; set; }

        /// <summary>
        /// Gets or sets the Totalsessioncost money value.
        /// </summary>
        public decimal? Totalsessioncost { get; set; }

        /// <summary>
        /// Gets or sets the Sessionstatus text value.
        /// </summary>
        public string Sessionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for TrainingSession entity with related data and hierarchical information.
    /// </summary>
    public class TrainingSessionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TrainingSession identifier.
        /// </summary>
        public Int32 TrainingSessionId { get; set; }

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
        /// Gets or sets the comma-separated names from TrainingSession.
        /// </summary>
      public string TrainingSessionNames { get; set; }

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
