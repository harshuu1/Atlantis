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
using Entities.Models.Employee;
using BusinessRule.Employee;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.Employee.Queries;
using Application.Modules.Employee.Commands;
using DTOs.Employee;
using DTOs.Employee.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing Employee operations
    /// </summary>
    [Route("employees")]
    [ApiController]
    public class EmployeeController(IEmployee context, EmployeeRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IEmployee _context = context;
        private readonly EmployeeRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all Employee records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllEmployeesQuery()));
        }

        /// <summary>
        /// Gets Employee by ID
        /// </summary>
        /// <param name="id">The ID of the Employee to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetEmployeeByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific employee by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetEmployeeReferences(Int32 id)
        {
          var references = (await _context.GetEmployeeReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered Employee data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetEmployee([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeeQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered EmployeeListProfile data
        /// </summary>
        [HttpPost("employeelistprofile")]
        public async Task<IActionResult> GetEmployeeListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEmployeeListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new Employee
        /// </summary>
        [HttpPost("/employee")]
        public async Task<IActionResult> CreateEmployee([FromBody] EmployeeModel employee)
        {
            return Ok(await _mediator.Send(new CreateEmployeeCommand(employee)));
        }

        /// <summary>
        /// Updates a Employee
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] EmployeeModel employee)
        {
            return Ok(await _mediator.Send(new UpdateEmployeeCommand(employee)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a Employee by ID
        /// </summary>
        /// <param name="id">Employee ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteEmployeeCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates Employee for EmployeeMasterForm form
        /// </summary>
        [HttpPost("/forms/employeemasterform")]
        public async Task<CreationResponseModel<Int32>> CreateEmployeeMasterForm([FromBody] EmployeeCardViewProfileDTO employee)
        {

            return await _mediator.Send(new CreateEmployeeMasterFormCommand(employee));
        }

        /// <summary>
        /// Updates Employee for EmployeeMasterForm form
        /// </summary>
        [HttpPut("/forms/employeemasterform")]
        public async Task<CreationResponseModel<Int32>> UpdateEmployeeMasterForm([FromBody] EmployeeCardViewProfileDTO employee)
        {

            return await _mediator.Send(new UpdateEmployeeMasterFormCommand(employee));
        }

        #endregion


    }
}
