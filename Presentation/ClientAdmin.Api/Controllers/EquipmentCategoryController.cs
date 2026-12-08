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
using Entities.Models.EquipmentCategory;
using BusinessRule.EquipmentCategory;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.EquipmentCategory.Queries;
using Application.Modules.EquipmentCategory.Commands;
using DTOs.EquipmentCategory;
using DTOs.EquipmentCategory.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing EquipmentCategory operations
    /// </summary>
    [Route("equipmentcategorys")]
    [ApiController]
    public class EquipmentCategoryController(IEquipmentCategory context, EquipmentCategoryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IEquipmentCategory _context = context;
        private readonly EquipmentCategoryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all EquipmentCategory records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllEquipmentCategorysQuery()));
        }

        /// <summary>
        /// Gets EquipmentCategory by ID
        /// </summary>
        /// <param name="id">The ID of the EquipmentCategory to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEquipmentCategoryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetEquipmentCategoryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific equipmentcategory by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetEquipmentCategoryReferences(Int32 id)
        {
          var references = (await _context.GetEquipmentCategoryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered EquipmentCategory data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetEquipmentCategory([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEquipmentCategoryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered EquipmentCategoryListProfile data
        /// </summary>
        [HttpPost("equipmentcategorylistprofile")]
        public async Task<IActionResult> GetEquipmentCategoryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetEquipmentCategoryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new EquipmentCategory
        /// </summary>
        [HttpPost("/equipmentcategory")]
        public async Task<IActionResult> CreateEquipmentCategory([FromBody] EquipmentCategoryModel equipmentcategory)
        {
            return Ok(await _mediator.Send(new CreateEquipmentCategoryCommand(equipmentcategory)));
        }

        /// <summary>
        /// Updates a EquipmentCategory
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateEquipmentCategory([FromBody] EquipmentCategoryModel equipmentcategory)
        {
            return Ok(await _mediator.Send(new UpdateEquipmentCategoryCommand(equipmentcategory)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a EquipmentCategory by ID
        /// </summary>
        /// <param name="id">EquipmentCategory ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteEquipmentCategoryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates EquipmentCategory for EquipmentCategoryForm form
        /// </summary>
        [HttpPost("/forms/equipmentcategoryform")]
        public async Task<CreationResponseModel<Int32>> CreateEquipmentCategoryForm([FromBody] EquipmentCategoryCardViewProfileDTO equipmentcategory)
        {

            return await _mediator.Send(new CreateEquipmentCategoryFormCommand(equipmentcategory));
        }

        /// <summary>
        /// Updates EquipmentCategory for EquipmentCategoryForm form
        /// </summary>
        [HttpPut("/forms/equipmentcategoryform")]
        public async Task<CreationResponseModel<Int32>> UpdateEquipmentCategoryForm([FromBody] EquipmentCategoryCardViewProfileDTO equipmentcategory)
        {

            return await _mediator.Send(new UpdateEquipmentCategoryFormCommand(equipmentcategory));
        }

        #endregion


    }
}
