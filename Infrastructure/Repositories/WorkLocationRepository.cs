using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.WorkLocation;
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
using Application.Modules.WorkLocation.Queries;
using Entities.Models.Auth;

using DTOs.WorkLocation.List;
using Services.Helper;
namespace Repositories
{
    public class WorkLocationRepository(DbContext context, UserInfo userInfo) : IWorkLocation
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<WorkLocationModel?> GetWorkLocationById(Int32  worklocation)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(WorkLocationSQLQuery.GetById, "WorkLocation", userPlantId) : WorkLocationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<WorkLocationModel?>(sqlById, new { Id = worklocation, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<WorkLocationModel>> GetAllWorkLocation()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(WorkLocationSQLQuery.Get, "WorkLocation", userPlantId) : WorkLocationSQLQuery.Get;
               var result= await connection.QueryAsync<WorkLocationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetWorkLocation(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "WorkLocation.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[WorkLocation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                WorkLocationSQLQuery.BaseQuery,
                WorkLocationSQLQuery.CountQuery,
                orderBy: "WorkLocation.Id",
                tableAlias: "WorkLocation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<WorkLocationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetWorkLocation_WorkLocationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "WorkLocation.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[WorkLocation].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                WorkLocationSQLQuery.BaseQuery_WorkLocationListProfile,
                WorkLocationSQLQuery.CountQuery_WorkLocationListProfile,
                orderBy: "WorkLocation.Id",
                tableAlias: "WorkLocation",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<WorkLocationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateWorkLocation(WorkLocationModel worklocation)
        {
            worklocation.CREATEDBY = _userInfo.UserId;
            worklocation.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(worklocation, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(WorkLocationSQLQuery.Create, worklocation);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create WorkLocation" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateWorkLocation(WorkLocationModel worklocation)
        {
            worklocation.MODIFIEDBY = _userInfo.UserId;
            worklocation.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(WorkLocationSQLQuery.GetById, "WorkLocation", userPlantId), new { Id = worklocation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(worklocation, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(WorkLocationSQLQuery.Update, worklocation);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = worklocation.ID,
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

        public async Task<bool> DeleteWorkLocation(Int32 worklocation)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(WorkLocationSQLQuery.Delete, "", userPlantId) : WorkLocationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = worklocation, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for WorkLocationForm
        public async Task<CreationResponseModel<Int32>> CreateWorkLocationForm(WorkLocationModel worklocation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(worklocation, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(WorkLocationSQLQuery.CreateWorkLocationForm, worklocation);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateWorkLocationForm(WorkLocationModel worklocation)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(WorkLocationSQLQuery.GetById, "WorkLocation", userPlantId), new { Id = worklocation.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(worklocation, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(WorkLocationSQLQuery.UpdateWorkLocationForm, worklocation);
             return new CreationResponseModel<Int32>{Id=worklocation.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<WorkLocationReferenceResponse>> GetWorkLocationAllControlReferencesAsync(Int32 worklocationId)
         {
             using var connection = _context.CreateConnection();
             var response = new WorkLocationReferenceResponse
             {
                WorkLocationId = worklocationId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HseIncident","WorkLocationId","WorkLocation","LocationName","Work Location","HseIncidentForm"),
               ("SafeTrackObservation","WorkLocationId","WorkLocation","LocationName","Location","SafeTrackObservationForm"),
               ("PermitToWork","WorkLocationId","WorkLocation","LocationName","Work Area","PermitToWorkForm"),
               ("CoshhAssessment","WorkLocationId","WorkLocation","LocationName","Usage Location","CoshhAssessmentForm"),
               ("SafetyMeeting","VenueLocationId","WorkLocation","LocationName","Venue","SafetyMeetingForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("ChangeManagement_AffectedAreas","WorkLocation","worklocationId","ChangeManagement","LocationName","Affected Areas","AffectedAreas","ID","ChangeManagementForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @worklocationId";

               var values = (await connection.QueryAsync<string>(sql, new { worklocationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @worklocationId";

               var values = (await connection.QueryAsync<string>(sql, new { worklocationId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<WorkLocationReferenceResponse> { response };
         }
         private static void InitResponseBuckets(WorkLocationReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<WorkLocationReferenceResponse>> GetWorkLocationReferencesAsync(Int32 worklocationId)
        {
            var allResponses = new List<WorkLocationReferenceResponse>();

            var checkboxResponses = await GetWorkLocationAllControlReferencesAsync(worklocationId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetWorkLocationAllControlReferencesAsync(worklocationId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
