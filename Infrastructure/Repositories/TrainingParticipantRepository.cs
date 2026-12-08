using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingParticipant;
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
using Application.Modules.TrainingParticipant.Queries;
using Entities.Models.Auth;

using DTOs.TrainingParticipant.List;
using Services.Helper;
namespace Repositories
{
    public class TrainingParticipantRepository(DbContext context, UserInfo userInfo) : ITrainingParticipant
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TrainingParticipantModel?> GetTrainingParticipantById(Int32  trainingparticipant)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<TrainingParticipantModel?>(TrainingParticipantSQLQuery.GetById, new { Id = trainingparticipant });


                return result;
        }
        public async Task<List<TrainingParticipantModel>> GetAllTrainingParticipant()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<TrainingParticipantModel>(TrainingParticipantSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetTrainingParticipant(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingParticipant.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingParticipantSQLQuery.BaseQuery,
                TrainingParticipantSQLQuery.CountQuery,
                orderBy: "TrainingParticipant.Id",
                tableAlias: "TrainingParticipant",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TrainingParticipantModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTrainingParticipant_TrainingParticipantListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingParticipant.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingParticipantSQLQuery.BaseQuery_TrainingParticipantListProfile,
                TrainingParticipantSQLQuery.CountQuery_TrainingParticipantListProfile,
                orderBy: "TrainingParticipant.Id",
                tableAlias: "TrainingParticipant",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TrainingParticipantListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTrainingParticipant(TrainingParticipantModel trainingparticipant)
        {
            trainingparticipant.CREATEDBY = _userInfo.UserId;
            trainingparticipant.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TrainingParticipantSQLQuery.Create, trainingparticipant);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TrainingParticipant" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTrainingParticipant(TrainingParticipantModel trainingparticipant)
        {
            trainingparticipant.MODIFIEDBY = _userInfo.UserId;
            trainingparticipant.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TrainingParticipantSQLQuery.Update, trainingparticipant);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = trainingparticipant.ID,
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

        public async Task<bool> DeleteTrainingParticipant(Int32 trainingparticipant)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(TrainingParticipantSQLQuery.Delete, new { Id = trainingparticipant });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TrainingParticipantForm
        public async Task<CreationResponseModel<Int32>> CreateTrainingParticipantForm(TrainingParticipantModel trainingparticipant)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingParticipantSQLQuery.CreateTrainingParticipantForm, trainingparticipant);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTrainingParticipantForm(TrainingParticipantModel trainingparticipant)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingParticipantSQLQuery.UpdateTrainingParticipantForm, trainingparticipant);
             return new CreationResponseModel<Int32>{Id=trainingparticipant.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<TrainingParticipantReferenceResponse>> GetTrainingParticipantReferencesAsync(Int32 trainingparticipantId)
        {
            var allResponses = new List<TrainingParticipantReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
