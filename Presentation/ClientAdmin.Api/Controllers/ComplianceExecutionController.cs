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
using Entities.Models.ComplianceExecution;
using BusinessRule.ComplianceExecution;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ComplianceExecution.Queries;
using Application.Modules.ComplianceExecution.Commands;
using DTOs.ComplianceExecution;
using DTOs.ComplianceExecution.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ComplianceExecution operations
    /// </summary>
    [Route("complianceexecutions")]
    [ApiController]
    public class ComplianceExecutionController(IComplianceExecution context, ComplianceExecutionRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IComplianceExecution _context = context;
        private readonly ComplianceExecutionRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ComplianceExecution records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllComplianceExecutionsQuery()));
        }

        /// <summary>
        /// Gets ComplianceExecution by ID
        /// </summary>
        /// <param name="id">The ID of the ComplianceExecution to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetComplianceExecutionById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetComplianceExecutionByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific complianceexecution by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetComplianceExecutionReferences(Int32 id)
        {
          var references = (await _context.GetComplianceExecutionReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ComplianceExecution data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetComplianceExecution([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetComplianceExecutionQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ComplianceExecutionListProfile data
        /// </summary>
        [HttpPost("complianceexecutionlistprofile")]
        public async Task<IActionResult> GetComplianceExecutionListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetComplianceExecutionListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ComplianceExecution
        /// </summary>
        [HttpPost("/complianceexecution")]
        public async Task<IActionResult> CreateComplianceExecution([FromBody] ComplianceExecutionModel complianceexecution)
        {
            return Ok(await _mediator.Send(new CreateComplianceExecutionCommand(complianceexecution)));
        }

        /// <summary>
        /// Updates a ComplianceExecution
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateComplianceExecution([FromBody] ComplianceExecutionModel complianceexecution)
        {
            return Ok(await _mediator.Send(new UpdateComplianceExecutionCommand(complianceexecution)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ComplianceExecution by ID
        /// </summary>
        /// <param name="id">ComplianceExecution ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteComplianceExecutionCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ComplianceExecution for ComplianceExecutionForm form
        /// </summary>
        [HttpPost("/forms/complianceexecutionform")]
        public async Task<CreationResponseModel<Int32>> CreateComplianceExecutionForm([FromBody] ComplianceExecutionCardViewProfileDTO complianceexecution)
        {

            return await _mediator.Send(new CreateComplianceExecutionFormCommand(complianceexecution));
        }

        /// <summary>
        /// Updates ComplianceExecution for ComplianceExecutionForm form
        /// </summary>
        [HttpPut("/forms/complianceexecutionform")]
        public async Task<CreationResponseModel<Int32>> UpdateComplianceExecutionForm([FromBody] ComplianceExecutionCardViewProfileDTO complianceexecution)
        {

            return await _mediator.Send(new UpdateComplianceExecutionFormCommand(complianceexecution));
        }

        #endregion


    }
}
