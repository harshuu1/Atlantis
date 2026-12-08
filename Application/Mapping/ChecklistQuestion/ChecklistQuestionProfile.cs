using Application.AuditResolver;
using AutoMapper;
using Entities.Models.ChecklistQuestion;

namespace Mappings.ChecklistQuestion
{
    public class ChecklistQuestionProfile : Profile
    {
        public ChecklistQuestionProfile()
        {
            #region POST & PUT (CardView DTOs)

            CreateMap<DTOs.ChecklistQuestion.CardView.ChecklistQuestionCardViewProfileDTO, ChecklistQuestionModel>()
                .AfterMap<AuditResolver<DTOs.ChecklistQuestion.CardView.ChecklistQuestionCardViewProfileDTO, ChecklistQuestionModel>>();

            #endregion

            #region GET (List DTOs)

            CreateMap<ChecklistQuestionModel, DTOs.ChecklistQuestion.List.ChecklistQuestionListProfileDTO>();

            #endregion
        }
    }
}
