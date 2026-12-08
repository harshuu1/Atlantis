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
using Entities.Models.AuthorityDelegation;
using BusinessRule.AuthorityDelegation;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.AuthorityDelegation.Queries;
using Application.Modules.AuthorityDelegation.Commands;
using DTOs.AuthorityDelegation;
using DTOs.AuthorityDelegation.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing AuthorityDelegation operations
    /// </summary>
    [Route("authoritydelegations")]
    [ApiController]
    public class AuthorityDelegationController(IAuthorityDelegation context, AuthorityDelegationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IAuthorityDelegation _context = context;
        private readonly AuthorityDelegationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all AuthorityDelegation records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllAuthorityDelegationsQuery()));
        }

        /// <summary>
        /// Gets AuthorityDelegation by ID
        /// </summary>
        /// <param name="id">The ID of the AuthorityDelegation to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthorityDelegationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetAuthorityDelegationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific authoritydelegation by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetAuthorityDelegationReferences(Int32 id)
        {
          var references = (await _context.GetAuthorityDelegationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered AuthorityDelegation data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetAuthorityDelegation([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAuthorityDelegationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered AuthorityDelegationListProfile data
        /// </summary>
        [HttpPost("authoritydelegationlistprofile")]
        public async Task<IActionResult> GetAuthorityDelegationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetAuthorityDelegationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new AuthorityDelegation
        /// </summary>
        [HttpPost("/authoritydelegation")]
        public async Task<IActionResult> CreateAuthorityDelegation([FromBody] AuthorityDelegationModel authoritydelegation)
        {
            return Ok(await _mediator.Send(new CreateAuthorityDelegationCommand(authoritydelegation)));
        }

        /// <summary>
        /// Updates a AuthorityDelegation
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateAuthorityDelegation([FromBody] AuthorityDelegationModel authoritydelegation)
        {
            return Ok(await _mediator.Send(new UpdateAuthorityDelegationCommand(authoritydelegation)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a AuthorityDelegation by ID
        /// </summary>
        /// <param name="id">AuthorityDelegation ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteAuthorityDelegationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates AuthorityDelegation for AuthorityDelegationForm form
        /// </summary>
        [HttpPost("/forms/authoritydelegationform")]
        public async Task<CreationResponseModel<Int32>> CreateAuthorityDelegationForm([FromBody] AuthorityDelegationCardViewProfileDTO authoritydelegation)
        {

            return await _mediator.Send(new CreateAuthorityDelegationFormCommand(authoritydelegation));
        }

        /// <summary>
        /// Updates AuthorityDelegation for AuthorityDelegationForm form
        /// </summary>
        [HttpPut("/forms/authoritydelegationform")]
        public async Task<CreationResponseModel<Int32>> UpdateAuthorityDelegationForm([FromBody] AuthorityDelegationCardViewProfileDTO authoritydelegation)
        {

            return await _mediator.Send(new UpdateAuthorityDelegationFormCommand(authoritydelegation));
        }

        #endregion


    }
}
