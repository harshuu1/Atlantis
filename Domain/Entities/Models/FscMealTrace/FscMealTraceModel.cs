using System;
using System.Collections.Generic;

namespace Entities.Models.FscMealTrace
{
    /// <summary>
    /// Represents the data model for FscMealTrace entity.
    /// </summary>
    public class FscMealTraceModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Mealschedule text value.
        /// </summary>
        public string Mealschedule { get; set; }

        /// <summary>
        /// Gets or sets the Mealdatetime date/time value.
        /// </summary>
        public DateTime Mealdatetime { get; set; }

        /// <summary>
        /// Gets or sets the Outletname text value.
        /// </summary>
        public string Outletname { get; set; }

        /// <summary>
        /// Gets or sets the Mealdetails text value.
        /// </summary>
        public string Mealdetails { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to FoodSafetyIncident.
        /// </summary>
        public Int32 FoodSafetyIncidentId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for FscMealTrace entity with related data and hierarchical information.
    /// </summary>
    public class FscMealTraceReferenceResponse
    {

        /// <summary>
        /// Gets or sets the FscMealTrace identifier.
        /// </summary>
        public Int32 FscMealTraceId { get; set; }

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
        /// Gets or sets the comma-separated names from FscMealTrace.
        /// </summary>
      public string FscMealTraceNames { get; set; }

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
