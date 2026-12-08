namespace DTOs.JourneyPlan.List
{
    public class JourneyPlanListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Journeynumber
        /// </summary>
        public string? Journeynumber { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32? Plantid { get; set; }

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
        public Int32? Vehicleid { get; set; }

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
        public Int32? Primarydriverempid { get; set; }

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
        public Int32? Destinationmanagerempid { get; set; }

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
        public string? Departurepoint { get; set; }

        /// <summary>
        /// Destinationpoint
        /// </summary>
        public string? Destinationpoint { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
