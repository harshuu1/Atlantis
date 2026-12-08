using System;
using System.Collections.Generic;

namespace Entities.Models.AuthorityDelegation
{
    /// <summary>
    /// Represents the data model for AuthorityDelegation entity.
    /// </summary>
    public class AuthorityDelegationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Delegationcode text value.
        /// </summary>
        public string Delegationcode { get; set; }

        /// <summary>
        /// Gets or sets the Fromempid identifier from Employee.
        /// </summary>
        public Int32 Fromempid { get; set; }

        /// <summary>
        /// Gets or sets the Fromempid display value from Employee.
        /// </summary>
        public string? Fromempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Toempid identifier from Employee.
        /// </summary>
        public Int32 Toempid { get; set; }

        /// <summary>
        /// Gets or sets the Toempid display value from Employee.
        /// </summary>
        public string? Toempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Modulescope text value.
        /// </summary>
        public string Modulescope { get; set; }

        /// <summary>
        /// Gets or sets the Validfrom date/time value.
        /// </summary>
        public DateOnly Validfrom { get; set; }

        /// <summary>
        /// Gets or sets the Validto date/time value.
        /// </summary>
        public DateOnly Validto { get; set; }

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
    /// Represents the reference response model for AuthorityDelegation entity with related data and hierarchical information.
    /// </summary>
    public class AuthorityDelegationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the AuthorityDelegation identifier.
        /// </summary>
        public Int32 AuthorityDelegationId { get; set; }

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
        /// Gets or sets the comma-separated names from AuthorityDelegation.
        /// </summary>
      public string AuthorityDelegationNames { get; set; }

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
