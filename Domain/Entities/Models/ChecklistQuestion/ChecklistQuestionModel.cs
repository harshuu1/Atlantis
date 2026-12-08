using System;
using System.Collections.Generic;

namespace Entities.Models.ChecklistQuestion
{
    /// <summary>
    /// Represents the data model for ChecklistQuestion entity.
    /// </summary>
    public class ChecklistQuestionModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Questionorder value.
        /// </summary>
        public int Questionorder { get; set; }

        /// <summary>
        /// Gets or sets the Sectiontitle text value.
        /// </summary>
        public string Sectiontitle { get; set; }

        /// <summary>
        /// Gets or sets the Questionprompt text value.
        /// </summary>
        public string Questionprompt { get; set; }

        /// <summary>
        /// Gets or sets the Responsetype text value.
        /// </summary>
        public string Responsetype { get; set; }

        /// <summary>
        /// Gets or sets the Weightscore value.
        /// </summary>
        public int Weightscore { get; set; }

        /// <summary>
        /// Gets or sets the Mandatoryevidence boolean value.
        /// </summary>
        public bool Mandatoryevidence { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to ComplianceTemplate.
        /// </summary>
        public Int32 ComplianceTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for ChecklistQuestion entity with related data and hierarchical information.
    /// </summary>
    public class ChecklistQuestionReferenceResponse
    {

        /// <summary>
        /// Gets or sets the ChecklistQuestion identifier.
        /// </summary>
        public Int32 ChecklistQuestionId { get; set; }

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
        /// Gets or sets the comma-separated names from ChecklistQuestion.
        /// </summary>
      public string ChecklistQuestionNames { get; set; }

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
