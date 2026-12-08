using System;
using System.Collections.Generic;

namespace Entities.Models.ComplianceTemplate
{
    /// <summary>
    /// Represents the data model for ComplianceTemplate entity.
    /// </summary>
    public class ComplianceTemplateModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Templatecode text value.
        /// </summary>
        public string Templatecode { get; set; }

        /// <summary>
        /// Gets or sets the Templatetitle text value.
        /// </summary>
        public string Templatetitle { get; set; }

        /// <summary>
        /// Gets or sets the Templatedomain text value.
        /// </summary>
        public string Templatedomain { get; set; }

        /// <summary>
        /// Gets or sets the Passthresholdpct decimal value.
        /// </summary>
        public decimal Passthresholdpct { get; set; }

        /// <summary>
        /// Gets or sets the Totalweightpoints value.
        /// </summary>
        public int Totalweightpoints { get; set; }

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
    /// Represents the reference response model for ComplianceTemplate entity with related data and hierarchical information.
    /// </summary>
    public class ComplianceTemplateReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ComplianceTemplate identifier.
        /// </summary>
        public Int32 ComplianceTemplateId { get; set; }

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
        /// Gets or sets the comma-separated names from ComplianceTemplate.
        /// </summary>
      public string ComplianceTemplateNames { get; set; }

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
