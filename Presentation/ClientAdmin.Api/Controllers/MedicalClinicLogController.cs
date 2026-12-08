using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Entities.Models.Request;
using Entities.Models.Response;
using Entities.Models.CreationResponse;
using Entities.Models.Services;
using Entities.Models.MedicalClinicLog;
using BusinessRule.MedicalClinicLog;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.MedicalClinicLog.Queries;
using Application.Modules.MedicalClinicLog.Commands;
using DTOs.MedicalClinicLog;
using DTOs.MedicalClinicLog.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing MedicalClinicLog operations
    /// </summary>
    [Route("medicalcliniclogs")]
    [ApiController]
    public class MedicalClinicLogController(IMedicalClinicLog context, MedicalClinicLogRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IMedicalClinicLog _context = context;
        private readonly MedicalClinicLogRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all MedicalClinicLog records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllMedicalClinicLogsQuery()));
        }

        /// <summary>
        /// Gets MedicalClinicLog by ID
        /// </summary>
        /// <param name="id">The ID of the MedicalClinicLog to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMedicalClinicLogById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetMedicalClinicLogByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific medicalcliniclog by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetMedicalClinicLogReferences(Int32 id)
        {
          var references = (await _context.GetMedicalClinicLogReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered MedicalClinicLog data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetMedicalClinicLog([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMedicalClinicLogQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered MedicalClinicLogListProfile data
        /// </summary>
        [HttpPost("medicalclinicloglistprofile")]
        public async Task<IActionResult> GetMedicalClinicLogListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMedicalClinicLogListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new MedicalClinicLog
        /// </summary>
        [HttpPost("/medicalcliniclog")]
        public async Task<IActionResult> CreateMedicalClinicLog([FromBody] MedicalClinicLogModel medicalcliniclog)
        {
            return Ok(await _mediator.Send(new CreateMedicalClinicLogCommand(medicalcliniclog)));
        }

        /// <summary>
        /// Updates a MedicalClinicLog
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateMedicalClinicLog([FromBody] MedicalClinicLogModel medicalcliniclog)
        {
            return Ok(await _mediator.Send(new UpdateMedicalClinicLogCommand(medicalcliniclog)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a MedicalClinicLog by ID
        /// </summary>
        /// <param name="id">MedicalClinicLog ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteMedicalClinicLogCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates MedicalClinicLog for MedicalClinicLogForm form
        /// </summary>
        [HttpPost("/forms/medicalcliniclogform")]
        public async Task<CreationResponseModel<Int32>> CreateMedicalClinicLogForm([FromBody] MedicalClinicLogCardViewProfileDTO medicalcliniclog)
        {

            return await _mediator.Send(new CreateMedicalClinicLogFormCommand(medicalcliniclog));
        }

        /// <summary>
        /// Updates MedicalClinicLog for MedicalClinicLogForm form
        /// </summary>
        [HttpPut("/forms/medicalcliniclogform")]
        public async Task<CreationResponseModel<Int32>> UpdateMedicalClinicLogForm([FromBody] MedicalClinicLogCardViewProfileDTO medicalcliniclog)
        {

            return await _mediator.Send(new UpdateMedicalClinicLogFormCommand(medicalcliniclog));
        }

        #endregion


    }
}
