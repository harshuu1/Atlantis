using Application.AuditResolver;
using AutoMapper;
using Entities.Models.TrainingParticipant;

namespace Mappings.TrainingParticipant
{
    public class TrainingParticipantProfile : Profile
    {
        public TrainingParticipantProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.TrainingParticipant.CardView.TrainingParticipantCardViewProfileDTO, TrainingParticipantModel>()
                .AfterMap<AuditResolver<DTOs.TrainingParticipant.CardView.TrainingParticipantCardViewProfileDTO, TrainingParticipantModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<TrainingParticipantModel, DTOs.TrainingParticipant.List.TrainingParticipantListProfileDTO>();

            #endregion
        }
    }
}
