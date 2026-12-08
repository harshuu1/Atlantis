using System;
using System.Collections.Generic;

namespace Entities.Models.HseSafetyAlert
{
    /// <summary>
    /// Represents the data model for HseSafetyAlert entity.
    /// </summary>
    public class HseSafetyAlertModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Alertcode text value.
        /// </summary>
        public string Alertcode { get; set; }

        /// <summary>
        /// Gets or sets the Alertdate date/time value.
        /// </summary>
        public DateOnly Alertdate { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Alerttitle text value.
        /// </summary>
        public string Alerttitle { get; set; }

        /// <summary>
        /// Gets or sets the Targetbusinessunits values from BusinessUnit.
        /// </summary>
        public string? Targetbusinessunits_BusinessUnit { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Targetbusinessunits from BusinessUnit.
        /// </summary>
        public string? Targetbusinessunits_BusinessUnitIds { get; set; }

        /// <summary>
        /// Gets or sets the Lessonslearned rich text content / color value.
        /// </summary>
        public string? Lessonslearned { get; set; }

        /// <summary>
        /// Gets or sets the Recommendedcontrols text value.
        /// </summary>
        public string Recommendedcontrols { get; set; }

        /// <summary>
        /// Gets or sets the Ispublished boolean value.
        /// </summary>
        public bool Ispublished { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HseSafetyAlert entity with related data and hierarchical information.
    /// </summary>
    public class HseSafetyAlertReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HseSafetyAlert identifier.
        /// </summary>
        public Int32 HseSafetyAlertId { get; set; }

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
        /// Gets or sets the comma-separated names from HseSafetyAlert.
        /// </summary>
      public string HseSafetyAlertNames { get; set; }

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
