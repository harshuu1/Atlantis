using MediatR;
using Interfaces;
using DTOs.MedicalClinicLog;
using Application.Modules.MedicalClinicLog.Queries;
using Entities.Models.MedicalClinicLog;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class GetMedicalClinicLogByIdHandler(IMedicalClinicLog context, IFieldPermission fieldPermission) : IRequestHandler<GetMedicalClinicLogByIdQuery, MedicalClinicLogModel?>
    {
        private readonly IMedicalClinicLog _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<MedicalClinicLogModel?> Handle(GetMedicalClinicLogByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _context.GetMedicalClinicLogById(request.Id);
            await _fieldPermission.MaskHiddenFieldsAsync(item, "MedicalClinicLog");
            return item;
        }
    }
}
