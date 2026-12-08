using System;
using System.Collections.Generic;

namespace Entities.Models.HazardControlItem
{
    /// <summary>
    /// Represents the data model for HazardControlItem entity.
    /// </summary>
    public class HazardControlItemModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Activitystep text value.
        /// </summary>
        public string Activitystep { get; set; }

        /// <summary>
        /// Gets or sets the Hazarddescription text value.
        /// </summary>
        public string Hazarddescription { get; set; }

        /// <summary>
        /// Gets or sets the Existingcontrols text value.
        /// </summary>
        public string Existingcontrols { get; set; }

        /// <summary>
        /// Gets or sets the Proposedcontrols text value.
        /// </summary>
        public string? Proposedcontrols { get; set; }

        /// <summary>
        /// Gets or sets the Initiallikelihood value.
        /// </summary>
        public int Initiallikelihood { get; set; }

        /// <summary>
        /// Gets or sets the Initialseverity value.
        /// </summary>
        public int Initialseverity { get; set; }

        /// <summary>
        /// Gets or sets the Initialriskrating value.
        /// </summary>
        public int? Initialriskrating { get; set; }

        /// <summary>
        /// Gets or sets the Residuallikelihood value.
        /// </summary>
        public int Residuallikelihood { get; set; }

        /// <summary>
        /// Gets or sets the Residualseverity value.
        /// </summary>
        public int Residualseverity { get; set; }

        /// <summary>
        /// Gets or sets the Residualriskrating value.
        /// </summary>
        public int? Residualriskrating { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to RiskAssessment.
        /// </summary>
        public Int32 RiskAssessmentId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for HazardControlItem entity with related data and hierarchical information.
    /// </summary>
    public class HazardControlItemReferenceResponse
    {

        /// <summary>
        /// Gets or sets the HazardControlItem identifier.
        /// </summary>
        public Int32 HazardControlItemId { get; set; }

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
        /// Gets or sets the comma-separated names from HazardControlItem.
        /// </summary>
      public string HazardControlItemNames { get; set; }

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
