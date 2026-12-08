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
using Entities.Models.PermitToWork;
using BusinessRule.PermitToWork;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.PermitToWork.Queries;
using Application.Modules.PermitToWork.Commands;
using DTOs.PermitToWork;
using DTOs.PermitToWork.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing PermitToWork operations
    /// </summary>
    [Route("permittoworks")]
    [ApiController]
    public class PermitToWorkController(IPermitToWork context, PermitToWorkRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IPermitToWork _context = context;
        private readonly PermitToWorkRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all PermitToWork records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllPermitToWorksQuery()));
        }

        /// <summary>
        /// Gets PermitToWork by ID
        /// </summary>
        /// <param name="id">The ID of the PermitToWork to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPermitToWorkById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetPermitToWorkByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific permittowork by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetPermitToWorkReferences(Int32 id)
        {
          var references = (await _context.GetPermitToWorkReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered PermitToWork data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetPermitToWork([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitToWorkQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered PermitToWorkListProfile data
        /// </summary>
        [HttpPost("permittoworklistprofile")]
        public async Task<IActionResult> GetPermitToWorkListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetPermitToWorkListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new PermitToWork
        /// </summary>
        [HttpPost("/permittowork")]
        public async Task<IActionResult> CreatePermitToWork([FromBody] PermitToWorkModel permittowork)
        {
            return Ok(await _mediator.Send(new CreatePermitToWorkCommand(permittowork)));
        }

        /// <summary>
        /// Updates a PermitToWork
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdatePermitToWork([FromBody] PermitToWorkModel permittowork)
        {
            return Ok(await _mediator.Send(new UpdatePermitToWorkCommand(permittowork)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a PermitToWork by ID
        /// </summary>
        /// <param name="id">PermitToWork ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeletePermitToWorkCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates PermitToWork for PermitToWorkForm form
        /// </summary>
        [HttpPost("/forms/permittoworkform")]
        public async Task<CreationResponseModel<Int32>> CreatePermitToWorkForm([FromBody] PermitToWorkCardViewProfileDTO permittowork)
        {

            return await _mediator.Send(new CreatePermitToWorkFormCommand(permittowork));
        }

        /// <summary>
        /// Updates PermitToWork for PermitToWorkForm form
        /// </summary>
        [HttpPut("/forms/permittoworkform")]
        public async Task<CreationResponseModel<Int32>> UpdatePermitToWorkForm([FromBody] PermitToWorkCardViewProfileDTO permittowork)
        {

            return await _mediator.Send(new UpdatePermitToWorkFormCommand(permittowork));
        }

        #endregion


    }
}
