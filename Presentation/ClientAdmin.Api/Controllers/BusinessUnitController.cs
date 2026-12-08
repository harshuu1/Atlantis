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
using Entities.Models.BusinessUnit;
using BusinessRule.BusinessUnit;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.BusinessUnit.Queries;
using Application.Modules.BusinessUnit.Commands;
using DTOs.BusinessUnit;
using DTOs.BusinessUnit.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing BusinessUnit operations
    /// </summary>
    [Route("businessunits")]
    [ApiController]
    public class BusinessUnitController(IBusinessUnit context, BusinessUnitRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IBusinessUnit _context = context;
        private readonly BusinessUnitRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all BusinessUnit records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllBusinessUnitsQuery()));
        }

        /// <summary>
        /// Gets BusinessUnit by ID
        /// </summary>
        /// <param name="id">The ID of the BusinessUnit to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBusinessUnitById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetBusinessUnitByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific businessunit by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetBusinessUnitReferences(Int32 id)
        {
          var references = (await _context.GetBusinessUnitReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered BusinessUnit data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetBusinessUnit([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetBusinessUnitQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered BusinessUnitListProfile data
        /// </summary>
        [HttpPost("businessunitlistprofile")]
        public async Task<IActionResult> GetBusinessUnitListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetBusinessUnitListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new BusinessUnit
        /// </summary>
        [HttpPost("/businessunit")]
        public async Task<IActionResult> CreateBusinessUnit([FromBody] BusinessUnitModel businessunit)
        {
            return Ok(await _mediator.Send(new CreateBusinessUnitCommand(businessunit)));
        }

        /// <summary>
        /// Updates a BusinessUnit
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateBusinessUnit([FromBody] BusinessUnitModel businessunit)
        {
            return Ok(await _mediator.Send(new UpdateBusinessUnitCommand(businessunit)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a BusinessUnit by ID
        /// </summary>
        /// <param name="id">BusinessUnit ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteBusinessUnitCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates BusinessUnit for BusinessUnitForm form
        /// </summary>
        [HttpPost("/forms/businessunitform")]
        public async Task<CreationResponseModel<Int32>> CreateBusinessUnitForm([FromBody] BusinessUnitCardViewProfileDTO businessunit)
        {

            return await _mediator.Send(new CreateBusinessUnitFormCommand(businessunit));
        }

        /// <summary>
        /// Updates BusinessUnit for BusinessUnitForm form
        /// </summary>
        [HttpPut("/forms/businessunitform")]
        public async Task<CreationResponseModel<Int32>> UpdateBusinessUnitForm([FromBody] BusinessUnitCardViewProfileDTO businessunit)
        {

            return await _mediator.Send(new UpdateBusinessUnitFormCommand(businessunit));
        }

        #endregion


    }
}
