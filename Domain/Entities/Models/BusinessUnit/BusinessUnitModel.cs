using System;
using System.Collections.Generic;

namespace Entities.Models.BusinessUnit
{
    /// <summary>
    /// Represents the data model for BusinessUnit entity.
    /// </summary>
    public class BusinessUnitModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Bucode text value.
        /// </summary>
        public string Bucode { get; set; }

        /// <summary>
        /// Gets or sets the Buname text value.
        /// </summary>
        public string Buname { get; set; }

        /// <summary>
        /// Gets or sets the Companyid identifier from CompanyEntity.
        /// </summary>
        public Int32 Companyid { get; set; }

        /// <summary>
        /// Gets or sets the Companyid display value from CompanyEntity.
        /// </summary>
        public string? Companyid_CompanyEntity { get; set; }

        /// <summary>
        /// Gets or sets the Regionname text value.
        /// </summary>
        public string Regionname { get; set; }

        /// <summary>
        /// Gets or sets the Countryname text value.
        /// </summary>
        public string Countryname { get; set; }

        /// <summary>
        /// Gets or sets the Manageremail text value.
        /// </summary>
        public string? Manageremail { get; set; }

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
    /// Represents the reference response model for BusinessUnit entity with related data and hierarchical information.
    /// </summary>
    public class BusinessUnitReferenceResponse
    {

        /// <summary>
        /// Gets or sets the BusinessUnit identifier.
        /// </summary>
        public Int32 BusinessUnitId { get; set; }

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
        /// Gets or sets the comma-separated names from BusinessUnit.
        /// </summary>
      public string BusinessUnitNames { get; set; }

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
