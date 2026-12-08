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
using Entities.Models.HseLossDetail;
using BusinessRule.HseLossDetail;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.HseLossDetail.Queries;
using Application.Modules.HseLossDetail.Commands;
using DTOs.HseLossDetail;
using DTOs.HseLossDetail.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing HseLossDetail operations
    /// </summary>
    [Route("hselossdetails")]
    [ApiController]
    public class HseLossDetailController(IHseLossDetail context, HseLossDetailRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IHseLossDetail _context = context;
        private readonly HseLossDetailRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all HseLossDetail records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllHseLossDetailsQuery()));
        }

        /// <summary>
        /// Gets HseLossDetail by ID
        /// </summary>
        /// <param name="id">The ID of the HseLossDetail to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetHseLossDetailById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetHseLossDetailByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific hselossdetail by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetHseLossDetailReferences(Int32 id)
        {
          var references = (await _context.GetHseLossDetailReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered HseLossDetail data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetHseLossDetail([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseLossDetailQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered HseLossDetailListProfile data
        /// </summary>
        [HttpPost("hselossdetaillistprofile")]
        public async Task<IActionResult> GetHseLossDetailListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetHseLossDetailListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new HseLossDetail
        /// </summary>
        [HttpPost("/hselossdetail")]
        public async Task<IActionResult> CreateHseLossDetail([FromBody] HseLossDetailModel hselossdetail)
        {
            return Ok(await _mediator.Send(new CreateHseLossDetailCommand(hselossdetail)));
        }

        /// <summary>
        /// Updates a HseLossDetail
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateHseLossDetail([FromBody] HseLossDetailModel hselossdetail)
        {
            return Ok(await _mediator.Send(new UpdateHseLossDetailCommand(hselossdetail)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a HseLossDetail by ID
        /// </summary>
        /// <param name="id">HseLossDetail ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteHseLossDetailCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates HseLossDetail for HseLossDetailForm form
        /// </summary>
        [HttpPost("/forms/hselossdetailform")]
        public async Task<CreationResponseModel<Int32>> CreateHseLossDetailForm([FromBody] HseLossDetailCardViewProfileDTO hselossdetail)
        {

            return await _mediator.Send(new CreateHseLossDetailFormCommand(hselossdetail));
        }

        /// <summary>
        /// Updates HseLossDetail for HseLossDetailForm form
        /// </summary>
        [HttpPut("/forms/hselossdetailform")]
        public async Task<CreationResponseModel<Int32>> UpdateHseLossDetailForm([FromBody] HseLossDetailCardViewProfileDTO hselossdetail)
        {

            return await _mediator.Send(new UpdateHseLossDetailFormCommand(hselossdetail));
        }

        #endregion


    }
}
