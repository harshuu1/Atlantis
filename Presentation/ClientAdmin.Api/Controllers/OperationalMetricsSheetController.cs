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
using Entities.Models.OperationalMetricsSheet;
using BusinessRule.OperationalMetricsSheet;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.OperationalMetricsSheet.Queries;
using Application.Modules.OperationalMetricsSheet.Commands;
using DTOs.OperationalMetricsSheet;
using DTOs.OperationalMetricsSheet.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing OperationalMetricsSheet operations
    /// </summary>
    [Route("operationalmetricssheets")]
    [ApiController]
    public class OperationalMetricsSheetController(IOperationalMetricsSheet context, OperationalMetricsSheetRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IOperationalMetricsSheet _context = context;
        private readonly OperationalMetricsSheetRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all OperationalMetricsSheet records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllOperationalMetricsSheetsQuery()));
        }

        /// <summary>
        /// Gets OperationalMetricsSheet by ID
        /// </summary>
        /// <param name="id">The ID of the OperationalMetricsSheet to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOperationalMetricsSheetById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetOperationalMetricsSheetByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific operationalmetricssheet by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetOperationalMetricsSheetReferences(Int32 id)
        {
          var references = (await _context.GetOperationalMetricsSheetReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered OperationalMetricsSheet data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetOperationalMetricsSheet([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetOperationalMetricsSheetQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered OperationalMetricsSheetListProfile data
        /// </summary>
        [HttpPost("operationalmetricssheetlistprofile")]
        public async Task<IActionResult> GetOperationalMetricsSheetListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetOperationalMetricsSheetListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new OperationalMetricsSheet
        /// </summary>
        [HttpPost("/operationalmetricssheet")]
        public async Task<IActionResult> CreateOperationalMetricsSheet([FromBody] OperationalMetricsSheetModel operationalmetricssheet)
        {
            return Ok(await _mediator.Send(new CreateOperationalMetricsSheetCommand(operationalmetricssheet)));
        }

        /// <summary>
        /// Updates a OperationalMetricsSheet
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateOperationalMetricsSheet([FromBody] OperationalMetricsSheetModel operationalmetricssheet)
        {
            return Ok(await _mediator.Send(new UpdateOperationalMetricsSheetCommand(operationalmetricssheet)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a OperationalMetricsSheet by ID
        /// </summary>
        /// <param name="id">OperationalMetricsSheet ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteOperationalMetricsSheetCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates OperationalMetricsSheet for OperationalMetricsSheetForm form
        /// </summary>
        [HttpPost("/forms/operationalmetricssheetform")]
        public async Task<CreationResponseModel<Int32>> CreateOperationalMetricsSheetForm([FromBody] OperationalMetricsSheetCardViewProfileDTO operationalmetricssheet)
        {

            return await _mediator.Send(new CreateOperationalMetricsSheetFormCommand(operationalmetricssheet));
        }

        /// <summary>
        /// Updates OperationalMetricsSheet for OperationalMetricsSheetForm form
        /// </summary>
        [HttpPut("/forms/operationalmetricssheetform")]
        public async Task<CreationResponseModel<Int32>> UpdateOperationalMetricsSheetForm([FromBody] OperationalMetricsSheetCardViewProfileDTO operationalmetricssheet)
        {

            return await _mediator.Send(new UpdateOperationalMetricsSheetFormCommand(operationalmetricssheet));
        }

        #endregion


    }
}
