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
using Entities.Models.ComplianceTemplate;
using BusinessRule.ComplianceTemplate;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ComplianceTemplate.Queries;
using Application.Modules.ComplianceTemplate.Commands;
using DTOs.ComplianceTemplate;
using DTOs.ComplianceTemplate.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ComplianceTemplate operations
    /// </summary>
    [Route("compliancetemplates")]
    [ApiController]
    public class ComplianceTemplateController(IComplianceTemplate context, ComplianceTemplateRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IComplianceTemplate _context = context;
        private readonly ComplianceTemplateRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ComplianceTemplate records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllComplianceTemplatesQuery()));
        }

        /// <summary>
        /// Gets ComplianceTemplate by ID
        /// </summary>
        /// <param name="id">The ID of the ComplianceTemplate to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetComplianceTemplateById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetComplianceTemplateByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific compliancetemplate by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetComplianceTemplateReferences(Int32 id)
        {
          var references = (await _context.GetComplianceTemplateReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ComplianceTemplate data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetComplianceTemplate([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetComplianceTemplateQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ComplianceTemplateListProfile data
        /// </summary>
        [HttpPost("compliancetemplatelistprofile")]
        public async Task<IActionResult> GetComplianceTemplateListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetComplianceTemplateListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ComplianceTemplate
        /// </summary>
        [HttpPost("/compliancetemplate")]
        public async Task<IActionResult> CreateComplianceTemplate([FromBody] ComplianceTemplateModel compliancetemplate)
        {
            return Ok(await _mediator.Send(new CreateComplianceTemplateCommand(compliancetemplate)));
        }

        /// <summary>
        /// Updates a ComplianceTemplate
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateComplianceTemplate([FromBody] ComplianceTemplateModel compliancetemplate)
        {
            return Ok(await _mediator.Send(new UpdateComplianceTemplateCommand(compliancetemplate)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ComplianceTemplate by ID
        /// </summary>
        /// <param name="id">ComplianceTemplate ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteComplianceTemplateCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ComplianceTemplate for ComplianceTemplateForm form
        /// </summary>
        [HttpPost("/forms/compliancetemplateform")]
        public async Task<CreationResponseModel<Int32>> CreateComplianceTemplateForm([FromBody] ComplianceTemplateCardViewProfileDTO compliancetemplate)
        {

            return await _mediator.Send(new CreateComplianceTemplateFormCommand(compliancetemplate));
        }

        /// <summary>
        /// Updates ComplianceTemplate for ComplianceTemplateForm form
        /// </summary>
        [HttpPut("/forms/compliancetemplateform")]
        public async Task<CreationResponseModel<Int32>> UpdateComplianceTemplateForm([FromBody] ComplianceTemplateCardViewProfileDTO compliancetemplate)
        {

            return await _mediator.Send(new UpdateComplianceTemplateFormCommand(compliancetemplate));
        }

        #endregion


    }
}
