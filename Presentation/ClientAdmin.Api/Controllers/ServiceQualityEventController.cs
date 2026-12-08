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
using Entities.Models.ServiceQualityEvent;
using BusinessRule.ServiceQualityEvent;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.ServiceQualityEvent.Queries;
using Application.Modules.ServiceQualityEvent.Commands;
using DTOs.ServiceQualityEvent;
using DTOs.ServiceQualityEvent.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing ServiceQualityEvent operations
    /// </summary>
    [Route("servicequalityevents")]
    [ApiController]
    public class ServiceQualityEventController(IServiceQualityEvent context, ServiceQualityEventRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IServiceQualityEvent _context = context;
        private readonly ServiceQualityEventRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all ServiceQualityEvent records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllServiceQualityEventsQuery()));
        }

        /// <summary>
        /// Gets ServiceQualityEvent by ID
        /// </summary>
        /// <param name="id">The ID of the ServiceQualityEvent to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetServiceQualityEventById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetServiceQualityEventByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific servicequalityevent by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetServiceQualityEventReferences(Int32 id)
        {
          var references = (await _context.GetServiceQualityEventReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered ServiceQualityEvent data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetServiceQualityEvent([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetServiceQualityEventQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered ServiceQualityEventListProfile data
        /// </summary>
        [HttpPost("servicequalityeventlistprofile")]
        public async Task<IActionResult> GetServiceQualityEventListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetServiceQualityEventListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new ServiceQualityEvent
        /// </summary>
        [HttpPost("/servicequalityevent")]
        public async Task<IActionResult> CreateServiceQualityEvent([FromBody] ServiceQualityEventModel servicequalityevent)
        {
            return Ok(await _mediator.Send(new CreateServiceQualityEventCommand(servicequalityevent)));
        }

        /// <summary>
        /// Updates a ServiceQualityEvent
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateServiceQualityEvent([FromBody] ServiceQualityEventModel servicequalityevent)
        {
            return Ok(await _mediator.Send(new UpdateServiceQualityEventCommand(servicequalityevent)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a ServiceQualityEvent by ID
        /// </summary>
        /// <param name="id">ServiceQualityEvent ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteServiceQualityEventCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates ServiceQualityEvent for ServiceQualityEventForm form
        /// </summary>
        [HttpPost("/forms/servicequalityeventform")]
        public async Task<CreationResponseModel<Int32>> CreateServiceQualityEventForm([FromBody] ServiceQualityEventCardViewProfileDTO servicequalityevent)
        {

            return await _mediator.Send(new CreateServiceQualityEventFormCommand(servicequalityevent));
        }

        /// <summary>
        /// Updates ServiceQualityEvent for ServiceQualityEventForm form
        /// </summary>
        [HttpPut("/forms/servicequalityeventform")]
        public async Task<CreationResponseModel<Int32>> UpdateServiceQualityEventForm([FromBody] ServiceQualityEventCardViewProfileDTO servicequalityevent)
        {

            return await _mediator.Send(new UpdateServiceQualityEventFormCommand(servicequalityevent));
        }

        #endregion


    }
}
