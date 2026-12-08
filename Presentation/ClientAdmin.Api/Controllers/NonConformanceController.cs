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
using Entities.Models.NonConformance;
using BusinessRule.NonConformance;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.NonConformance.Queries;
using Application.Modules.NonConformance.Commands;
using DTOs.NonConformance;
using DTOs.NonConformance.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing NonConformance operations
    /// </summary>
    [Route("nonconformances")]
    [ApiController]
    public class NonConformanceController(INonConformance context, NonConformanceRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly INonConformance _context = context;
        private readonly NonConformanceRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all NonConformance records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllNonConformancesQuery()));
        }

        /// <summary>
        /// Gets NonConformance by ID
        /// </summary>
        /// <param name="id">The ID of the NonConformance to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNonConformanceById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetNonConformanceByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific nonconformance by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetNonConformanceReferences(Int32 id)
        {
          var references = (await _context.GetNonConformanceReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered NonConformance data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetNonConformance([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetNonConformanceQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered NonConformanceListProfile data
        /// </summary>
        [HttpPost("nonconformancelistprofile")]
        public async Task<IActionResult> GetNonConformanceListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetNonConformanceListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new NonConformance
        /// </summary>
        [HttpPost("/nonconformance")]
        public async Task<IActionResult> CreateNonConformance([FromBody] NonConformanceModel nonconformance)
        {
            return Ok(await _mediator.Send(new CreateNonConformanceCommand(nonconformance)));
        }

        /// <summary>
        /// Updates a NonConformance
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateNonConformance([FromBody] NonConformanceModel nonconformance)
        {
            return Ok(await _mediator.Send(new UpdateNonConformanceCommand(nonconformance)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a NonConformance by ID
        /// </summary>
        /// <param name="id">NonConformance ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteNonConformanceCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates NonConformance for NonConformanceForm form
        /// </summary>
        [HttpPost("/forms/nonconformanceform")]
        public async Task<CreationResponseModel<Int32>> CreateNonConformanceForm([FromBody] NonConformanceCardViewProfileDTO nonconformance)
        {

            return await _mediator.Send(new CreateNonConformanceFormCommand(nonconformance));
        }

        /// <summary>
        /// Updates NonConformance for NonConformanceForm form
        /// </summary>
        [HttpPut("/forms/nonconformanceform")]
        public async Task<CreationResponseModel<Int32>> UpdateNonConformanceForm([FromBody] NonConformanceCardViewProfileDTO nonconformance)
        {

            return await _mediator.Send(new UpdateNonConformanceFormCommand(nonconformance));
        }

        #endregion


    }
}
