using System;
using System.Collections.Generic;

namespace Entities.Models.ServiceQualityEvent
{
    /// <summary>
    /// Represents the data model for ServiceQualityEvent entity.
    /// </summary>
    public class ServiceQualityEventModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sqnumber text value.
        /// </summary>
        public string Sqnumber { get; set; }

        /// <summary>
        /// Gets or sets the Eventdate date/time value.
        /// </summary>
        public DateTime Eventdate { get; set; }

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
        /// Gets or sets the Sqcategoryid identifier from IncidentCategory.
        /// </summary>
        public Int32 Sqcategoryid { get; set; }

        /// <summary>
        /// Gets or sets the Sqcategoryid display value from IncidentCategory.
        /// </summary>
        public string? Sqcategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Gets or sets the Failuretype text value.
        /// </summary>
        public string Failuretype { get; set; }

        /// <summary>
        /// Gets or sets the Nonproductivehours decimal value.
        /// </summary>
        public decimal Nonproductivehours { get; set; }

        /// <summary>
        /// Gets or sets the Hourlyrate money value.
        /// </summary>
        public decimal Hourlyrate { get; set; }

        /// <summary>
        /// Gets or sets the Estimatedimpactcost money value.
        /// </summary>
        public decimal? Estimatedimpactcost { get; set; }

        /// <summary>
        /// Gets or sets the Rootcauseid identifier from RootCauseFactor.
        /// </summary>
        public Int32? Rootcauseid { get; set; }

        /// <summary>
        /// Gets or sets the Rootcauseid display value from RootCauseFactor.
        /// </summary>
        public string? Rootcauseid_RootCauseFactor { get; set; }

        /// <summary>
        /// Gets or sets the Eventsummary rich text content / color value.
        /// </summary>
        public string? Eventsummary { get; set; }

        /// <summary>
        /// Gets or sets the Sqstatus text value.
        /// </summary>
        public string Sqstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ServiceQualityEvent entity with related data and hierarchical information.
    /// </summary>
    public class ServiceQualityEventReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ServiceQualityEvent identifier.
        /// </summary>
        public Int32 ServiceQualityEventId { get; set; }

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
        /// Gets or sets the comma-separated names from ServiceQualityEvent.
        /// </summary>
      public string ServiceQualityEventNames { get; set; }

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
