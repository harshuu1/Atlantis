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
using Entities.Models.EquipmentRegistry;
using BusinessRule.EquipmentRegistry;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.EquipmentRegistry.Queries;
using Application.Modules.EquipmentRegistry.Commands;
using DTOs.EquipmentRegistry;
using DTOs.EquipmentRegistry.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing EquipmentRegistry operations
    /// </summary>
    [Route("equipmentregistrys")]
    [ApiController]
    public class EquipmentRegistryController(IEquipmentRegistry context, EquipmentRegistryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IEquipmentRegistry _context = context;
        private readonly EquipmentRegistryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all EquipmentRegistry records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllEquipmentRegistrysQuery()));
        }

        /// <summary>
        /// Gets EquipmentRegistry by ID
        /// </summary>
        /// <param name="id">The ID of the EquipmentRegistry to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEquipmentRegistryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetEquipmentRegistryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific equipmentregistry by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetEquipmentRegistryReferences(Int32 id)
        {
          var references = (await _context.GetEquipmentRegistryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered EquipmentRegistry data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetEquipmentRegistry([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEquipmentRegistryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered EquipmentRegistryListProfile data
        /// </summary>
        [HttpPost("equipmentregistrylistprofile")]
        public async Task<IActionResult> GetEquipmentRegistryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEquipmentRegistryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new EquipmentRegistry
        /// </summary>
        [HttpPost("/equipmentregistry")]
        public async Task<IActionResult> CreateEquipmentRegistry([FromBody] EquipmentRegistryModel equipmentregistry)
        {
            return Ok(await _mediator.Send(new CreateEquipmentRegistryCommand(equipmentregistry)));
        }

        /// <summary>
        /// Updates a EquipmentRegistry
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateEquipmentRegistry([FromBody] EquipmentRegistryModel equipmentregistry)
        {
            return Ok(await _mediator.Send(new UpdateEquipmentRegistryCommand(equipmentregistry)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a EquipmentRegistry by ID
        /// </summary>
        /// <param name="id">EquipmentRegistry ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteEquipmentRegistryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates EquipmentRegistry for EquipmentRegistryForm form
        /// </summary>
        [HttpPost("/forms/equipmentregistryform")]
        public async Task<CreationResponseModel<Int32>> CreateEquipmentRegistryForm([FromBody] EquipmentRegistryCardViewProfileDTO equipmentregistry)
        {

            return await _mediator.Send(new CreateEquipmentRegistryFormCommand(equipmentregistry));
        }

        /// <summary>
        /// Updates EquipmentRegistry for EquipmentRegistryForm form
        /// </summary>
        [HttpPut("/forms/equipmentregistryform")]
        public async Task<CreationResponseModel<Int32>> UpdateEquipmentRegistryForm([FromBody] EquipmentRegistryCardViewProfileDTO equipmentregistry)
        {

            return await _mediator.Send(new UpdateEquipmentRegistryFormCommand(equipmentregistry));
        }

        #endregion


    }
}
