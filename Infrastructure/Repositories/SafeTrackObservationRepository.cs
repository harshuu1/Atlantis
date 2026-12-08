using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.SafeTrackObservation;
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
using Application.Modules.SafeTrackObservation.Queries;
using Entities.Models.Auth;

using DTOs.SafeTrackObservation.List;
using Services.Helper;
namespace Repositories
{
    public class SafeTrackObservationRepository(DbContext context, UserInfo userInfo) : ISafeTrackObservation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region SafeTrackObservation_ObservationTypes Mapping Methods

        public async Task DeleteSafeTrackObservation_ObservationTypesMappingsBySafeTrackObservationId(Int32 safetrackobservationId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(SafeTrackObservationSQLQuery.DeleteSafeTrackObservation_ObservationTypesMappingsBySafeTrackObservationId, new { SafeTrackObservationID = safetrackobservationId });
        }

        public async Task SaveSafeTrackObservation_ObservationTypesMappings(List<SafeTrackObservation_ObservationTypesModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(SafeTrackObservationSQLQuery.InsertSafeTrackObservation_ObservationTypesMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<SafeTrackObservationModel?> GetSafeTrackObservationById(Int32  safetrackobservation)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafeTrackObservationSQLQuery.GetById, "SafeTrackObservation", userPlantId) : SafeTrackObservationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<SafeTrackObservationModel?>(sqlById, new { Id = safetrackobservation, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<SafeTrackObservationModel>> GetAllSafeTrackObservation()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafeTrackObservationSQLQuery.Get, "SafeTrackObservation", userPlantId) : SafeTrackObservationSQLQuery.Get;
               var result= await connection.QueryAsync<SafeTrackObservationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetSafeTrackObservation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SafeTrackObservation.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["ObserverEmpId_Employee"] = "Employee_alias4.FirstName",
                ["ObsCategoryId_ObservationCategory"] = "ObservationCategory_alias5.ObsCategoryName",
                ["ObservationTypes_ObservationCategory"] = "ObservationTypes_t_values.ObservationTypes_t",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[SafeTrackObservation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SafeTrackObservationSQLQuery.BaseQuery,
                SafeTrackObservationSQLQuery.CountQuery,
                orderBy: "SafeTrackObservation.Id",
                tableAlias: "SafeTrackObservation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<SafeTrackObservationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetSafeTrackObservation_SafeTrackObservationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SafeTrackObservation.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["ObserverEmpId_Employee"] = "Employee_alias4.FirstName",
                ["ObsCategoryId_ObservationCategory"] = "ObservationCategory_alias5.ObsCategoryName",
                ["ObservationTypes_ObservationCategory"] = "ObservationTypes_t_values.ObservationTypes_t",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[SafeTrackObservation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SafeTrackObservationSQLQuery.BaseQuery_SafeTrackObservationListProfile,
                SafeTrackObservationSQLQuery.CountQuery_SafeTrackObservationListProfile,
                orderBy: "SafeTrackObservation.Id",
                tableAlias: "SafeTrackObservation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<SafeTrackObservationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateSafeTrackObservation(SafeTrackObservationModel safetrackobservation)
        {
            safetrackobservation.CREATEDBY = _userInfo.UserId;
            safetrackobservation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(safetrackobservation, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(SafeTrackObservationSQLQuery.Create, safetrackobservation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create SafeTrackObservation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateSafeTrackObservation(SafeTrackObservationModel safetrackobservation)
        {
            safetrackobservation.MODIFIEDBY = _userInfo.UserId;
            safetrackobservation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(SafeTrackObservationSQLQuery.GetById, "SafeTrackObservation", userPlantId), new { Id = safetrackobservation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(safetrackobservation, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(SafeTrackObservationSQLQuery.Update, safetrackobservation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = safetrackobservation.ID,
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

        public async Task<bool> DeleteSafeTrackObservation(Int32 safetrackobservation)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafeTrackObservationSQLQuery.Delete, "", userPlantId) : SafeTrackObservationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = safetrackobservation, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for SafeTrackObservationForm
        public async Task<CreationResponseModel<Int32>> CreateSafeTrackObservationForm(SafeTrackObservationModel safetrackobservation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(safetrackobservation, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(SafeTrackObservationSQLQuery.CreateSafeTrackObservationForm, safetrackobservation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateSafeTrackObservationForm(SafeTrackObservationModel safetrackobservation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(SafeTrackObservationSQLQuery.GetById, "SafeTrackObservation", userPlantId), new { Id = safetrackobservation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(safetrackobservation, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(SafeTrackObservationSQLQuery.UpdateSafeTrackObservationForm, safetrackobservation);
             return new CreationResponseModel<Int32>{Id=safetrackobservation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<SafeTrackObservationReferenceResponse>> GetSafeTrackObservationDocumentReferencesAsync(Int32 safetrackobservationId)
        {
            using var connection = _context.CreateConnection();

            var response = new SafeTrackObservationReferenceResponse()
            {
                SafeTrackObservationId = safetrackobservationId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("SafeTrackObservationFormDocument", "SafeTrackObservationFormId", "SafeTrackObservationFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @safetrackobservationId";
            var refs = (await connection.QueryAsync<string>(sql, new { safetrackobservationId })).ToList();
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

            return new List<SafeTrackObservationReferenceResponse> { response };
        }
        public async Task<IEnumerable<SafeTrackObservationReferenceResponse>> GetSafeTrackObservationReferencesAsync(Int32 safetrackobservationId)
        {
            var allResponses = new List<SafeTrackObservationReferenceResponse>();

            var documentResponses = await GetSafeTrackObservationDocumentReferencesAsync(safetrackobservationId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
