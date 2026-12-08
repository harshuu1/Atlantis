using System;
using System.Collections.Generic;

namespace Entities.Models.RiskMatrixBand
{
    /// <summary>
    /// Represents the data model for RiskMatrixBand entity.
    /// </summary>
    public class RiskMatrixBandModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Matrixcode text value.
        /// </summary>
        public string Matrixcode { get; set; }

        /// <summary>
        /// Gets or sets the Bandname text value.
        /// </summary>
        public string Bandname { get; set; }

        /// <summary>
        /// Gets or sets the Severityvalue value.
        /// </summary>
        public int Severityvalue { get; set; }

        /// <summary>
        /// Gets or sets the Likelihoodvalue value.
        /// </summary>
        public int Likelihoodvalue { get; set; }

        /// <summary>
        /// Gets or sets the Riskscorevalue value.
        /// </summary>
        public int? Riskscorevalue { get; set; }

        /// <summary>
        /// Gets or sets the Bandcolor rich text content / color value.
        /// </summary>
        public string? Bandcolor { get; set; }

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
    /// Represents the reference response model for RiskMatrixBand entity with related data and hierarchical information.
    /// </summary>
    public class RiskMatrixBandReferenceResponse
    {

        /// <summary>
        /// Gets or sets the RiskMatrixBand identifier.
        /// </summary>
        public Int32 RiskMatrixBandId { get; set; }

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
        /// Gets or sets the comma-separated names from RiskMatrixBand.
        /// </summary>
      public string RiskMatrixBandNames { get; set; }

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
