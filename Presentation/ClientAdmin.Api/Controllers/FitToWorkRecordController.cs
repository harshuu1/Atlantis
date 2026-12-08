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
using Entities.Models.FitToWorkRecord;
using BusinessRule.FitToWorkRecord;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FitToWorkRecord.Queries;
using Application.Modules.FitToWorkRecord.Commands;
using DTOs.FitToWorkRecord;
using DTOs.FitToWorkRecord.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FitToWorkRecord operations
    /// </summary>
    [Route("fittoworkrecords")]
    [ApiController]
    public class FitToWorkRecordController(IFitToWorkRecord context, FitToWorkRecordRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFitToWorkRecord _context = context;
        private readonly FitToWorkRecordRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FitToWorkRecord records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFitToWorkRecordsQuery()));
        }

        /// <summary>
        /// Gets FitToWorkRecord by ID
        /// </summary>
        /// <param name="id">The ID of the FitToWorkRecord to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFitToWorkRecordById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFitToWorkRecordByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific fittoworkrecord by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFitToWorkRecordReferences(Int32 id)
        {
          var references = (await _context.GetFitToWorkRecordReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FitToWorkRecord data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFitToWorkRecord([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFitToWorkRecordQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FitToWorkRecordListProfile data
        /// </summary>
        [HttpPost("fittoworkrecordlistprofile")]
        public async Task<IActionResult> GetFitToWorkRecordListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFitToWorkRecordListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FitToWorkRecord
        /// </summary>
        [HttpPost("/fittoworkrecord")]
        public async Task<IActionResult> CreateFitToWorkRecord([FromBody] FitToWorkRecordModel fittoworkrecord)
        {
            return Ok(await _mediator.Send(new CreateFitToWorkRecordCommand(fittoworkrecord)));
        }

        /// <summary>
        /// Updates a FitToWorkRecord
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFitToWorkRecord([FromBody] FitToWorkRecordModel fittoworkrecord)
        {
            return Ok(await _mediator.Send(new UpdateFitToWorkRecordCommand(fittoworkrecord)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FitToWorkRecord by ID
        /// </summary>
        /// <param name="id">FitToWorkRecord ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFitToWorkRecordCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FitToWorkRecord for FitToWorkRecordForm form
        /// </summary>
        [HttpPost("/forms/fittoworkrecordform")]
        public async Task<CreationResponseModel<Int32>> CreateFitToWorkRecordForm([FromBody] FitToWorkRecordCardViewProfileDTO fittoworkrecord)
        {

            return await _mediator.Send(new CreateFitToWorkRecordFormCommand(fittoworkrecord));
        }

        /// <summary>
        /// Updates FitToWorkRecord for FitToWorkRecordForm form
        /// </summary>
        [HttpPut("/forms/fittoworkrecordform")]
        public async Task<CreationResponseModel<Int32>> UpdateFitToWorkRecordForm([FromBody] FitToWorkRecordCardViewProfileDTO fittoworkrecord)
        {

            return await _mediator.Send(new UpdateFitToWorkRecordFormCommand(fittoworkrecord));
        }

        #endregion


    }
}
