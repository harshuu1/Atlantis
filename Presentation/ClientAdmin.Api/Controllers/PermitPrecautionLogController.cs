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
using Entities.Models.PermitPrecautionLog;
using BusinessRule.PermitPrecautionLog;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PermitPrecautionLog.Queries;
using Application.Modules.PermitPrecautionLog.Commands;
using DTOs.PermitPrecautionLog;
using DTOs.PermitPrecautionLog.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PermitPrecautionLog operations
    /// </summary>
    [Route("permitprecautionlogs")]
    [ApiController]
    public class PermitPrecautionLogController(IPermitPrecautionLog context, PermitPrecautionLogRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPermitPrecautionLog _context = context;
        private readonly PermitPrecautionLogRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PermitPrecautionLog records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPermitPrecautionLogsQuery()));
        }

        /// <summary>
        /// Gets PermitPrecautionLog by ID
        /// </summary>
        /// <param name="id">The ID of the PermitPrecautionLog to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermitPrecautionLogById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionLogByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific permitprecautionlog by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPermitPrecautionLogReferences(Int32 id)
        {
          var references = (await _context.GetPermitPrecautionLogReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PermitPrecautionLog data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPermitPrecautionLog([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionLogQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PermitPrecautionLogListProfile data
        /// </summary>
        [HttpPost("permitprecautionloglistprofile")]
        public async Task<IActionResult> GetPermitPrecautionLogListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitPrecautionLogListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PermitPrecautionLog
        /// </summary>
        [HttpPost("/permitprecautionlog")]
        public async Task<IActionResult> CreatePermitPrecautionLog([FromBody] PermitPrecautionLogModel permitprecautionlog)
        {
            return Ok(await _mediator.Send(new CreatePermitPrecautionLogCommand(permitprecautionlog)));
        }

        /// <summary>
        /// Updates a PermitPrecautionLog
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePermitPrecautionLog([FromBody] PermitPrecautionLogModel permitprecautionlog)
        {
            return Ok(await _mediator.Send(new UpdatePermitPrecautionLogCommand(permitprecautionlog)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PermitPrecautionLog by ID
        /// </summary>
        /// <param name="id">PermitPrecautionLog ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePermitPrecautionLogCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PermitPrecautionLog for PermitPrecautionLogForm form
        /// </summary>
        [HttpPost("/forms/permitprecautionlogform")]
        public async Task<CreationResponseModel<Int32>> CreatePermitPrecautionLogForm([FromBody] PermitPrecautionLogCardViewProfileDTO permitprecautionlog)
        {

            return await _mediator.Send(new CreatePermitPrecautionLogFormCommand(permitprecautionlog));
        }

        /// <summary>
        /// Updates PermitPrecautionLog for PermitPrecautionLogForm form
        /// </summary>
        [HttpPut("/forms/permitprecautionlogform")]
        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecautionLogForm([FromBody] PermitPrecautionLogCardViewProfileDTO permitprecautionlog)
        {

            return await _mediator.Send(new UpdatePermitPrecautionLogFormCommand(permitprecautionlog));
        }

        #endregion


    }
}
