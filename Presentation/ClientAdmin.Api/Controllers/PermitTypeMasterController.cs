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
using Entities.Models.PermitTypeMaster;
using BusinessRule.PermitTypeMaster;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PermitTypeMaster.Queries;
using Application.Modules.PermitTypeMaster.Commands;
using DTOs.PermitTypeMaster;
using DTOs.PermitTypeMaster.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PermitTypeMaster operations
    /// </summary>
    [Route("permittypemasters")]
    [ApiController]
    public class PermitTypeMasterController(IPermitTypeMaster context, PermitTypeMasterRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPermitTypeMaster _context = context;
        private readonly PermitTypeMasterRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PermitTypeMaster records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPermitTypeMastersQuery()));
        }

        /// <summary>
        /// Gets PermitTypeMaster by ID
        /// </summary>
        /// <param name="id">The ID of the PermitTypeMaster to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermitTypeMasterById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPermitTypeMasterByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific permittypemaster by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPermitTypeMasterReferences(Int32 id)
        {
          var references = (await _context.GetPermitTypeMasterReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PermitTypeMaster data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPermitTypeMaster([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitTypeMasterQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PermitTypeMasterListProfile data
        /// </summary>
        [HttpPost("permittypemasterlistprofile")]
        public async Task<IActionResult> GetPermitTypeMasterListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitTypeMasterListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PermitTypeMaster
        /// </summary>
        [HttpPost("/permittypemaster")]
        public async Task<IActionResult> CreatePermitTypeMaster([FromBody] PermitTypeMasterModel permittypemaster)
        {
            return Ok(await _mediator.Send(new CreatePermitTypeMasterCommand(permittypemaster)));
        }

        /// <summary>
        /// Updates a PermitTypeMaster
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePermitTypeMaster([FromBody] PermitTypeMasterModel permittypemaster)
        {
            return Ok(await _mediator.Send(new UpdatePermitTypeMasterCommand(permittypemaster)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PermitTypeMaster by ID
        /// </summary>
        /// <param name="id">PermitTypeMaster ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePermitTypeMasterCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PermitTypeMaster for PermitTypeMasterForm form
        /// </summary>
        [HttpPost("/forms/permittypemasterform")]
        public async Task<CreationResponseModel<Int32>> CreatePermitTypeMasterForm([FromBody] PermitTypeMasterCardViewProfileDTO permittypemaster)
        {

            return await _mediator.Send(new CreatePermitTypeMasterFormCommand(permittypemaster));
        }

        /// <summary>
        /// Updates PermitTypeMaster for PermitTypeMasterForm form
        /// </summary>
        [HttpPut("/forms/permittypemasterform")]
        public async Task<CreationResponseModel<Int32>> UpdatePermitTypeMasterForm([FromBody] PermitTypeMasterCardViewProfileDTO permittypemaster)
        {

            return await _mediator.Send(new UpdatePermitTypeMasterFormCommand(permittypemaster));
        }

        #endregion


    }
}
