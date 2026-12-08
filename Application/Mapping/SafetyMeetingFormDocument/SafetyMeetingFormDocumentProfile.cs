using AutoMapper;
using Application.AuditResolver;
using DTOs.SafetyMeetingFormDocument;
using Entities.Models.SafetyMeeting;

namespace Mappings.SafetyMeetingFormDocument
{
    public class SafetyMeetingFormDocumentProfile : Profile
    {
        public SafetyMeetingFormDocumentProfile()
        {

             #region POST & PUT Dto Mapping
             CreateMap<SafetyMeetingFormDocumentDTO, SafetyMeetingFormDocumentModel>()
                .AfterMap<AuditResolver<SafetyMeetingFormDocumentDTO, SafetyMeetingFormDocumentModel>>();

             #endregion
        }
    }
}
