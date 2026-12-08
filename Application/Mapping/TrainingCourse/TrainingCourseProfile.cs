using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TrainingCourse;

namespace Mappings.TrainingCourse
{
    public class TrainingCourseProfile : Profile
    {
        public TrainingCourseProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TrainingCourse.CardView.TrainingCourseCardViewProfileDTO, TrainingCourseModel>()
                .AfterMap<AuditResolver<DTOs.TrainingCourse.CardView.TrainingCourseCardViewProfileDTO, TrainingCourseModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TrainingCourseModel, DTOs.TrainingCourse.List.TrainingCourseListProfileDTO>();

            #endregion
        }
    }
}
