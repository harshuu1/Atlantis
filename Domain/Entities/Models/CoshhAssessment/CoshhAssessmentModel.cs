using System;
using System.Collections.Generic;

namespace Entities.Models.CoshhAssessment
{
    /// <summary>
    /// Represents the data model for CoshhAssessment entity.
    /// </summary>
    public class CoshhAssessmentModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Coshhcode text value.
        /// </summary>
        public string Coshhcode { get; set; }

        /// <summary>
        /// Gets or sets the Substancename text value.
        /// </summary>
        public string Substancename { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid identifier from WorkLocation.
        /// </summary>
        public Int32 Worklocationid { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid display value from WorkLocation.
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Gets or sets the Activityprocess text value.
        /// </summary>
        public string Activityprocess { get; set; }

        /// <summary>
        /// Gets or sets the Twa8hrlimit decimal value.
        /// </summary>
        public decimal Twa8hrlimit { get; set; }

        /// <summary>
        /// Gets or sets the Stel15minlimit decimal value.
        /// </summary>
        public decimal Stel15minlimit { get; set; }

        /// <summary>
        /// Gets or sets the Healthsurveillancereq boolean value.
        /// </summary>
        public bool Healthsurveillancereq { get; set; }

        /// <summary>
        /// Gets or sets the Firstaidprotocol rich text content / color value.
        /// </summary>
        public string? Firstaidprotocol { get; set; }

        /// <summary>
        /// Gets or sets the Spillagedisposal text value.
        /// </summary>
        public string Spillagedisposal { get; set; }

        /// <summary>
        /// Gets or sets the Riskbandid identifier from RiskMatrixBand.
        /// </summary>
        public Int32 Riskbandid { get; set; }

        /// <summary>
        /// Gets or sets the Riskbandid display value from RiskMatrixBand.
        /// </summary>
        public string? Riskbandid_RiskMatrixBand { get; set; }

        /// <summary>
        /// Gets or sets the Assessorempid identifier from Employee.
        /// </summary>
        public Int32 Assessorempid { get; set; }

        /// <summary>
        /// Gets or sets the Assessorempid display value from Employee.
        /// </summary>
        public string? Assessorempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Reviewdate date/time value.
        /// </summary>
        public DateOnly Reviewdate { get; set; }

        /// <summary>
        /// Gets or sets the Coshhstatus text value.
        /// </summary>
        public string Coshhstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for CoshhAssessment entity with related data and hierarchical information.
    /// </summary>
    public class CoshhAssessmentReferenceResponse
    {

        /// <summary>
        /// Gets or sets the CoshhAssessment identifier.
        /// </summary>
        public Int32 CoshhAssessmentId { get; set; }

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
        /// Gets or sets the comma-separated names from CoshhAssessment.
        /// </summary>
      public string CoshhAssessmentNames { get; set; }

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
