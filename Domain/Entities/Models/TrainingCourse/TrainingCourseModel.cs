using System;
using System.Collections.Generic;

namespace Entities.Models.TrainingCourse
{
    /// <summary>
    /// Represents the data model for TrainingCourse entity.
    /// </summary>
    public class TrainingCourseModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Coursecode text value.
        /// </summary>
        public string Coursecode { get; set; }

        /// <summary>
        /// Gets or sets the Coursetitle text value.
        /// </summary>
        public string Coursetitle { get; set; }

        /// <summary>
        /// Gets or sets the Coursecategory text value.
        /// </summary>
        public string Coursecategory { get; set; }

        /// <summary>
        /// Gets or sets the Institutename text value.
        /// </summary>
        public string? Institutename { get; set; }

        /// <summary>
        /// Gets or sets the Validitymonths value.
        /// </summary>
        public int Validitymonths { get; set; }

        /// <summary>
        /// Gets or sets the Standardfee money value.
        /// </summary>
        public decimal? Standardfee { get; set; }

        /// <summary>
        /// Gets or sets the Ismandatory boolean value.
        /// </summary>
        public bool Ismandatory { get; set; }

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
    /// Represents the reference response model for TrainingCourse entity with related data and hierarchical information.
    /// </summary>
    public class TrainingCourseReferenceResponse
    {

        /// <summary>
        /// Gets or sets the TrainingCourse identifier.
        /// </summary>
        public Int32 TrainingCourseId { get; set; }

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
        /// Gets or sets the comma-separated names from TrainingCourse.
        /// </summary>
      public string TrainingCourseNames { get; set; }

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
