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
using Entities.Models.ControlledLibraryDoc;
using BusinessRule.ControlledLibraryDoc;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ControlledLibraryDoc.Queries;
using Application.Modules.ControlledLibraryDoc.Commands;
using DTOs.ControlledLibraryDoc;
using DTOs.ControlledLibraryDoc.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ControlledLibraryDoc operations
    /// </summary>
    [Route("controlledlibrarydocs")]
    [ApiController]
    public class ControlledLibraryDocController(IControlledLibraryDoc context, ControlledLibraryDocRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IControlledLibraryDoc _context = context;
        private readonly ControlledLibraryDocRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ControlledLibraryDoc records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllControlledLibraryDocsQuery()));
        }

        /// <summary>
        /// Gets ControlledLibraryDoc by ID
        /// </summary>
        /// <param name="id">The ID of the ControlledLibraryDoc to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetControlledLibraryDocById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetControlledLibraryDocByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific controlledlibrarydoc by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetControlledLibraryDocReferences(Int32 id)
        {
          var references = (await _context.GetControlledLibraryDocReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ControlledLibraryDoc data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetControlledLibraryDoc([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetControlledLibraryDocQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ControlledLibraryDocListProfile data
        /// </summary>
        [HttpPost("controlledlibrarydoclistprofile")]
        public async Task<IActionResult> GetControlledLibraryDocListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetControlledLibraryDocListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ControlledLibraryDoc
        /// </summary>
        [HttpPost("/controlledlibrarydoc")]
        public async Task<IActionResult> CreateControlledLibraryDoc([FromBody] ControlledLibraryDocModel controlledlibrarydoc)
        {
            return Ok(await _mediator.Send(new CreateControlledLibraryDocCommand(controlledlibrarydoc)));
        }

        /// <summary>
        /// Updates a ControlledLibraryDoc
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateControlledLibraryDoc([FromBody] ControlledLibraryDocModel controlledlibrarydoc)
        {
            return Ok(await _mediator.Send(new UpdateControlledLibraryDocCommand(controlledlibrarydoc)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ControlledLibraryDoc by ID
        /// </summary>
        /// <param name="id">ControlledLibraryDoc ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteControlledLibraryDocCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ControlledLibraryDoc for ControlledLibraryDocForm form
        /// </summary>
        [HttpPost("/forms/controlledlibrarydocform")]
        public async Task<CreationResponseModel<Int32>> CreateControlledLibraryDocForm([FromBody] ControlledLibraryDocCardViewProfileDTO controlledlibrarydoc)
        {

            return await _mediator.Send(new CreateControlledLibraryDocFormCommand(controlledlibrarydoc));
        }

        /// <summary>
        /// Updates ControlledLibraryDoc for ControlledLibraryDocForm form
        /// </summary>
        [HttpPut("/forms/controlledlibrarydocform")]
        public async Task<CreationResponseModel<Int32>> UpdateControlledLibraryDocForm([FromBody] ControlledLibraryDocCardViewProfileDTO controlledlibrarydoc)
        {

            return await _mediator.Send(new UpdateControlledLibraryDocFormCommand(controlledlibrarydoc));
        }

        #endregion


    }
}
