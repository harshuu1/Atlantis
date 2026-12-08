using System;
using System.Collections.Generic;

namespace Entities.Models.OperationalSite
{
    /// <summary>
    /// Represents the data model for OperationalSite entity.
    /// </summary>
    public class OperationalSiteModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sitecode text value.
        /// </summary>
        public string Sitecode { get; set; }

        /// <summary>
        /// Gets or sets the Sitename text value.
        /// </summary>
        public string Sitename { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Sitetype text value.
        /// </summary>
        public string Sitetype { get; set; }

        /// <summary>
        /// Gets or sets the Geocoordinates text value.
        /// </summary>
        public string? Geocoordinates { get; set; }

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
    /// Represents the reference response model for OperationalSite entity with related data and hierarchical information.
    /// </summary>
    public class OperationalSiteReferenceResponse
    {

        /// <summary>
        /// Gets or sets the OperationalSite identifier.
        /// </summary>
        public Int32 OperationalSiteId { get; set; }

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
        /// Gets or sets the comma-separated names from OperationalSite.
        /// </summary>
      public string OperationalSiteNames { get; set; }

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
