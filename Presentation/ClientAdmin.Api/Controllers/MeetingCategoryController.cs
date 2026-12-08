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
using Entities.Models.MeetingCategory;
using BusinessRule.MeetingCategory;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.MeetingCategory.Queries;
using Application.Modules.MeetingCategory.Commands;
using DTOs.MeetingCategory;
using DTOs.MeetingCategory.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing MeetingCategory operations
    /// </summary>
    [Route("meetingcategorys")]
    [ApiController]
    public class MeetingCategoryController(IMeetingCategory context, MeetingCategoryRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly IMeetingCategory _context = context;
        private readonly MeetingCategoryRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all MeetingCategory records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllMeetingCategorysQuery()));
        }

        /// <summary>
        /// Gets MeetingCategory by ID
        /// </summary>
        /// <param name="id">The ID of the MeetingCategory to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMeetingCategoryById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetMeetingCategoryByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific meetingcategory by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetMeetingCategoryReferences(Int32 id)
        {
          var references = (await _context.GetMeetingCategoryReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered MeetingCategory data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetMeetingCategory([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMeetingCategoryQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered MeetingCategoryListProfile data
        /// </summary>
        [HttpPost("meetingcategorylistprofile")]
        public async Task<IActionResult> GetMeetingCategoryListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetMeetingCategoryListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new MeetingCategory
        /// </summary>
        [HttpPost("/meetingcategory")]
        public async Task<IActionResult> CreateMeetingCategory([FromBody] MeetingCategoryModel meetingcategory)
        {
            return Ok(await _mediator.Send(new CreateMeetingCategoryCommand(meetingcategory)));
        }

        /// <summary>
        /// Updates a MeetingCategory
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateMeetingCategory([FromBody] MeetingCategoryModel meetingcategory)
        {
            return Ok(await _mediator.Send(new UpdateMeetingCategoryCommand(meetingcategory)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a MeetingCategory by ID
        /// </summary>
        /// <param name="id">MeetingCategory ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteMeetingCategoryCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates MeetingCategory for MeetingCategoryForm form
        /// </summary>
        [HttpPost("/forms/meetingcategoryform")]
        public async Task<CreationResponseModel<Int32>> CreateMeetingCategoryForm([FromBody] MeetingCategoryCardViewProfileDTO meetingcategory)
        {

            return await _mediator.Send(new CreateMeetingCategoryFormCommand(meetingcategory));
        }

        /// <summary>
        /// Updates MeetingCategory for MeetingCategoryForm form
        /// </summary>
        [HttpPut("/forms/meetingcategoryform")]
        public async Task<CreationResponseModel<Int32>> UpdateMeetingCategoryForm([FromBody] MeetingCategoryCardViewProfileDTO meetingcategory)
        {

            return await _mediator.Send(new UpdateMeetingCategoryFormCommand(meetingcategory));
        }

        #endregion


    }
}
