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
using Entities.Models.RootCauseFactor;
using BusinessRule.RootCauseFactor;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.RootCauseFactor.Queries;
using Application.Modules.RootCauseFactor.Commands;
using DTOs.RootCauseFactor;
using DTOs.RootCauseFactor.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing RootCauseFactor operations
    /// </summary>
    [Route("rootcausefactors")]
    [ApiController]
    public class RootCauseFactorController(IRootCauseFactor context, RootCauseFactorRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IRootCauseFactor _context = context;
        private readonly RootCauseFactorRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all RootCauseFactor records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllRootCauseFactorsQuery()));
        }

        /// <summary>
        /// Gets RootCauseFactor by ID
        /// </summary>
        /// <param name="id">The ID of the RootCauseFactor to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRootCauseFactorById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRootCauseFactorByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific rootcausefactor by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetRootCauseFactorReferences(Int32 id)
        {
          var references = (await _context.GetRootCauseFactorReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered RootCauseFactor data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetRootCauseFactor([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRootCauseFactorQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered RootCauseFactorListProfile data
        /// </summary>
        [HttpPost("rootcausefactorlistprofile")]
        public async Task<IActionResult> GetRootCauseFactorListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRootCauseFactorListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new RootCauseFactor
        /// </summary>
        [HttpPost("/rootcausefactor")]
        public async Task<IActionResult> CreateRootCauseFactor([FromBody] RootCauseFactorModel rootcausefactor)
        {
            return Ok(await _mediator.Send(new CreateRootCauseFactorCommand(rootcausefactor)));
        }

        /// <summary>
        /// Updates a RootCauseFactor
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateRootCauseFactor([FromBody] RootCauseFactorModel rootcausefactor)
        {
            return Ok(await _mediator.Send(new UpdateRootCauseFactorCommand(rootcausefactor)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a RootCauseFactor by ID
        /// </summary>
        /// <param name="id">RootCauseFactor ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteRootCauseFactorCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates RootCauseFactor for RootCauseFactorForm form
        /// </summary>
        [HttpPost("/forms/rootcausefactorform")]
        public async Task<CreationResponseModel<Int32>> CreateRootCauseFactorForm([FromBody] RootCauseFactorCardViewProfileDTO rootcausefactor)
        {

            return await _mediator.Send(new CreateRootCauseFactorFormCommand(rootcausefactor));
        }

        /// <summary>
        /// Updates RootCauseFactor for RootCauseFactorForm form
        /// </summary>
        [HttpPut("/forms/rootcausefactorform")]
        public async Task<CreationResponseModel<Int32>> UpdateRootCauseFactorForm([FromBody] RootCauseFactorCardViewProfileDTO rootcausefactor)
        {

            return await _mediator.Send(new UpdateRootCauseFactorFormCommand(rootcausefactor));
        }

        #endregion


    }
}
