using System;
using System.Collections.Generic;

namespace Entities.Models.JourneyVehicle
{
    /// <summary>
    /// Represents the data model for JourneyVehicle entity.
    /// </summary>
    public class JourneyVehicleModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Vehiclecode text value.
        /// </summary>
        public string Vehiclecode { get; set; }

        /// <summary>
        /// Gets or sets the Registrationno text value.
        /// </summary>
        public string Registrationno { get; set; }

        /// <summary>
        /// Gets or sets the Vehicletype text value.
        /// </summary>
        public string Vehicletype { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Maxloadkg decimal value.
        /// </summary>
        public decimal Maxloadkg { get; set; }

        /// <summary>
        /// Gets or sets the Currentodometerkm value.
        /// </summary>
        public int Currentodometerkm { get; set; }

        /// <summary>
        /// Gets or sets the Isroadworthy boolean value.
        /// </summary>
        public bool Isroadworthy { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for JourneyVehicle entity with related data and hierarchical information.
    /// </summary>
    public class JourneyVehicleReferenceResponse
    {

        /// <summary>
        /// Gets or sets the JourneyVehicle identifier.
        /// </summary>
        public Int32 JourneyVehicleId { get; set; }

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
        /// Gets or sets the comma-separated names from JourneyVehicle.
        /// </summary>
      public string JourneyVehicleNames { get; set; }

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
