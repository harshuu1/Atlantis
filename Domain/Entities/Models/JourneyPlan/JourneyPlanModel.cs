using System;
using System.Collections.Generic;

namespace Entities.Models.JourneyPlan
{
    /// <summary>
    /// Represents the data model for JourneyPlan entity.
    /// </summary>
    public class JourneyPlanModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Journeynumber text value.
        /// </summary>
        public string Journeynumber { get; set; }

        /// <summary>
        /// Gets or sets the Trippassbarcode barcode value.
        /// </summary>
        public string? Trippassbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Vehicleid identifier from JourneyVehicle.
        /// </summary>
        public Int32 Vehicleid { get; set; }

        /// <summary>
        /// Gets or sets the Vehicleid display value from JourneyVehicle.
        /// </summary>
        public string? Vehicleid_JourneyVehicle { get; set; }

        /// <summary>
        /// Gets or sets the Primarydriverempid identifier from Employee.
        /// </summary>
        public Int32 Primarydriverempid { get; set; }

        /// <summary>
        /// Gets or sets the Primarydriverempid display value from Employee.
        /// </summary>
        public string? Primarydriverempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Destinationmanagerempid identifier from Employee.
        /// </summary>
        public Int32 Destinationmanagerempid { get; set; }

        /// <summary>
        /// Gets or sets the Destinationmanagerempid display value from Employee.
        /// </summary>
        public string? Destinationmanagerempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Departurepoint text value.
        /// </summary>
        public string Departurepoint { get; set; }

        /// <summary>
        /// Gets or sets the Destinationpoint text value.
        /// </summary>
        public string Destinationpoint { get; set; }

        /// <summary>
        /// Gets or sets the Departuretime date/time value.
        /// </summary>
        public DateTime Departuretime { get; set; }

        /// <summary>
        /// Gets or sets the Plannedarrivaltime date/time value.
        /// </summary>
        public DateTime Plannedarrivaltime { get; set; }

        /// <summary>
        /// Gets or sets the Actualarrivaltime date/time value.
        /// </summary>
        public DateTime? Actualarrivaltime { get; set; }

        /// <summary>
        /// Gets or sets the Estimateddistancekm decimal value.
        /// </summary>
        public decimal Estimateddistancekm { get; set; }

        /// <summary>
        /// Gets or sets the Nightdrivingapproved boolean value.
        /// </summary>
        public bool Nightdrivingapproved { get; set; }

        /// <summary>
        /// Gets or sets the Pretripcheckpassed boolean value.
        /// </summary>
        public bool Pretripcheckpassed { get; set; }

        /// <summary>
        /// Gets or sets the Journeystatus text value.
        /// </summary>
        public string Journeystatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for JourneyPlan entity with related data and hierarchical information.
    /// </summary>
    public class JourneyPlanReferenceResponse
    {

        /// <summary>
        /// Gets or sets the JourneyPlan identifier.
        /// </summary>
        public Int32 JourneyPlanId { get; set; }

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
        /// Gets or sets the comma-separated names from JourneyPlan.
        /// </summary>
      public string JourneyPlanNames { get; set; }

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
