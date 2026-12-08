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
using Entities.Models.CoshhAssessment;
using BusinessRule.CoshhAssessment;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.CoshhAssessment.Queries;
using Application.Modules.CoshhAssessment.Commands;
using DTOs.CoshhAssessment;
using DTOs.CoshhAssessment.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing CoshhAssessment operations
    /// </summary>
    [Route("coshhassessments")]
    [ApiController]
    public class CoshhAssessmentController(ICoshhAssessment context, CoshhAssessmentRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICoshhAssessment _context = context;
        private readonly CoshhAssessmentRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all CoshhAssessment records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCoshhAssessmentsQuery()));
        }

        /// <summary>
        /// Gets CoshhAssessment by ID
        /// </summary>
        /// <param name="id">The ID of the CoshhAssessment to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCoshhAssessmentById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCoshhAssessmentByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific coshhassessment by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCoshhAssessmentReferences(Int32 id)
        {
          var references = (await _context.GetCoshhAssessmentReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered CoshhAssessment data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCoshhAssessment([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCoshhAssessmentQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CoshhAssessmentListProfile data
        /// </summary>
        [HttpPost("coshhassessmentlistprofile")]
        public async Task<IActionResult> GetCoshhAssessmentListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCoshhAssessmentListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new CoshhAssessment
        /// </summary>
        [HttpPost("/coshhassessment")]
        public async Task<IActionResult> CreateCoshhAssessment([FromBody] CoshhAssessmentModel coshhassessment)
        {
            return Ok(await _mediator.Send(new CreateCoshhAssessmentCommand(coshhassessment)));
        }

        /// <summary>
        /// Updates a CoshhAssessment
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCoshhAssessment([FromBody] CoshhAssessmentModel coshhassessment)
        {
            return Ok(await _mediator.Send(new UpdateCoshhAssessmentCommand(coshhassessment)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a CoshhAssessment by ID
        /// </summary>
        /// <param name="id">CoshhAssessment ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCoshhAssessmentCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates CoshhAssessment for CoshhAssessmentForm form
        /// </summary>
        [HttpPost("/forms/coshhassessmentform")]
        public async Task<CreationResponseModel<Int32>> CreateCoshhAssessmentForm([FromBody] CoshhAssessmentCardViewProfileDTO coshhassessment)
        {

            return await _mediator.Send(new CreateCoshhAssessmentFormCommand(coshhassessment));
        }

        /// <summary>
        /// Updates CoshhAssessment for CoshhAssessmentForm form
        /// </summary>
        [HttpPut("/forms/coshhassessmentform")]
        public async Task<CreationResponseModel<Int32>> UpdateCoshhAssessmentForm([FromBody] CoshhAssessmentCardViewProfileDTO coshhassessment)
        {

            return await _mediator.Send(new UpdateCoshhAssessmentFormCommand(coshhassessment));
        }

        #endregion


    }
}
