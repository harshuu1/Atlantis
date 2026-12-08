using System;
using System.Collections.Generic;

namespace Entities.Models.SafeTrackObservation
{
    /// <summary>
    /// Represents the data model for SafeTrackObservation entity.
    /// </summary>
    public class SafeTrackObservationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Observationcode text value.
        /// </summary>
        public string Observationcode { get; set; }

        /// <summary>
        /// Gets or sets the Observeddate date/time value.
        /// </summary>
        public DateTime Observeddate { get; set; }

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
        /// Gets or sets the Worklocationid identifier from WorkLocation.
        /// </summary>
        public Int32 Worklocationid { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid display value from WorkLocation.
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Gets or sets the Observerempid identifier from Employee.
        /// </summary>
        public Int32 Observerempid { get; set; }

        /// <summary>
        /// Gets or sets the Observerempid display value from Employee.
        /// </summary>
        public string? Observerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Obscategoryid identifier from ObservationCategory.
        /// </summary>
        public Int32 Obscategoryid { get; set; }

        /// <summary>
        /// Gets or sets the Obscategoryid display value from ObservationCategory.
        /// </summary>
        public string? Obscategoryid_ObservationCategory { get; set; }

        /// <summary>
        /// Gets or sets the Observationtypes values from ObservationCategory.
        /// </summary>
        public string? Observationtypes_ObservationCategory { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Observationtypes from ObservationCategory.
        /// </summary>
        public string? Observationtypes_ObservationCategoryIds { get; set; }

        /// <summary>
        /// Gets or sets the Isunsafeact boolean value.
        /// </summary>
        public bool Isunsafeact { get; set; }

        /// <summary>
        /// Gets or sets the Immediateactiontaken text value.
        /// </summary>
        public string Immediateactiontaken { get; set; }

        /// <summary>
        /// Gets or sets the Observationnotes text value.
        /// </summary>
        public string? Observationnotes { get; set; }

        /// <summary>
        /// Gets or sets the Obsstatus text value.
        /// </summary>
        public string Obsstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for SafeTrackObservation entity with related data and hierarchical information.
    /// </summary>
    public class SafeTrackObservationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the SafeTrackObservation identifier.
        /// </summary>
        public Int32 SafeTrackObservationId { get; set; }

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
        /// Gets or sets the comma-separated names from SafeTrackObservation.
        /// </summary>
      public string SafeTrackObservationNames { get; set; }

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
