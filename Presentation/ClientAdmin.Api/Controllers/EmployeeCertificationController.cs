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
using Entities.Models.EmployeeCertification;
using BusinessRule.EmployeeCertification;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.EmployeeCertification.Queries;
using Application.Modules.EmployeeCertification.Commands;
using DTOs.EmployeeCertification;
using DTOs.EmployeeCertification.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing EmployeeCertification operations
    /// </summary>
    [Route("employeecertifications")]
    [ApiController]
    public class EmployeeCertificationController(IEmployeeCertification context, EmployeeCertificationRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IEmployeeCertification _context = context;
        private readonly EmployeeCertificationRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all EmployeeCertification records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllEmployeeCertificationsQuery()));
        }

        /// <summary>
        /// Gets EmployeeCertification by ID
        /// </summary>
        /// <param name="id">The ID of the EmployeeCertification to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeCertificationById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetEmployeeCertificationByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific employeecertification by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetEmployeeCertificationReferences(Int32 id)
        {
          var references = (await _context.GetEmployeeCertificationReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered EmployeeCertification data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetEmployeeCertification([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeeCertificationQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered EmployeeCertificationListProfile data
        /// </summary>
        [HttpPost("employeecertificationlistprofile")]
        public async Task<IActionResult> GetEmployeeCertificationListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeeCertificationListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new EmployeeCertification
        /// </summary>
        [HttpPost("/employeecertification")]
        public async Task<IActionResult> CreateEmployeeCertification([FromBody] EmployeeCertificationModel employeecertification)
        {
            return Ok(await _mediator.Send(new CreateEmployeeCertificationCommand(employeecertification)));
        }

        /// <summary>
        /// Updates a EmployeeCertification
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateEmployeeCertification([FromBody] EmployeeCertificationModel employeecertification)
        {
            return Ok(await _mediator.Send(new UpdateEmployeeCertificationCommand(employeecertification)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a EmployeeCertification by ID
        /// </summary>
        /// <param name="id">EmployeeCertification ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteEmployeeCertificationCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates EmployeeCertification for EmployeeCertificationForm form
        /// </summary>
        [HttpPost("/forms/employeecertificationform")]
        public async Task<CreationResponseModel<Int32>> CreateEmployeeCertificationForm([FromBody] EmployeeCertificationCardViewProfileDTO employeecertification)
        {

            return await _mediator.Send(new CreateEmployeeCertificationFormCommand(employeecertification));
        }

        /// <summary>
        /// Updates EmployeeCertification for EmployeeCertificationForm form
        /// </summary>
        [HttpPut("/forms/employeecertificationform")]
        public async Task<CreationResponseModel<Int32>> UpdateEmployeeCertificationForm([FromBody] EmployeeCertificationCardViewProfileDTO employeecertification)
        {

            return await _mediator.Send(new UpdateEmployeeCertificationFormCommand(employeecertification));
        }

        #endregion


    }
}
