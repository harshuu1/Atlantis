using System;
using System.Collections.Generic;

namespace Entities.Models.HseLossDetail
{
    /// <summary>
    /// Represents the data model for HseLossDetail entity.
    /// </summary>
    public class HseLossDetailModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Losscategory text value.
        /// </summary>
        public string Losscategory { get; set; }

        /// <summary>
        /// Gets or sets the Affecteditemorperson text value.
        /// </summary>
        public string Affecteditemorperson { get; set; }

        /// <summary>
        /// Gets or sets the Injuryordamagetype text value.
        /// </summary>
        public string Injuryordamagetype { get; set; }

        /// <summary>
        /// Gets or sets the Quantitylost decimal value.
        /// </summary>
        public decimal Quantitylost { get; set; }

        /// <summary>
        /// Gets or sets the Unitcost money value.
        /// </summary>
        public decimal Unitcost { get; set; }

        /// <summary>
        /// Gets or sets the Totallosscost money value.
        /// </summary>
        public decimal? Totallosscost { get; set; }

        /// <summary>
        /// Gets or sets the Remarks text value.
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to HseIncident.
        /// </summary>
        public Int32 HseIncidentId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HseLossDetail entity with related data and hierarchical information.
    /// </summary>
    public class HseLossDetailReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HseLossDetail identifier.
        /// </summary>
        public Int32 HseLossDetailId { get; set; }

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
        /// Gets or sets the comma-separated names from HseLossDetail.
        /// </summary>
      public string HseLossDetailNames { get; set; }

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
