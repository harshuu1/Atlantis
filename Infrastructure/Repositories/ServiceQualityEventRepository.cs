using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ServiceQualityEvent;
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
using Application.Modules.ServiceQualityEvent.Queries;
using Entities.Models.Auth;

using DTOs.ServiceQualityEvent.List;
using Services.Helper;
namespace Repositories
{
    public class ServiceQualityEventRepository(DbContext context, UserInfo userInfo) : IServiceQualityEvent
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ServiceQualityEventModel?> GetServiceQualityEventById(Int32  servicequalityevent)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ServiceQualityEventSQLQuery.GetById, "ServiceQualityEvent", userPlantId) : ServiceQualityEventSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ServiceQualityEventModel?>(sqlById, new { Id = servicequalityevent, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ServiceQualityEventModel>> GetAllServiceQualityEvent()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ServiceQualityEventSQLQuery.Get, "ServiceQualityEvent", userPlantId) : ServiceQualityEventSQLQuery.Get;
               var result= await connection.QueryAsync<ServiceQualityEventModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetServiceQualityEvent(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ServiceQualityEvent.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["SqCategoryId_IncidentCategory"] = "IncidentCategory_alias3.CategoryName",
                ["RootCauseId_RootCauseFactor"] = "RootCauseFactor_alias4.FactorName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ServiceQualityEvent].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ServiceQualityEventSQLQuery.BaseQuery,
                ServiceQualityEventSQLQuery.CountQuery,
                orderBy: "ServiceQualityEvent.Id",
                tableAlias: "ServiceQualityEvent",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ServiceQualityEventModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetServiceQualityEvent_ServiceQualityEventListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ServiceQualityEvent.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["SqCategoryId_IncidentCategory"] = "IncidentCategory_alias3.CategoryName",
                ["RootCauseId_RootCauseFactor"] = "RootCauseFactor_alias4.FactorName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ServiceQualityEvent].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ServiceQualityEventSQLQuery.BaseQuery_ServiceQualityEventListProfile,
                ServiceQualityEventSQLQuery.CountQuery_ServiceQualityEventListProfile,
                orderBy: "ServiceQualityEvent.Id",
                tableAlias: "ServiceQualityEvent",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ServiceQualityEventListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateServiceQualityEvent(ServiceQualityEventModel servicequalityevent)
        {
            servicequalityevent.CREATEDBY = _userInfo.UserId;
            servicequalityevent.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(servicequalityevent, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ServiceQualityEventSQLQuery.Create, servicequalityevent);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ServiceQualityEvent" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateServiceQualityEvent(ServiceQualityEventModel servicequalityevent)
        {
            servicequalityevent.MODIFIEDBY = _userInfo.UserId;
            servicequalityevent.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ServiceQualityEventSQLQuery.GetById, "ServiceQualityEvent", userPlantId), new { Id = servicequalityevent.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(servicequalityevent, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ServiceQualityEventSQLQuery.Update, servicequalityevent);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = servicequalityevent.ID,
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

        public async Task<bool> DeleteServiceQualityEvent(Int32 servicequalityevent)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ServiceQualityEventSQLQuery.Delete, "", userPlantId) : ServiceQualityEventSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = servicequalityevent, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ServiceQualityEventForm
        public async Task<CreationResponseModel<Int32>> CreateServiceQualityEventForm(ServiceQualityEventModel servicequalityevent)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(servicequalityevent, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ServiceQualityEventSQLQuery.CreateServiceQualityEventForm, servicequalityevent);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateServiceQualityEventForm(ServiceQualityEventModel servicequalityevent)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ServiceQualityEventSQLQuery.GetById, "ServiceQualityEvent", userPlantId), new { Id = servicequalityevent.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(servicequalityevent, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ServiceQualityEventSQLQuery.UpdateServiceQualityEventForm, servicequalityevent);
             return new CreationResponseModel<Int32>{Id=servicequalityevent.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<ServiceQualityEventReferenceResponse>> GetServiceQualityEventDocumentReferencesAsync(Int32 servicequalityeventId)
        {
            using var connection = _context.CreateConnection();

            var response = new ServiceQualityEventReferenceResponse()
            {
                ServiceQualityEventId = servicequalityeventId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ServiceQualityEventFormDocument", "ServiceQualityEventFormId", "ServiceQualityEventFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @servicequalityeventId";
            var refs = (await connection.QueryAsync<string>(sql, new { servicequalityeventId })).ToList();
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

            return new List<ServiceQualityEventReferenceResponse> { response };
        }
        public async Task<IEnumerable<ServiceQualityEventReferenceResponse>> GetServiceQualityEventReferencesAsync(Int32 servicequalityeventId)
        {
            var allResponses = new List<ServiceQualityEventReferenceResponse>();

            var documentResponses = await GetServiceQualityEventDocumentReferencesAsync(servicequalityeventId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
