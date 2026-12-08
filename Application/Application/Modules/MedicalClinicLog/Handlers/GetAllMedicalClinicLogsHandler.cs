using MediatR;
using Interfaces;
using Entities.Models.MedicalClinicLog;
using Application.Modules.MedicalClinicLog.Queries;

namespace Application.Modules.MedicalClinicLog.Handlers
{
    public class GetAllMedicalClinicLogsHandler(IMedicalClinicLog context, IFieldPermission fieldPermission) : IRequestHandler<GetAllMedicalClinicLogsQuery, IEnumerable<MedicalClinicLogModel>>
    {
        private readonly IMedicalClinicLog _context = context;
        private readonly IFieldPermission _fieldPermission = fieldPermission;

        public async Task<IEnumerable<MedicalClinicLogModel>> Handle(GetAllMedicalClinicLogsQuery request, CancellationToken cancellationToken)
        {
            var items = (await _context.GetAllMedicalClinicLog()).ToList();
            await _fieldPermission.MaskHiddenFieldsInListAsync(items, "MedicalClinicLog");
            return items;
        }
    }
}
