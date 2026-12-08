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
using Entities.Models.FscMealTrace;
using BusinessRule.FscMealTrace;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.FscMealTrace.Queries;
using Application.Modules.FscMealTrace.Commands;
using DTOs.FscMealTrace;
using DTOs.FscMealTrace.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing FscMealTrace operations
    /// </summary>
    [Route("fscmealtraces")]
    [ApiController]
    public class FscMealTraceController(IFscMealTrace context, FscMealTraceRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IFscMealTrace _context = context;
        private readonly FscMealTraceRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all FscMealTrace records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllFscMealTracesQuery()));
        }

        /// <summary>
        /// Gets FscMealTrace by ID
        /// </summary>
        /// <param name="id">The ID of the FscMealTrace to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFscMealTraceById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetFscMealTraceByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific fscmealtrace by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetFscMealTraceReferences(Int32 id)
        {
          var references = (await _context.GetFscMealTraceReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered FscMealTrace data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetFscMealTrace([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFscMealTraceQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered FscMealTraceListProfile data
        /// </summary>
        [HttpPost("fscmealtracelistprofile")]
        public async Task<IActionResult> GetFscMealTraceListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetFscMealTraceListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new FscMealTrace
        /// </summary>
        [HttpPost("/fscmealtrace")]
        public async Task<IActionResult> CreateFscMealTrace([FromBody] FscMealTraceModel fscmealtrace)
        {
            return Ok(await _mediator.Send(new CreateFscMealTraceCommand(fscmealtrace)));
        }

        /// <summary>
        /// Updates a FscMealTrace
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateFscMealTrace([FromBody] FscMealTraceModel fscmealtrace)
        {
            return Ok(await _mediator.Send(new UpdateFscMealTraceCommand(fscmealtrace)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a FscMealTrace by ID
        /// </summary>
        /// <param name="id">FscMealTrace ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteFscMealTraceCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates FscMealTrace for FscMealTraceForm form
        /// </summary>
        [HttpPost("/forms/fscmealtraceform")]
        public async Task<CreationResponseModel<Int32>> CreateFscMealTraceForm([FromBody] FscMealTraceCardViewProfileDTO fscmealtrace)
        {

            return await _mediator.Send(new CreateFscMealTraceFormCommand(fscmealtrace));
        }

        /// <summary>
        /// Updates FscMealTrace for FscMealTraceForm form
        /// </summary>
        [HttpPut("/forms/fscmealtraceform")]
        public async Task<CreationResponseModel<Int32>> UpdateFscMealTraceForm([FromBody] FscMealTraceCardViewProfileDTO fscmealtrace)
        {

            return await _mediator.Send(new UpdateFscMealTraceFormCommand(fscmealtrace));
        }

        #endregion


    }
}
