using System;
using System.Collections.Generic;

namespace Entities.Models.SystemNotification
{
    /// <summary>
    /// Represents the data model for SystemNotification entity.
    /// </summary>
    public class SystemNotificationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Noticecode text value.
        /// </summary>
        public string Noticecode { get; set; }

        /// <summary>
        /// Gets or sets the Noticetitle text value.
        /// </summary>
        public string Noticetitle { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Targetsites values from OperationalSite.
        /// </summary>
        public string? Targetsites_OperationalSite { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Targetsites from OperationalSite.
        /// </summary>
        public string? Targetsites_OperationalSiteIds { get; set; }

        /// <summary>
        /// Gets or sets the Severitylevel text value.
        /// </summary>
        public string Severitylevel { get; set; }

        /// <summary>
        /// Gets or sets the Messagebody text value.
        /// </summary>
        public string Messagebody { get; set; }

        /// <summary>
        /// Gets or sets the Sentat date/time value.
        /// </summary>
        public DateTime Sentat { get; set; }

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
    /// Represents the reference response model for SystemNotification entity with related data and hierarchical information.
    /// </summary>
    public class SystemNotificationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the SystemNotification identifier.
        /// </summary>
        public Int32 SystemNotificationId { get; set; }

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
        /// Gets or sets the comma-separated names from SystemNotification.
        /// </summary>
      public string SystemNotificationNames { get; set; }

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
