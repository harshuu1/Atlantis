using System;
using System.Collections.Generic;

namespace Entities.Models.MedicalClinicLog
{
    /// <summary>
    /// Represents the data model for MedicalClinicLog entity.
    /// </summary>
    public class MedicalClinicLogModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Lognumber text value.
        /// </summary>
        public string Lognumber { get; set; }

        /// <summary>
        /// Gets or sets the Visitdate date/time value.
        /// </summary>
        public DateTime Visitdate { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Patientempid identifier from Employee.
        /// </summary>
        public Int32 Patientempid { get; set; }

        /// <summary>
        /// Gets or sets the Patientempid display value from Employee.
        /// </summary>
        public string? Patientempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Relatedincidentid identifier from HseIncident.
        /// </summary>
        public Int32? Relatedincidentid { get; set; }

        /// <summary>
        /// Gets or sets the Relatedincidentid display value from HseIncident.
        /// </summary>
        public string? Relatedincidentid_HseIncident { get; set; }

        /// <summary>
        /// Gets or sets the Visitcategory text value.
        /// </summary>
        public string Visitcategory { get; set; }

        /// <summary>
        /// Gets or sets the Diagnosisnotes text value.
        /// </summary>
        public string Diagnosisnotes { get; set; }

        /// <summary>
        /// Gets or sets the Treatmentgiven text value.
        /// </summary>
        public string Treatmentgiven { get; set; }

        /// <summary>
        /// Gets or sets the Dayslost value.
        /// </summary>
        public int Dayslost { get; set; }

        /// <summary>
        /// Gets or sets the Fitforduty boolean value.
        /// </summary>
        public bool Fitforduty { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for MedicalClinicLog entity with related data and hierarchical information.
    /// </summary>
    public class MedicalClinicLogReferenceResponse
    {

        /// <summary>
        /// Gets or sets the MedicalClinicLog identifier.
        /// </summary>
        public Int32 MedicalClinicLogId { get; set; }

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
        /// Gets or sets the comma-separated names from MedicalClinicLog.
        /// </summary>
      public string MedicalClinicLogNames { get; set; }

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
