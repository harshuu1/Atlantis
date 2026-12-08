using System;
using System.Collections.Generic;

namespace Entities.Models.OperationalMetricsSheet
{
    /// <summary>
    /// Represents the data model for OperationalMetricsSheet entity.
    /// </summary>
    public class OperationalMetricsSheetModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Sheetcode text value.
        /// </summary>
        public string Sheetcode { get; set; }

        /// <summary>
        /// Gets or sets the Reportingperiod date/time value.
        /// </summary>
        public DateOnly Reportingperiod { get; set; }

        /// <summary>
        /// Gets or sets the Sheetgranularity text value.
        /// </summary>
        public string Sheetgranularity { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Headcount value.
        /// </summary>
        public int Headcount { get; set; }

        /// <summary>
        /// Gets or sets the Manhoursworked decimal value.
        /// </summary>
        public decimal Manhoursworked { get; set; }

        /// <summary>
        /// Gets or sets the Kilometersdriven decimal value.
        /// </summary>
        public decimal Kilometersdriven { get; set; }

        /// <summary>
        /// Gets or sets the Recordablecases value.
        /// </summary>
        public int Recordablecases { get; set; }

        /// <summary>
        /// Gets or sets the Losttimecases value.
        /// </summary>
        public int Losttimecases { get; set; }

        /// <summary>
        /// Gets or sets the Calculatedltifr decimal value.
        /// </summary>
        public decimal? Calculatedltifr { get; set; }

        /// <summary>
        /// Gets or sets the Calculatedtrcf decimal value.
        /// </summary>
        public decimal? Calculatedtrcf { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for OperationalMetricsSheet entity with related data and hierarchical information.
    /// </summary>
    public class OperationalMetricsSheetReferenceResponse
    {

        /// <summary>
        /// Gets or sets the OperationalMetricsSheet identifier.
        /// </summary>
        public Int32 OperationalMetricsSheetId { get; set; }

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
        /// Gets or sets the comma-separated names from OperationalMetricsSheet.
        /// </summary>
      public string OperationalMetricsSheetNames { get; set; }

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
