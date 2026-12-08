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
using Entities.Models.ObservationCategory;
using BusinessRule.ObservationCategory;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ObservationCategory.Queries;
using Application.Modules.ObservationCategory.Commands;
using DTOs.ObservationCategory;
using DTOs.ObservationCategory.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ObservationCategory operations
    /// </summary>
    [Route("observationcategorys")]
    [ApiController]
    public class ObservationCategoryController(IObservationCategory context, ObservationCategoryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IObservationCategory _context = context;
        private readonly ObservationCategoryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ObservationCategory records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllObservationCategorysQuery()));
        }

        /// <summary>
        /// Gets ObservationCategory by ID
        /// </summary>
        /// <param name="id">The ID of the ObservationCategory to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetObservationCategoryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetObservationCategoryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific observationcategory by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetObservationCategoryReferences(Int32 id)
        {
          var references = (await _context.GetObservationCategoryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ObservationCategory data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetObservationCategory([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetObservationCategoryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ObservationCategoryListProfile data
        /// </summary>
        [HttpPost("observationcategorylistprofile")]
        public async Task<IActionResult> GetObservationCategoryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetObservationCategoryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ObservationCategory
        /// </summary>
        [HttpPost("/observationcategory")]
        public async Task<IActionResult> CreateObservationCategory([FromBody] ObservationCategoryModel observationcategory)
        {
            return Ok(await _mediator.Send(new CreateObservationCategoryCommand(observationcategory)));
        }

        /// <summary>
        /// Updates a ObservationCategory
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateObservationCategory([FromBody] ObservationCategoryModel observationcategory)
        {
            return Ok(await _mediator.Send(new UpdateObservationCategoryCommand(observationcategory)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ObservationCategory by ID
        /// </summary>
        /// <param name="id">ObservationCategory ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteObservationCategoryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ObservationCategory for ObservationCategoryForm form
        /// </summary>
        [HttpPost("/forms/observationcategoryform")]
        public async Task<CreationResponseModel<Int32>> CreateObservationCategoryForm([FromBody] ObservationCategoryCardViewProfileDTO observationcategory)
        {

            return await _mediator.Send(new CreateObservationCategoryFormCommand(observationcategory));
        }

        /// <summary>
        /// Updates ObservationCategory for ObservationCategoryForm form
        /// </summary>
        [HttpPut("/forms/observationcategoryform")]
        public async Task<CreationResponseModel<Int32>> UpdateObservationCategoryForm([FromBody] ObservationCategoryCardViewProfileDTO observationcategory)
        {

            return await _mediator.Send(new UpdateObservationCategoryFormCommand(observationcategory));
        }

        #endregion


    }
}
