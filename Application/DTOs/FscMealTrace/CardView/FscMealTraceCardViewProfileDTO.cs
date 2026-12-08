using DTOs;
namespace DTOs.FscMealTrace.CardView
{
    public class FscMealTraceCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Mealschedule
        /// </summary>
        public string Mealschedule { get; set; }

        /// <summary>
        /// Mealdatetime
        /// </summary>
        public DateTime Mealdatetime { get; set; }

        /// <summary>
        /// Outletname
        /// </summary>
        public string Outletname { get; set; }

        /// <summary>
        /// Mealdetails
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
}
