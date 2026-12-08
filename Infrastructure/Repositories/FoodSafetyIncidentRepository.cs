using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FoodSafetyIncident;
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
using Application.Modules.FoodSafetyIncident.Queries;
using Entities.Models.Auth;

using DTOs.FoodSafetyIncident.List;
using Services.Helper;
namespace Repositories
{
    public class FoodSafetyIncidentRepository(DbContext context, UserInfo userInfo) : IFoodSafetyIncident
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FoodSafetyIncidentModel?> GetFoodSafetyIncidentById(Int32  foodsafetyincident)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FoodSafetyIncidentSQLQuery.GetById, "FoodSafetyIncident", userPlantId) : FoodSafetyIncidentSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<FoodSafetyIncidentModel?>(sqlById, new { Id = foodsafetyincident, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<FoodSafetyIncidentModel>> GetAllFoodSafetyIncident()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FoodSafetyIncidentSQLQuery.Get, "FoodSafetyIncident", userPlantId) : FoodSafetyIncidentSQLQuery.Get;
               var result= await connection.QueryAsync<FoodSafetyIncidentModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetFoodSafetyIncident(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FoodSafetyIncident.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FoodSafetyIncident].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FoodSafetyIncidentSQLQuery.BaseQuery,
                FoodSafetyIncidentSQLQuery.CountQuery,
                orderBy: "FoodSafetyIncident.Id",
                tableAlias: "FoodSafetyIncident",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FoodSafetyIncidentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFoodSafetyIncident_FoodSafetyIncidentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FoodSafetyIncident.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FoodSafetyIncident].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FoodSafetyIncidentSQLQuery.BaseQuery_FoodSafetyIncidentListProfile,
                FoodSafetyIncidentSQLQuery.CountQuery_FoodSafetyIncidentListProfile,
                orderBy: "FoodSafetyIncident.Id",
                tableAlias: "FoodSafetyIncident",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FoodSafetyIncidentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFoodSafetyIncident(FoodSafetyIncidentModel foodsafetyincident)
        {
            foodsafetyincident.CREATEDBY = _userInfo.UserId;
            foodsafetyincident.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(foodsafetyincident, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FoodSafetyIncidentSQLQuery.Create, foodsafetyincident);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FoodSafetyIncident" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFoodSafetyIncident(FoodSafetyIncidentModel foodsafetyincident)
        {
            foodsafetyincident.MODIFIEDBY = _userInfo.UserId;
            foodsafetyincident.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FoodSafetyIncidentSQLQuery.GetById, "FoodSafetyIncident", userPlantId), new { Id = foodsafetyincident.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(foodsafetyincident, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FoodSafetyIncidentSQLQuery.Update, foodsafetyincident);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = foodsafetyincident.ID,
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

        public async Task<bool> DeleteFoodSafetyIncident(Int32 foodsafetyincident)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FoodSafetyIncidentSQLQuery.Delete, "", userPlantId) : FoodSafetyIncidentSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = foodsafetyincident, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FoodSafetyIncidentForm
        public async Task<CreationResponseModel<Int32>> CreateFoodSafetyIncidentForm(FoodSafetyIncidentModel foodsafetyincident)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(foodsafetyincident, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(FoodSafetyIncidentSQLQuery.CreateFoodSafetyIncidentForm, foodsafetyincident);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFoodSafetyIncidentForm(FoodSafetyIncidentModel foodsafetyincident)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FoodSafetyIncidentSQLQuery.GetById, "FoodSafetyIncident", userPlantId), new { Id = foodsafetyincident.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(foodsafetyincident, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(FoodSafetyIncidentSQLQuery.UpdateFoodSafetyIncidentForm, foodsafetyincident);
             return new CreationResponseModel<Int32>{Id=foodsafetyincident.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<FoodSafetyIncidentReferenceResponse>> GetFoodSafetyIncidentDocumentReferencesAsync(Int32 foodsafetyincidentId)
        {
            using var connection = _context.CreateConnection();

            var response = new FoodSafetyIncidentReferenceResponse()
            {
                FoodSafetyIncidentId = foodsafetyincidentId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("FoodSafetyIncidentFormDocument", "FoodSafetyIncidentFormId", "FoodSafetyIncidentFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @foodsafetyincidentId";
            var refs = (await connection.QueryAsync<string>(sql, new { foodsafetyincidentId })).ToList();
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

            return new List<FoodSafetyIncidentReferenceResponse> { response };
        }
        public async Task<IEnumerable<FoodSafetyIncidentReferenceResponse>> GetFoodSafetyIncidentReferencesAsync(Int32 foodsafetyincidentId)
        {
            var allResponses = new List<FoodSafetyIncidentReferenceResponse>();

            var documentResponses = await GetFoodSafetyIncidentDocumentReferencesAsync(foodsafetyincidentId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetFoodSafetyIncidentParentChildReferencesAsync(foodsafetyincidentId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<FoodSafetyIncidentReferenceResponse>> GetFoodSafetyIncidentParentChildReferencesAsync(Int32 foodsafetyincidentId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new FoodSafetyIncidentReferenceResponse()
              {
                  ParentIdColumn = foodsafetyincidentId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = foodsafetyincidentId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                   if (!records.Any())
                       continue;

                   response.HasChildReferences = true;
                   if (!response.ChildTableNames.Contains(cleanFormName))
                       response.ChildTableNames.Add(cleanFormName);

                   response.DisplayColumnByTable.TryAdd(cleanFormName, child.UiDisplayName);
                   response.NamesByTable.TryAdd(cleanFormName, new List<string>());
                   response.NamesByTable[cleanFormName].AddRange(records);

                   if (!showAll && response.NamesByTable[cleanFormName].Count > 3)
                   {
                      int remaining = response.NamesByTable[cleanFormName].Count - 3;
                      response.MoreCountByTable[cleanFormName] = remaining;
                      response.MoreCountByTable[cleanFormName] = remaining;

                      var visible = response.NamesByTable[cleanFormName].Take(3).ToList();
                      visible.Add($"+{remaining} more...");
                      response.NamesByTable[cleanFormName] = visible;
                   }
               }
         return new List<FoodSafetyIncidentReferenceResponse> { response };
      }

    #endregion
    }
}
