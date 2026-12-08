using System;
using System.Collections.Generic;

namespace Entities.Models.ContractorFirm
{
    /// <summary>
    /// Represents the data model for ContractorFirm entity.
    /// </summary>
    public class ContractorFirmModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Contractorcode text value.
        /// </summary>
        public string Contractorcode { get; set; }

        /// <summary>
        /// Gets or sets the Contractorname text value.
        /// </summary>
        public string Contractorname { get; set; }

        /// <summary>
        /// Gets or sets the Servicescope text value.
        /// </summary>
        public string Servicescope { get; set; }

        /// <summary>
        /// Gets or sets the Contactemail text value.
        /// </summary>
        public string Contactemail { get; set; }

        /// <summary>
        /// Gets or sets the Phoneno text value.
        /// </summary>
        public string? Phoneno { get; set; }

        /// <summary>
        /// Gets or sets the Safetyrating rating value.
        /// </summary>
        public int? Safetyrating { get; set; }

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
    /// Represents the reference response model for ContractorFirm entity with related data and hierarchical information.
    /// </summary>
    public class ContractorFirmReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ContractorFirm identifier.
        /// </summary>
        public Int32 ContractorFirmId { get; set; }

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
        /// Gets or sets the comma-separated names from ContractorFirm.
        /// </summary>
      public string ContractorFirmNames { get; set; }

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
