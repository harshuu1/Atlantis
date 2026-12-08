using DTOs;
namespace DTOs.Department.CardView
{
    public class DepartmentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Departmentcode
        /// </summary>
        public string Departmentcode { get; set; }

        /// <summary>
        /// Departmentname
        /// </summary>
        public string Departmentname { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        public string? Description { get; set; }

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
