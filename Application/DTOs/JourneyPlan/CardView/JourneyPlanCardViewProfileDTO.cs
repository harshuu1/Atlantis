using DTOs;
namespace DTOs.JourneyPlan.CardView
{
    public class JourneyPlanCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Journeynumber
        /// </summary>
        public string Journeynumber { get; set; }

        /// <summary>
        /// Trippassbarcode
        /// </summary>
        public string? Trippassbarcode { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Vehicleid
        /// </summary>
        public Int32 Vehicleid { get; set; }

        /// <summary>
        /// Vehicleid_JourneyVehicleIds
        /// </summary>
        public string? Vehicleid_JourneyVehicleIds { get; set; }

        /// <summary>
        /// Vehicleid_JourneyVehicleIds
        /// </summary>
        public string? Vehicleid_JourneyVehicle { get; set; }

        /// <summary>
        /// Primarydriverempid
        /// </summary>
        public Int32 Primarydriverempid { get; set; }

        /// <summary>
        /// Primarydriverempid_EmployeeIds
        /// </summary>
        public string? Primarydriverempid_EmployeeIds { get; set; }

        /// <summary>
        /// Primarydriverempid_EmployeeIds
        /// </summary>
        public string? Primarydriverempid_Employee { get; set; }

        /// <summary>
        /// Destinationmanagerempid
        /// </summary>
        public Int32 Destinationmanagerempid { get; set; }

        /// <summary>
        /// Destinationmanagerempid_EmployeeIds
        /// </summary>
        public string? Destinationmanagerempid_EmployeeIds { get; set; }

        /// <summary>
        /// Destinationmanagerempid_EmployeeIds
        /// </summary>
        public string? Destinationmanagerempid_Employee { get; set; }

        /// <summary>
        /// Departurepoint
        /// </summary>
        public string Departurepoint { get; set; }

        /// <summary>
        /// Destinationpoint
        /// </summary>
        public string Destinationpoint { get; set; }

        /// <summary>
        /// Departuretime
        /// </summary>
        public DateTime Departuretime { get; set; }

        /// <summary>
        /// Plannedarrivaltime
        /// </summary>
        public DateTime Plannedarrivaltime { get; set; }

        /// <summary>
        /// Actualarrivaltime
        /// </summary>
        public DateTime? Actualarrivaltime { get; set; }

        /// <summary>
        /// Estimateddistancekm
        /// </summary>
        public decimal Estimateddistancekm { get; set; }

        /// <summary>
        /// Nightdrivingapproved
        /// </summary>
        public bool? Nightdrivingapproved { get; set; }

        /// <summary>
        /// Pretripcheckpassed
        /// </summary>
        public bool? Pretripcheckpassed { get; set; }

        /// <summary>
        /// Journeystatus
        /// </summary>
        public string Journeystatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
