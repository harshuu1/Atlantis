using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ChecklistQuestion;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.ChecklistQuestion.Queries;
using Entities.Models.Auth;

using DTOs.ChecklistQuestion.List;
using Services.Helper;
namespace Repositories
{
    public class ChecklistQuestionRepository(DbContext context, UserInfo userInfo) : IChecklistQuestion
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ChecklistQuestionModel?> GetChecklistQuestionById(Int32  checklistquestion)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ChecklistQuestionModel?>(ChecklistQuestionSQLQuery.GetById, new { Id = checklistquestion });


                return result;
        }
        public async Task<List<ChecklistQuestionModel>> GetAllChecklistQuestion()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ChecklistQuestionModel>(ChecklistQuestionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetChecklistQuestion(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChecklistQuestion.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChecklistQuestionSQLQuery.BaseQuery,
                ChecklistQuestionSQLQuery.CountQuery,
                orderBy: "ChecklistQuestion.Id",
                tableAlias: "ChecklistQuestion",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ChecklistQuestionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetChecklistQuestion_ChecklistQuestionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ChecklistQuestion.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ChecklistQuestionSQLQuery.BaseQuery_ChecklistQuestionListProfile,
                ChecklistQuestionSQLQuery.CountQuery_ChecklistQuestionListProfile,
                orderBy: "ChecklistQuestion.Id",
                tableAlias: "ChecklistQuestion",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ChecklistQuestionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateChecklistQuestion(ChecklistQuestionModel checklistquestion)
        {
            checklistquestion.CREATEDBY = _userInfo.UserId;
            checklistquestion.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ChecklistQuestionSQLQuery.Create, checklistquestion);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ChecklistQuestion" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateChecklistQuestion(ChecklistQuestionModel checklistquestion)
        {
            checklistquestion.MODIFIEDBY = _userInfo.UserId;
            checklistquestion.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ChecklistQuestionSQLQuery.Update, checklistquestion);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = checklistquestion.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteChecklistQuestion(Int32 checklistquestion)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ChecklistQuestionSQLQuery.Delete, new { Id = checklistquestion });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ChecklistQuestionForm
        public async Task<CreationResponseModel<Int32>> CreateChecklistQuestionForm(ChecklistQuestionModel checklistquestion)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ChecklistQuestionSQLQuery.CreateChecklistQuestionForm, checklistquestion);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateChecklistQuestionForm(ChecklistQuestionModel checklistquestion)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ChecklistQuestionSQLQuery.UpdateChecklistQuestionForm, checklistquestion);
             return new CreationResponseModel<Int32>{Id=checklistquestion.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<ChecklistQuestionReferenceResponse>> GetChecklistQuestionReferencesAsync(Int32 checklistquestionId)
        {
            var allResponses = new List<ChecklistQuestionReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
