using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TrainingSession;

namespace Mappings.TrainingSession
{
    public class TrainingSessionProfile : Profile
    {
        public TrainingSessionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TrainingSession.CardView.TrainingSessionCardViewProfileDTO, TrainingSessionModel>()
                .AfterMap<AuditResolver<DTOs.TrainingSession.CardView.TrainingSessionCardViewProfileDTO, TrainingSessionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TrainingSessionModel, DTOs.TrainingSession.List.TrainingSessionListProfileDTO>();

            #endregion
        }
    }
}
