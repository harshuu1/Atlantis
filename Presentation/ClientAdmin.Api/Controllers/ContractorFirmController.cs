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
using Entities.Models.ContractorFirm;
using BusinessRule.ContractorFirm;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ContractorFirm.Queries;
using Application.Modules.ContractorFirm.Commands;
using DTOs.ContractorFirm;
using DTOs.ContractorFirm.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ContractorFirm operations
    /// </summary>
    [Route("contractorfirms")]
    [ApiController]
    public class ContractorFirmController(IContractorFirm context, ContractorFirmRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IContractorFirm _context = context;
        private readonly ContractorFirmRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ContractorFirm records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllContractorFirmsQuery()));
        }

        /// <summary>
        /// Gets ContractorFirm by ID
        /// </summary>
        /// <param name="id">The ID of the ContractorFirm to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContractorFirmById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetContractorFirmByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific contractorfirm by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetContractorFirmReferences(Int32 id)
        {
          var references = (await _context.GetContractorFirmReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ContractorFirm data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetContractorFirm([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetContractorFirmQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ContractorFirmListProfile data
        /// </summary>
        [HttpPost("contractorfirmlistprofile")]
        public async Task<IActionResult> GetContractorFirmListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetContractorFirmListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ContractorFirm
        /// </summary>
        [HttpPost("/contractorfirm")]
        public async Task<IActionResult> CreateContractorFirm([FromBody] ContractorFirmModel contractorfirm)
        {
            return Ok(await _mediator.Send(new CreateContractorFirmCommand(contractorfirm)));
        }

        /// <summary>
        /// Updates a ContractorFirm
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateContractorFirm([FromBody] ContractorFirmModel contractorfirm)
        {
            return Ok(await _mediator.Send(new UpdateContractorFirmCommand(contractorfirm)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ContractorFirm by ID
        /// </summary>
        /// <param name="id">ContractorFirm ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteContractorFirmCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ContractorFirm for ContractorFirmForm form
        /// </summary>
        [HttpPost("/forms/contractorfirmform")]
        public async Task<CreationResponseModel<Int32>> CreateContractorFirmForm([FromBody] ContractorFirmCardViewProfileDTO contractorfirm)
        {

            return await _mediator.Send(new CreateContractorFirmFormCommand(contractorfirm));
        }

        /// <summary>
        /// Updates ContractorFirm for ContractorFirmForm form
        /// </summary>
        [HttpPut("/forms/contractorfirmform")]
        public async Task<CreationResponseModel<Int32>> UpdateContractorFirmForm([FromBody] ContractorFirmCardViewProfileDTO contractorfirm)
        {

            return await _mediator.Send(new UpdateContractorFirmFormCommand(contractorfirm));
        }

        #endregion


    }
}
