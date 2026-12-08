using DTOs;
namespace DTOs.PermitTypeMaster.CardView
{
    public class PermitTypeMasterCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Permitcode
        /// </summary>
        public string Permitcode { get; set; }

        /// <summary>
        /// Permittypename
        /// </summary>
        public string Permittypename { get; set; }

        /// <summary>
        /// Maxvalidityhours
        /// </summary>
        public int Maxvalidityhours { get; set; }

        /// <summary>
        /// Requiresgastest
        /// </summary>
        public bool? Requiresgastest { get; set; }

        /// <summary>
        /// Requiresisolation
        /// </summary>
        public bool? Requiresisolation { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
