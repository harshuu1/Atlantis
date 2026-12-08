using System;
using System.Collections.Generic;

namespace Entities.Models.HseIncident
{
    /// <summary>
    /// Represents the data model for HseIncident entity.
    /// </summary>
    public class HseIncidentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Eventnumber text value.
        /// </summary>
        public string Eventnumber { get; set; }

        /// <summary>
        /// Gets or sets the Eventdate date/time value.
        /// </summary>
        public DateTime Eventdate { get; set; }

        /// <summary>
        /// Gets or sets the Summarytitle text value.
        /// </summary>
        public string Summarytitle { get; set; }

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
        /// Gets or sets the Worklocationid identifier from WorkLocation.
        /// </summary>
        public Int32 Worklocationid { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid display value from WorkLocation.
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Gets or sets the Incidentcategoryid identifier from IncidentCategory.
        /// </summary>
        public Int32 Incidentcategoryid { get; set; }

        /// <summary>
        /// Gets or sets the Incidentcategoryid display value from IncidentCategory.
        /// </summary>
        public string? Incidentcategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Gets or sets the Reportedbyempid identifier from Employee.
        /// </summary>
        public Int32 Reportedbyempid { get; set; }

        /// <summary>
        /// Gets or sets the Reportedbyempid display value from Employee.
        /// </summary>
        public string? Reportedbyempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Incidentdescription rich text content / color value.
        /// </summary>
        public string? Incidentdescription { get; set; }

        /// <summary>
        /// Gets or sets the Immediateactions text value.
        /// </summary>
        public string Immediateactions { get; set; }

        /// <summary>
        /// Gets or sets the Severitylevel value.
        /// </summary>
        public int Severitylevel { get; set; }

        /// <summary>
        /// Gets or sets the Likelihoodlevel value.
        /// </summary>
        public int Likelihoodlevel { get; set; }

        /// <summary>
        /// Gets or sets the Calculatedriskscore value.
        /// </summary>
        public int? Calculatedriskscore { get; set; }

        /// <summary>
        /// Gets or sets the Ishighpotential boolean value.
        /// </summary>
        public bool Ishighpotential { get; set; }

        /// <summary>
        /// Gets or sets the Medicallogrequired boolean value.
        /// </summary>
        public bool Medicallogrequired { get; set; }

        /// <summary>
        /// Gets or sets the Incidentstatus text value.
        /// </summary>
        public string Incidentstatus { get; set; }

        /// <summary>
        /// Gets or sets the ReporterSignature signature as byte array.
        /// </summary>
        public byte[]? ReporterSignature { get; set; }

        private string? _ReporterSignatureBase64;
        /// <summary>
        /// Gets or sets the ReporterSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? ReporterSignatureBase64
        {
            get => !string.IsNullOrEmpty(_ReporterSignatureBase64) ? _ReporterSignatureBase64 : (ReporterSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(ReporterSignature)}" : null);
            set => _ReporterSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HseIncident entity with related data and hierarchical information.
    /// </summary>
    public class HseIncidentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HseIncident identifier.
        /// </summary>
        public Int32 HseIncidentId { get; set; }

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
        /// Gets or sets the comma-separated names from HseIncident.
        /// </summary>
      public string HseIncidentNames { get; set; }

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
