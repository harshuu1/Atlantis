using System;
using System.Collections.Generic;

namespace Entities.Models.FoodSafetyIncident
{
    /// <summary>
    /// Represents the data model for FoodSafetyIncident entity.
    /// </summary>
    public class FoodSafetyIncidentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Fscnumber text value.
        /// </summary>
        public string Fscnumber { get; set; }

        /// <summary>
        /// Gets or sets the Reportdate date/time value.
        /// </summary>
        public DateTime Reportdate { get; set; }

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
        /// Gets or sets the Patientname text value.
        /// </summary>
        public string Patientname { get; set; }

        /// <summary>
        /// Gets or sets the Patientcategory text value.
        /// </summary>
        public string Patientcategory { get; set; }

        /// <summary>
        /// Gets or sets the Roomnumber text value.
        /// </summary>
        public string? Roomnumber { get; set; }

        /// <summary>
        /// Gets or sets the Symptomssummary text value.
        /// </summary>
        public string Symptomssummary { get; set; }

        /// <summary>
        /// Gets or sets the Allergiesnotes text value.
        /// </summary>
        public string? Allergiesnotes { get; set; }

        /// <summary>
        /// Gets or sets the Medicdiagnosis text value.
        /// </summary>
        public string Medicdiagnosis { get; set; }

        /// <summary>
        /// Gets or sets the Fscstatus text value.
        /// </summary>
        public string Fscstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FoodSafetyIncident entity with related data and hierarchical information.
    /// </summary>
    public class FoodSafetyIncidentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FoodSafetyIncident identifier.
        /// </summary>
        public Int32 FoodSafetyIncidentId { get; set; }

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
        /// Gets or sets the comma-separated names from FoodSafetyIncident.
        /// </summary>
      public string FoodSafetyIncidentNames { get; set; }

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
