using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.JourneyPlan;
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
using Application.Modules.JourneyPlan.Queries;
using Entities.Models.Auth;

using DTOs.JourneyPlan.List;
using Services.Helper;
namespace Repositories
{
    public class JourneyPlanRepository(DbContext context, UserInfo userInfo) : IJourneyPlan
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<JourneyPlanModel?> GetJourneyPlanById(Int32  journeyplan)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyPlanSQLQuery.GetById, "JourneyPlan", userPlantId) : JourneyPlanSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<JourneyPlanModel?>(sqlById, new { Id = journeyplan, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<JourneyPlanModel>> GetAllJourneyPlan()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyPlanSQLQuery.Get, "JourneyPlan", userPlantId) : JourneyPlanSQLQuery.Get;
               var result= await connection.QueryAsync<JourneyPlanModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetJourneyPlan(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "JourneyPlan.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["VehicleId_JourneyVehicle"] = "JourneyVehicle_alias2.RegistrationNo",
                ["PrimaryDriverEmpId_Employee"] = "Employee_alias3.FirstName",
                ["DestinationManagerEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[JourneyPlan].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                JourneyPlanSQLQuery.BaseQuery,
                JourneyPlanSQLQuery.CountQuery,
                orderBy: "JourneyPlan.Id",
                tableAlias: "JourneyPlan",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<JourneyPlanModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetJourneyPlan_JourneyPlanListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "JourneyPlan.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["VehicleId_JourneyVehicle"] = "JourneyVehicle_alias2.RegistrationNo",
                ["PrimaryDriverEmpId_Employee"] = "Employee_alias3.FirstName",
                ["DestinationManagerEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[JourneyPlan].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                JourneyPlanSQLQuery.BaseQuery_JourneyPlanListProfile,
                JourneyPlanSQLQuery.CountQuery_JourneyPlanListProfile,
                orderBy: "JourneyPlan.Id",
                tableAlias: "JourneyPlan",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<JourneyPlanListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateJourneyPlan(JourneyPlanModel journeyplan)
        {
            journeyplan.CREATEDBY = _userInfo.UserId;
            journeyplan.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(journeyplan, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(JourneyPlanSQLQuery.Create, journeyplan);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create JourneyPlan" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateJourneyPlan(JourneyPlanModel journeyplan)
        {
            journeyplan.MODIFIEDBY = _userInfo.UserId;
            journeyplan.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(JourneyPlanSQLQuery.GetById, "JourneyPlan", userPlantId), new { Id = journeyplan.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(journeyplan, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(JourneyPlanSQLQuery.Update, journeyplan);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = journeyplan.ID,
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

        public async Task<bool> DeleteJourneyPlan(Int32 journeyplan)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyPlanSQLQuery.Delete, "", userPlantId) : JourneyPlanSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = journeyplan, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for JourneyPlanForm
        public async Task<CreationResponseModel<Int32>> CreateJourneyPlanForm(JourneyPlanModel journeyplan)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(journeyplan, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(JourneyPlanSQLQuery.CreateJourneyPlanForm, journeyplan);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateJourneyPlanForm(JourneyPlanModel journeyplan)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(JourneyPlanSQLQuery.GetById, "JourneyPlan", userPlantId), new { Id = journeyplan.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(journeyplan, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(JourneyPlanSQLQuery.UpdateJourneyPlanForm, journeyplan);
             return new CreationResponseModel<Int32>{Id=journeyplan.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<JourneyPlanReferenceResponse>> GetJourneyPlanDocumentReferencesAsync(Int32 journeyplanId)
        {
            using var connection = _context.CreateConnection();

            var response = new JourneyPlanReferenceResponse()
            {
                JourneyPlanId = journeyplanId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("JourneyPlanFormDocument", "JourneyPlanFormId", "JourneyPlanFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @journeyplanId";
            var refs = (await connection.QueryAsync<string>(sql, new { journeyplanId })).ToList();
            if (!refs.Any())
              continue;

                response.HasChildReferences = true;
                response.ChildTableNames.Add(map.FormName);
                var visible = refs.Take(3).ToList();
                 var remaining = refs.Count - visible.Count;
                if (remaining > 0)
                {
                     visible.Add($"+{remaining} more...");
                     response.MoreCountByTable[map.FormName] = remaining;
                }
                response.NamesByTable[map.FormName] = visible;
                response.DocumentName.AddRange(visible);
            }

            return new List<JourneyPlanReferenceResponse> { response };
        }
        public async Task<IEnumerable<JourneyPlanReferenceResponse>> GetJourneyPlanReferencesAsync(Int32 journeyplanId)
        {
            var allResponses = new List<JourneyPlanReferenceResponse>();

            var documentResponses = await GetJourneyPlanDocumentReferencesAsync(journeyplanId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
