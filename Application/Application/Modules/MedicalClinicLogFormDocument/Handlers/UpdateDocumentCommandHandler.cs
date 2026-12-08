using System.ComponentModel.DataAnnotations;
using AutoMapper;
using Entities.Models.MedicalClinicLog;
using Interfaces;
using MediatR;
using Services;
using static Application.Modules.MedicalClinicLogFormDocument.Commands.MedicalClinicLogFormDocumentCommands;
using System.IO;

namespace Application.Modules.MedicalClinicLogFormDocument.Handlers
{
    public class UpdateDocumentHandler(IMedicalClinicLogFormDocument repository, FileService fileService, IMapper mapper) : IRequestHandler<UpdateDocumentCommand, bool>
    {
        private readonly IMedicalClinicLogFormDocument _repository = repository;
        private readonly FileService _fileService = fileService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetById(request.Document.Id);
            if (existing == null)
                throw new ValidationException("Document not found.");

            var model = _mapper.Map<MedicalClinicLogFormDocumentModel>(existing);
            model.Name = request.Document.Name;
            model.Description = request.Document.Description;

            if (request.Document.File != null && request.Document.File.Length > 0)
            {
                _fileService.DeleteFile("Documents", model.FileName);

                var uploadResult = await _fileService.UploadFile(
                    request.Document.File,
                    "Documents",
                    new[] { ".pdf", ".doc", ".docx", ".png", ".jpg" }
                );

                model.FileName = uploadResult.FileName;
                model.FilePath = uploadResult.FullPath;
            }

            return await _repository.Update(model);
        }
    }
}
