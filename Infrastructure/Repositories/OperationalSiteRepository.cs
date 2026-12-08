using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.OperationalSite;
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
using Application.Modules.OperationalSite.Queries;
using Entities.Models.Auth;

using DTOs.OperationalSite.List;
using Services.Helper;
namespace Repositories
{
    public class OperationalSiteRepository(DbContext context, UserInfo userInfo) : IOperationalSite
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<OperationalSiteModel?> GetOperationalSiteById(Int32  operationalsite)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalSiteSQLQuery.GetById, "OperationalSite", userPlantId) : OperationalSiteSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<OperationalSiteModel?>(sqlById, new { Id = operationalsite, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<OperationalSiteModel>> GetAllOperationalSite()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalSiteSQLQuery.Get, "OperationalSite", userPlantId) : OperationalSiteSQLQuery.Get;
               var result= await connection.QueryAsync<OperationalSiteModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetOperationalSite(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "OperationalSite.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[OperationalSite].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                OperationalSiteSQLQuery.BaseQuery,
                OperationalSiteSQLQuery.CountQuery,
                orderBy: "OperationalSite.Id",
                tableAlias: "OperationalSite",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<OperationalSiteModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetOperationalSite_OperationalSiteListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "OperationalSite.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[OperationalSite].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                OperationalSiteSQLQuery.BaseQuery_OperationalSiteListProfile,
                OperationalSiteSQLQuery.CountQuery_OperationalSiteListProfile,
                orderBy: "OperationalSite.Id",
                tableAlias: "OperationalSite",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<OperationalSiteListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateOperationalSite(OperationalSiteModel operationalsite)
        {
            operationalsite.CREATEDBY = _userInfo.UserId;
            operationalsite.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(operationalsite, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(OperationalSiteSQLQuery.Create, operationalsite);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create OperationalSite" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateOperationalSite(OperationalSiteModel operationalsite)
        {
            operationalsite.MODIFIEDBY = _userInfo.UserId;
            operationalsite.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(OperationalSiteSQLQuery.GetById, "OperationalSite", userPlantId), new { Id = operationalsite.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(operationalsite, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(OperationalSiteSQLQuery.Update, operationalsite);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = operationalsite.ID,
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

        public async Task<bool> DeleteOperationalSite(Int32 operationalsite)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(OperationalSiteSQLQuery.Delete, "", userPlantId) : OperationalSiteSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = operationalsite, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for OperationalSiteForm
        public async Task<CreationResponseModel<Int32>> CreateOperationalSiteForm(OperationalSiteModel operationalsite)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(operationalsite, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(OperationalSiteSQLQuery.CreateOperationalSiteForm, operationalsite);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateOperationalSiteForm(OperationalSiteModel operationalsite)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(OperationalSiteSQLQuery.GetById, "OperationalSite", userPlantId), new { Id = operationalsite.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(operationalsite, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(OperationalSiteSQLQuery.UpdateOperationalSiteForm, operationalsite);
             return new CreationResponseModel<Int32>{Id=operationalsite.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<OperationalSiteReferenceResponse>> GetOperationalSiteAllControlReferencesAsync(Int32 operationalsiteId)
         {
             using var connection = _context.CreateConnection();
             var response = new OperationalSiteReferenceResponse
             {
                OperationalSiteId = operationalsiteId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("WorkLocation","SiteId","OperationalSite","SiteName","Operational Site","WorkLocationForm"),
               ("HseIncident","SiteId","OperationalSite","SiteName","Site / Rig","HseIncidentForm"),
               ("ServiceQualityEvent","SiteId","OperationalSite","SiteName","Site / Rig","ServiceQualityEventForm"),
               ("SafeTrackObservation","SiteId","OperationalSite","SiteName","Site / Rig","SafeTrackObservationForm"),
               ("ComplianceExecution","SiteId","OperationalSite","SiteName","Site / Rig","ComplianceExecutionForm"),
               ("PermitToWork","SiteId","OperationalSite","SiteName","Site / Rig","PermitToWorkForm"),
               ("RiskAssessment","SiteId","OperationalSite","SiteName","Site / Rig","RiskAssessmentForm"),
               ("FoodSafetyIncident","SiteId","OperationalSite","SiteName","Camp / Vessel","FoodSafetyIncidentForm"),
               ("TrainingSession","SiteId","OperationalSite","SiteName","Venue / Site","TrainingSessionForm"),
               ("EquipmentRegistry","SiteId","OperationalSite","SiteName","Assigned Site","EquipmentRegistryForm"),
               ("NonConformance","SiteId","OperationalSite","SiteName","Site / Rig","NonConformanceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("SystemNotification_TargetSites","OperationalSite","operationalsiteId","SystemNotification","SiteName","Target Sites","TargetSites","ID","SystemNotificationForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @operationalsiteId";

               var values = (await connection.QueryAsync<string>(sql, new { operationalsiteId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @operationalsiteId";

               var values = (await connection.QueryAsync<string>(sql, new { operationalsiteId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<OperationalSiteReferenceResponse> { response };
         }
         private static void InitResponseBuckets(OperationalSiteReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<OperationalSiteReferenceResponse>> GetOperationalSiteReferencesAsync(Int32 operationalsiteId)
        {
            var allResponses = new List<OperationalSiteReferenceResponse>();

            var checkboxResponses = await GetOperationalSiteAllControlReferencesAsync(operationalsiteId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetOperationalSiteAllControlReferencesAsync(operationalsiteId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
