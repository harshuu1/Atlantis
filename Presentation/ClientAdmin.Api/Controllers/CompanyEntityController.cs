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
using Entities.Models.CompanyEntity;
using BusinessRule.CompanyEntity;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.CompanyEntity.Queries;
using Application.Modules.CompanyEntity.Commands;
using DTOs.CompanyEntity;
using DTOs.CompanyEntity.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing CompanyEntity operations
    /// </summary>
    [Route("companyentitys")]
    [ApiController]
    public class CompanyEntityController(ICompanyEntity context, CompanyEntityRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ICompanyEntity _context = context;
        private readonly CompanyEntityRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all CompanyEntity records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllCompanyEntitysQuery()));
        }

        /// <summary>
        /// Gets CompanyEntity by ID
        /// </summary>
        /// <param name="id">The ID of the CompanyEntity to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCompanyEntityById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetCompanyEntityByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific companyentity by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetCompanyEntityReferences(Int32 id)
        {
          var references = (await _context.GetCompanyEntityReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered CompanyEntity data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetCompanyEntity([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCompanyEntityQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered CompanyEntityListProfile data
        /// </summary>
        [HttpPost("companyentitylistprofile")]
        public async Task<IActionResult> GetCompanyEntityListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetCompanyEntityListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new CompanyEntity
        /// </summary>
        [HttpPost("/companyentity")]
        public async Task<IActionResult> CreateCompanyEntity([FromBody] CompanyEntityModel companyentity)
        {
            return Ok(await _mediator.Send(new CreateCompanyEntityCommand(companyentity)));
        }

        /// <summary>
        /// Updates a CompanyEntity
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateCompanyEntity([FromBody] CompanyEntityModel companyentity)
        {
            return Ok(await _mediator.Send(new UpdateCompanyEntityCommand(companyentity)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a CompanyEntity by ID
        /// </summary>
        /// <param name="id">CompanyEntity ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteCompanyEntityCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates CompanyEntity for CompanyEntityForm form
        /// </summary>
        [HttpPost("/forms/companyentityform")]
        public async Task<CreationResponseModel<Int32>> CreateCompanyEntityForm([FromBody] CompanyEntityCardViewProfileDTO companyentity)
        {

            return await _mediator.Send(new CreateCompanyEntityFormCommand(companyentity));
        }

        /// <summary>
        /// Updates CompanyEntity for CompanyEntityForm form
        /// </summary>
        [HttpPut("/forms/companyentityform")]
        public async Task<CreationResponseModel<Int32>> UpdateCompanyEntityForm([FromBody] CompanyEntityCardViewProfileDTO companyentity)
        {

            return await _mediator.Send(new UpdateCompanyEntityFormCommand(companyentity));
        }

        #endregion


    }
}
