using System;
using System.Collections.Generic;

namespace Entities.Models.TrainingParticipant
{
    /// <summary>
    /// Represents the data model for TrainingParticipant entity.
    /// </summary>
    public class TrainingParticipantModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid identifier from Employee.
        /// </summary>
        public Int32 Employeeid { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid display value from Employee.
        /// </summary>
        public string? Employeeid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Attendancestatus text value.
        /// </summary>
        public string Attendancestatus { get; set; }

        /// <summary>
        /// Gets or sets the Assessmentscore decimal value.
        /// </summary>
        public decimal Assessmentscore { get; set; }

        /// <summary>
        /// Gets or sets the Passedflag boolean value.
        /// </summary>
        public bool Passedflag { get; set; }

        /// <summary>
        /// Gets or sets the Certificateissued boolean value.
        /// </summary>
        public bool Certificateissued { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to TrainingSession.
        /// </summary>
        public Int32 TrainingSessionId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for TrainingParticipant entity with related data and hierarchical information.
    /// </summary>
    public class TrainingParticipantReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TrainingParticipant identifier.
        /// </summary>
        public Int32 TrainingParticipantId { get; set; }

      /// <summary>
    /// Gets or sets the name from Employee.
     /// </summary>
    public string EmployeeName { get; set; }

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
        /// Gets or sets the comma-separated names from Employee.
        /// </summary>
      public string EmployeeNames { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from TrainingParticipant.
        /// </summary>
      public string TrainingParticipantNames { get; set; }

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
