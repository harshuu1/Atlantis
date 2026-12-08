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
using Entities.Models.IncidentCategory;
using BusinessRule.IncidentCategory;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.IncidentCategory.Queries;
using Application.Modules.IncidentCategory.Commands;
using DTOs.IncidentCategory;
using DTOs.IncidentCategory.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing IncidentCategory operations
    /// </summary>
    [Route("incidentcategorys")]
    [ApiController]
    public class IncidentCategoryController(IIncidentCategory context, IncidentCategoryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IIncidentCategory _context = context;
        private readonly IncidentCategoryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all IncidentCategory records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllIncidentCategorysQuery()));
        }

        /// <summary>
        /// Gets IncidentCategory by ID
        /// </summary>
        /// <param name="id">The ID of the IncidentCategory to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIncidentCategoryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetIncidentCategoryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific incidentcategory by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetIncidentCategoryReferences(Int32 id)
        {
          var references = (await _context.GetIncidentCategoryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered IncidentCategory data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetIncidentCategory([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIncidentCategoryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered IncidentCategoryListProfile data
        /// </summary>
        [HttpPost("incidentcategorylistprofile")]
        public async Task<IActionResult> GetIncidentCategoryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetIncidentCategoryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new IncidentCategory
        /// </summary>
        [HttpPost("/incidentcategory")]
        public async Task<IActionResult> CreateIncidentCategory([FromBody] IncidentCategoryModel incidentcategory)
        {
            return Ok(await _mediator.Send(new CreateIncidentCategoryCommand(incidentcategory)));
        }

        /// <summary>
        /// Updates a IncidentCategory
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateIncidentCategory([FromBody] IncidentCategoryModel incidentcategory)
        {
            return Ok(await _mediator.Send(new UpdateIncidentCategoryCommand(incidentcategory)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a IncidentCategory by ID
        /// </summary>
        /// <param name="id">IncidentCategory ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteIncidentCategoryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates IncidentCategory for IncidentCategoryForm form
        /// </summary>
        [HttpPost("/forms/incidentcategoryform")]
        public async Task<CreationResponseModel<Int32>> CreateIncidentCategoryForm([FromBody] IncidentCategoryCardViewProfileDTO incidentcategory)
        {

            return await _mediator.Send(new CreateIncidentCategoryFormCommand(incidentcategory));
        }

        /// <summary>
        /// Updates IncidentCategory for IncidentCategoryForm form
        /// </summary>
        [HttpPut("/forms/incidentcategoryform")]
        public async Task<CreationResponseModel<Int32>> UpdateIncidentCategoryForm([FromBody] IncidentCategoryCardViewProfileDTO incidentcategory)
        {

            return await _mediator.Send(new UpdateIncidentCategoryFormCommand(incidentcategory));
        }

        #endregion


    }
}
