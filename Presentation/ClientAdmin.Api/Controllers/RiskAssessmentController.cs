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
using Entities.Models.RiskAssessment;
using BusinessRule.RiskAssessment;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.RiskAssessment.Queries;
using Application.Modules.RiskAssessment.Commands;
using DTOs.RiskAssessment;
using DTOs.RiskAssessment.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing RiskAssessment operations
    /// </summary>
    [Route("riskassessments")]
    [ApiController]
    public class RiskAssessmentController(IRiskAssessment context, RiskAssessmentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IRiskAssessment _context = context;
        private readonly RiskAssessmentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all RiskAssessment records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllRiskAssessmentsQuery()));
        }

        /// <summary>
        /// Gets RiskAssessment by ID
        /// </summary>
        /// <param name="id">The ID of the RiskAssessment to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRiskAssessmentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRiskAssessmentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific riskassessment by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetRiskAssessmentReferences(Int32 id)
        {
          var references = (await _context.GetRiskAssessmentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered RiskAssessment data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetRiskAssessment([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRiskAssessmentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered RiskAssessmentListProfile data
        /// </summary>
        [HttpPost("riskassessmentlistprofile")]
        public async Task<IActionResult> GetRiskAssessmentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRiskAssessmentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new RiskAssessment
        /// </summary>
        [HttpPost("/riskassessment")]
        public async Task<IActionResult> CreateRiskAssessment([FromBody] RiskAssessmentModel riskassessment)
        {
            return Ok(await _mediator.Send(new CreateRiskAssessmentCommand(riskassessment)));
        }

        /// <summary>
        /// Updates a RiskAssessment
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateRiskAssessment([FromBody] RiskAssessmentModel riskassessment)
        {
            return Ok(await _mediator.Send(new UpdateRiskAssessmentCommand(riskassessment)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a RiskAssessment by ID
        /// </summary>
        /// <param name="id">RiskAssessment ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteRiskAssessmentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates RiskAssessment for RiskAssessmentForm form
        /// </summary>
        [HttpPost("/forms/riskassessmentform")]
        public async Task<CreationResponseModel<Int32>> CreateRiskAssessmentForm([FromBody] RiskAssessmentCardViewProfileDTO riskassessment)
        {

            return await _mediator.Send(new CreateRiskAssessmentFormCommand(riskassessment));
        }

        /// <summary>
        /// Updates RiskAssessment for RiskAssessmentForm form
        /// </summary>
        [HttpPut("/forms/riskassessmentform")]
        public async Task<CreationResponseModel<Int32>> UpdateRiskAssessmentForm([FromBody] RiskAssessmentCardViewProfileDTO riskassessment)
        {

            return await _mediator.Send(new UpdateRiskAssessmentFormCommand(riskassessment));
        }

        #endregion


    }
}
