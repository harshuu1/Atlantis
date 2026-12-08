using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.JourneyVehicle;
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
using Application.Modules.JourneyVehicle.Queries;
using Entities.Models.Auth;

using DTOs.JourneyVehicle.List;
using Services.Helper;
namespace Repositories
{
    public class JourneyVehicleRepository(DbContext context, UserInfo userInfo) : IJourneyVehicle
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<JourneyVehicleModel?> GetJourneyVehicleById(Int32  journeyvehicle)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyVehicleSQLQuery.GetById, "JourneyVehicle", userPlantId) : JourneyVehicleSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<JourneyVehicleModel?>(sqlById, new { Id = journeyvehicle, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<JourneyVehicleModel>> GetAllJourneyVehicle()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyVehicleSQLQuery.Get, "JourneyVehicle", userPlantId) : JourneyVehicleSQLQuery.Get;
               var result= await connection.QueryAsync<JourneyVehicleModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetJourneyVehicle(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "JourneyVehicle.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[JourneyVehicle].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                JourneyVehicleSQLQuery.BaseQuery,
                JourneyVehicleSQLQuery.CountQuery,
                orderBy: "JourneyVehicle.Id",
                tableAlias: "JourneyVehicle",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<JourneyVehicleModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetJourneyVehicle_JourneyVehicleListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "JourneyVehicle.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[JourneyVehicle].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                JourneyVehicleSQLQuery.BaseQuery_JourneyVehicleListProfile,
                JourneyVehicleSQLQuery.CountQuery_JourneyVehicleListProfile,
                orderBy: "JourneyVehicle.Id",
                tableAlias: "JourneyVehicle",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<JourneyVehicleListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateJourneyVehicle(JourneyVehicleModel journeyvehicle)
        {
            journeyvehicle.CREATEDBY = _userInfo.UserId;
            journeyvehicle.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(journeyvehicle, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(JourneyVehicleSQLQuery.Create, journeyvehicle);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create JourneyVehicle" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateJourneyVehicle(JourneyVehicleModel journeyvehicle)
        {
            journeyvehicle.MODIFIEDBY = _userInfo.UserId;
            journeyvehicle.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(JourneyVehicleSQLQuery.GetById, "JourneyVehicle", userPlantId), new { Id = journeyvehicle.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(journeyvehicle, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(JourneyVehicleSQLQuery.Update, journeyvehicle);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = journeyvehicle.ID,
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

        public async Task<bool> DeleteJourneyVehicle(Int32 journeyvehicle)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(JourneyVehicleSQLQuery.Delete, "", userPlantId) : JourneyVehicleSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = journeyvehicle, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for JourneyVehicleForm
        public async Task<CreationResponseModel<Int32>> CreateJourneyVehicleForm(JourneyVehicleModel journeyvehicle)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(journeyvehicle, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(JourneyVehicleSQLQuery.CreateJourneyVehicleForm, journeyvehicle);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateJourneyVehicleForm(JourneyVehicleModel journeyvehicle)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(JourneyVehicleSQLQuery.GetById, "JourneyVehicle", userPlantId), new { Id = journeyvehicle.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(journeyvehicle, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(JourneyVehicleSQLQuery.UpdateJourneyVehicleForm, journeyvehicle);
             return new CreationResponseModel<Int32>{Id=journeyvehicle.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<JourneyVehicleReferenceResponse>> GetJourneyVehicleAllControlReferencesAsync(Int32 journeyvehicleId)
         {
             using var connection = _context.CreateConnection();
             var response = new JourneyVehicleReferenceResponse
             {
                JourneyVehicleId = journeyvehicleId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("JourneyPlan","VehicleId","JourneyVehicle","RegistrationNo","Assigned Vehicle","JourneyPlanForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @journeyvehicleId";

               var values = (await connection.QueryAsync<string>(sql, new { journeyvehicleId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @journeyvehicleId";

               var values = (await connection.QueryAsync<string>(sql, new { journeyvehicleId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<JourneyVehicleReferenceResponse> { response };
         }
         private static void InitResponseBuckets(JourneyVehicleReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<JourneyVehicleReferenceResponse>> GetJourneyVehicleReferencesAsync(Int32 journeyvehicleId)
        {
            var allResponses = new List<JourneyVehicleReferenceResponse>();

            var checkboxResponses = await GetJourneyVehicleAllControlReferencesAsync(journeyvehicleId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetJourneyVehicleAllControlReferencesAsync(journeyvehicleId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
