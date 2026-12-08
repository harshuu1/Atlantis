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
using Entities.Models.RiskMatrixBand;
using BusinessRule.RiskMatrixBand;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.RiskMatrixBand.Queries;
using Application.Modules.RiskMatrixBand.Commands;
using DTOs.RiskMatrixBand;
using DTOs.RiskMatrixBand.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing RiskMatrixBand operations
    /// </summary>
    [Route("riskmatrixbands")]
    [ApiController]
    public class RiskMatrixBandController(IRiskMatrixBand context, RiskMatrixBandRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IRiskMatrixBand _context = context;
        private readonly RiskMatrixBandRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all RiskMatrixBand records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllRiskMatrixBandsQuery()));
        }

        /// <summary>
        /// Gets RiskMatrixBand by ID
        /// </summary>
        /// <param name="id">The ID of the RiskMatrixBand to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRiskMatrixBandById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetRiskMatrixBandByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific riskmatrixband by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetRiskMatrixBandReferences(Int32 id)
        {
          var references = (await _context.GetRiskMatrixBandReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered RiskMatrixBand data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetRiskMatrixBand([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRiskMatrixBandQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered RiskMatrixBandListProfile data
        /// </summary>
        [HttpPost("riskmatrixbandlistprofile")]
        public async Task<IActionResult> GetRiskMatrixBandListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetRiskMatrixBandListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new RiskMatrixBand
        /// </summary>
        [HttpPost("/riskmatrixband")]
        public async Task<IActionResult> CreateRiskMatrixBand([FromBody] RiskMatrixBandModel riskmatrixband)
        {
            return Ok(await _mediator.Send(new CreateRiskMatrixBandCommand(riskmatrixband)));
        }

        /// <summary>
        /// Updates a RiskMatrixBand
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateRiskMatrixBand([FromBody] RiskMatrixBandModel riskmatrixband)
        {
            return Ok(await _mediator.Send(new UpdateRiskMatrixBandCommand(riskmatrixband)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a RiskMatrixBand by ID
        /// </summary>
        /// <param name="id">RiskMatrixBand ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteRiskMatrixBandCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates RiskMatrixBand for RiskMatrixBandForm form
        /// </summary>
        [HttpPost("/forms/riskmatrixbandform")]
        public async Task<CreationResponseModel<Int32>> CreateRiskMatrixBandForm([FromBody] RiskMatrixBandCardViewProfileDTO riskmatrixband)
        {

            return await _mediator.Send(new CreateRiskMatrixBandFormCommand(riskmatrixband));
        }

        /// <summary>
        /// Updates RiskMatrixBand for RiskMatrixBandForm form
        /// </summary>
        [HttpPut("/forms/riskmatrixbandform")]
        public async Task<CreationResponseModel<Int32>> UpdateRiskMatrixBandForm([FromBody] RiskMatrixBandCardViewProfileDTO riskmatrixband)
        {

            return await _mediator.Send(new UpdateRiskMatrixBandFormCommand(riskmatrixband));
        }

        #endregion


    }
}
