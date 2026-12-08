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
using Entities.Models.TrainingCourse;
using BusinessRule.TrainingCourse;
using Interfaces;
using Dapper;
using Services;
using System.Net;
using System.IdentityModel.Tokens.Jwt;
using Serilog;
using System.Reflection;
using MediatR;
using Application.Modules.TrainingCourse.Queries;
using Application.Modules.TrainingCourse.Commands;
using DTOs.TrainingCourse;
using DTOs.TrainingCourse.CardView;

namespace ClientAdmin.Api.Controllers
{
    /// <summary>
    /// Controller for managing TrainingCourse operations
    /// </summary>
    [Route("trainingcourses")]
    [ApiController]
    public class TrainingCourseController(ITrainingCourse context, TrainingCourseRule rule, IConfiguration configuration, MailService mailService, IWebHostEnvironment env, IMediator mediator,  IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        #region MEMBER VARIABLE

        private readonly ITrainingCourse _context = context;
        private readonly TrainingCourseRule _rule = rule;
        private readonly MailService _mailService = mailService;
        private readonly IWebHostEnvironment _env = env;
        private readonly IMediator _mediator = mediator;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        #endregion

        #region GET
        /// <summary>
        /// Retrieves all TrainingCourse records
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetAllTrainingCoursesQuery()));
        }

        /// <summary>
        /// Gets TrainingCourse by ID
        /// </summary>
        /// <param name="id">The ID of the TrainingCourse to retrieve</param>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTrainingCourseById(Int32 id)
        {
            return Ok(await _mediator.Send(new GetTrainingCourseByIdQuery(id)));
        }

        /// <summary>
        /// Gets all references for a specific trainingcourse by ID.
        /// </summary>
        [HttpGet("{id}/usage")]
        public async Task<IActionResult> GetTrainingCourseReferences(Int32 id)
        {
          var references = (await _context.GetTrainingCourseReferencesAsync(id)).ToList();

           if (references.Any(r => r.HasChildReferences))
           {
              return Ok(new { message = "Cannot Delete Item :", references });
           }

           return Ok(references);
        }

        #endregion 

        #region POST & PUT

        /// <summary>
        /// Retrieves filtered TrainingCourse data
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> GetTrainingCourse([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingCourseQuery(request)));
        }
        /// <summary>
        /// Retrieves filtered TrainingCourseListProfile data
        /// </summary>
        [HttpPost("trainingcourselistprofile")]
        public async Task<IActionResult> GetTrainingCourseListProfile([FromBody] Request request)
        {
            return Ok(await _mediator.Send(new GetTrainingCourseListProfileQuery(request)));
        }


        /// <summary>
        /// Creates a new TrainingCourse
        /// </summary>
        [HttpPost("/trainingcourse")]
        public async Task<IActionResult> CreateTrainingCourse([FromBody] TrainingCourseModel trainingcourse)
        {
            return Ok(await _mediator.Send(new CreateTrainingCourseCommand(trainingcourse)));
        }

        /// <summary>
        /// Updates a TrainingCourse
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> UpdateTrainingCourse([FromBody] TrainingCourseModel trainingcourse)
        {
            return Ok(await _mediator.Send(new UpdateTrainingCourseCommand(trainingcourse)));
        }

        #endregion 

        #region DELETE

        /// <summary>
        /// Deletes a TrainingCourse by ID
        /// </summary>
        /// <param name="id">TrainingCourse ID to delete</param>
        [HttpDelete("{id}")]
        public async Task<bool> Delete(Int32 id)
        {
            return await _mediator.Send(new DeleteTrainingCourseCommand(id));
        }

        #endregion 

        #region Form Methods

        /// <summary>
        /// Creates TrainingCourse for TrainingCourseForm form
        /// </summary>
        [HttpPost("/forms/trainingcourseform")]
        public async Task<CreationResponseModel<Int32>> CreateTrainingCourseForm([FromBody] TrainingCourseCardViewProfileDTO trainingcourse)
        {

            return await _mediator.Send(new CreateTrainingCourseFormCommand(trainingcourse));
        }

        /// <summary>
        /// Updates TrainingCourse for TrainingCourseForm form
        /// </summary>
        [HttpPut("/forms/trainingcourseform")]
        public async Task<CreationResponseModel<Int32>> UpdateTrainingCourseForm([FromBody] TrainingCourseCardViewProfileDTO trainingcourse)
        {

            return await _mediator.Send(new UpdateTrainingCourseFormCommand(trainingcourse));
        }

        #endregion


    }
}
