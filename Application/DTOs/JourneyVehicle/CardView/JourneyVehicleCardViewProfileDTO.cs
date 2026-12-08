using DTOs;
namespace DTOs.JourneyVehicle.CardView
{
    public class JourneyVehicleCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Vehiclecode
        /// </summary>
        public string Vehiclecode { get; set; }

        /// <summary>
        /// Registrationno
        /// </summary>
        public string Registrationno { get; set; }

        /// <summary>
        /// Vehicletype
        /// </summary>
        public string Vehicletype { get; set; }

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
        /// Maxloadkg
        /// </summary>
        public decimal Maxloadkg { get; set; }

        /// <summary>
        /// Currentodometerkm
        /// </summary>
        public int Currentodometerkm { get; set; }

        /// <summary>
        /// Isroadworthy
        /// </summary>
        public bool? Isroadworthy { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
