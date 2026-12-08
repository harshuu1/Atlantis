using System;
using System.Collections.Generic;

namespace Entities.Models.HseInvestigation
{
    /// <summary>
    /// Represents the data model for HseInvestigation entity.
    /// </summary>
    public class HseInvestigationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Investigationno text value.
        /// </summary>
        public string Investigationno { get; set; }

        /// <summary>
        /// Gets or sets the Hseincidentid identifier from HseIncident.
        /// </summary>
        public Int32 Hseincidentid { get; set; }

        /// <summary>
        /// Gets or sets the Hseincidentid display value from HseIncident.
        /// </summary>
        public string? Hseincidentid_HseIncident { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Teamleadempid identifier from Employee.
        /// </summary>
        public Int32 Teamleadempid { get; set; }

        /// <summary>
        /// Gets or sets the Teamleadempid display value from Employee.
        /// </summary>
        public string? Teamleadempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Lifesavingrulebreach boolean value.
        /// </summary>
        public bool Lifesavingrulebreach { get; set; }

        /// <summary>
        /// Gets or sets the Probabilityrating value.
        /// </summary>
        public int Probabilityrating { get; set; }

        /// <summary>
        /// Gets or sets the Potentialseverity value.
        /// </summary>
        public int Potentialseverity { get; set; }

        /// <summary>
        /// Gets or sets the Investigationriskscore value.
        /// </summary>
        public int? Investigationriskscore { get; set; }

        /// <summary>
        /// Gets or sets the Rootcausefactors values from RootCauseFactor.
        /// </summary>
        public string? Rootcausefactors_RootCauseFactor { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Rootcausefactors from RootCauseFactor.
        /// </summary>
        public string? Rootcausefactors_RootCauseFactorIds { get; set; }

        /// <summary>
        /// Gets or sets the Rootcausenarrative rich text content / color value.
        /// </summary>
        public string? Rootcausenarrative { get; set; }

        /// <summary>
        /// Gets or sets the Caparecommendations text value.
        /// </summary>
        public string Caparecommendations { get; set; }

        /// <summary>
        /// Gets or sets the Investigationstatus text value.
        /// </summary>
        public string Investigationstatus { get; set; }

        /// <summary>
        /// Gets or sets the LeadSignOff signature as byte array.
        /// </summary>
        public byte[]? LeadSignOff { get; set; }

        private string? _LeadSignOffBase64;
        /// <summary>
        /// Gets or sets the LeadSignOff signature as Base64 encoded string for display.
        /// </summary>
        public string? LeadSignOffBase64
        {
            get => !string.IsNullOrEmpty(_LeadSignOffBase64) ? _LeadSignOffBase64 : (LeadSignOff != null ? $"data:image/png;base64,{Convert.ToBase64String(LeadSignOff)}" : null);
            set => _LeadSignOffBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HseInvestigation entity with related data and hierarchical information.
    /// </summary>
    public class HseInvestigationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HseInvestigation identifier.
        /// </summary>
        public Int32 HseInvestigationId { get; set; }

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
        /// Gets or sets the comma-separated names from HseInvestigation.
        /// </summary>
      public string HseInvestigationNames { get; set; }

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
