using System;
using System.Collections.Generic;

namespace Entities.Models.EquipmentRegistry
{
    /// <summary>
    /// Represents the data model for EquipmentRegistry entity.
    /// </summary>
    public class EquipmentRegistryModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Equipmentcode text value.
        /// </summary>
        public string Equipmentcode { get; set; }

        /// <summary>
        /// Gets or sets the Assetbarcode barcode value.
        /// </summary>
        public string? Assetbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Equipmentname text value.
        /// </summary>
        public string Equipmentname { get; set; }

        /// <summary>
        /// Gets or sets the Categoryid identifier from EquipmentCategory.
        /// </summary>
        public Int32 Categoryid { get; set; }

        /// <summary>
        /// Gets or sets the Categoryid display value from EquipmentCategory.
        /// </summary>
        public string? Categoryid_EquipmentCategory { get; set; }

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
        /// Gets or sets the Serialnumber text value.
        /// </summary>
        public string Serialnumber { get; set; }

        /// <summary>
        /// Gets or sets the Lastinspectiondate date/time value.
        /// </summary>
        public DateOnly Lastinspectiondate { get; set; }

        /// <summary>
        /// Gets or sets the Nextduedate date/time value.
        /// </summary>
        public DateOnly Nextduedate { get; set; }

        /// <summary>
        /// Gets or sets the Compliancestatus text value.
        /// </summary>
        public string Compliancestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for EquipmentRegistry entity with related data and hierarchical information.
    /// </summary>
    public class EquipmentRegistryReferenceResponse
    {

        /// <summary>
        /// Gets or sets the EquipmentRegistry identifier.
        /// </summary>
        public Int32 EquipmentRegistryId { get; set; }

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
        /// Gets or sets the comma-separated names from EquipmentRegistry.
        /// </summary>
      public string EquipmentRegistryNames { get; set; }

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
