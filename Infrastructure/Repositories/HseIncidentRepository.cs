using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HseIncident;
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
using Application.Modules.HseIncident.Queries;
using Entities.Models.Auth;

using DTOs.HseIncident.List;
using Services.Helper;
namespace Repositories
{
    public class HseIncidentRepository(DbContext context, UserInfo userInfo) : IHseIncident
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<HseIncidentModel?> GetHseIncidentById(Int32  hseincident)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseIncidentSQLQuery.GetById, "HseIncident", userPlantId) : HseIncidentSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<HseIncidentModel?>(sqlById, new { Id = hseincident, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<HseIncidentModel>> GetAllHseIncident()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseIncidentSQLQuery.Get, "HseIncident", userPlantId) : HseIncidentSQLQuery.Get;
               var result= await connection.QueryAsync<HseIncidentModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetHseIncident(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseIncident.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["IncidentCategoryId_IncidentCategory"] = "IncidentCategory_alias4.CategoryName",
                ["ReportedByEmpId_Employee"] = "Employee_alias5.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseIncident].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseIncidentSQLQuery.BaseQuery,
                HseIncidentSQLQuery.CountQuery,
                orderBy: "HseIncident.Id",
                tableAlias: "HseIncident",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseIncidentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHseIncident_HseIncidentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseIncident.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["IncidentCategoryId_IncidentCategory"] = "IncidentCategory_alias4.CategoryName",
                ["ReportedByEmpId_Employee"] = "Employee_alias5.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[HseIncident].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseIncidentSQLQuery.BaseQuery_HseIncidentListProfile,
                HseIncidentSQLQuery.CountQuery_HseIncidentListProfile,
                orderBy: "HseIncident.Id",
                tableAlias: "HseIncident",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<HseIncidentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHseIncident(HseIncidentModel hseincident)
        {
            hseincident.CREATEDBY = _userInfo.UserId;
            hseincident.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hseincident, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HseIncidentSQLQuery.Create, hseincident);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HseIncident" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHseIncident(HseIncidentModel hseincident)
        {
            hseincident.MODIFIEDBY = _userInfo.UserId;
            hseincident.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseIncidentSQLQuery.GetById, "HseIncident", userPlantId), new { Id = hseincident.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hseincident, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HseIncidentSQLQuery.Update, hseincident);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hseincident.ID,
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

        public async Task<bool> DeleteHseIncident(Int32 hseincident)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(HseIncidentSQLQuery.Delete, "", userPlantId) : HseIncidentSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = hseincident, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HseIncidentForm
        public async Task<CreationResponseModel<Int32>> CreateHseIncidentForm(HseIncidentModel hseincident)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(hseincident, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(HseIncidentSQLQuery.CreateHseIncidentForm, hseincident);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHseIncidentForm(HseIncidentModel hseincident)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(HseIncidentSQLQuery.GetById, "HseIncident", userPlantId), new { Id = hseincident.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(hseincident, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(HseIncidentSQLQuery.UpdateHseIncidentForm, hseincident);
             return new CreationResponseModel<Int32>{Id=hseincident.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<HseIncidentReferenceResponse>> GetHseIncidentAllControlReferencesAsync(Int32 hseincidentId)
         {
             using var connection = _context.CreateConnection();
             var response = new HseIncidentReferenceResponse
             {
                HseIncidentId = hseincidentId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HseInvestigation","HseIncidentId","HseIncident","EventNumber","HSE Incident","HseInvestigationForm"),
               ("MedicalClinicLog","RelatedIncidentId","HseIncident","EventNumber","Related Incident","MedicalClinicLogForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @hseincidentId";

               var values = (await connection.QueryAsync<string>(sql, new { hseincidentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @hseincidentId";

               var values = (await connection.QueryAsync<string>(sql, new { hseincidentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<HseIncidentReferenceResponse> { response };
         }
         private static void InitResponseBuckets(HseIncidentReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<HseIncidentReferenceResponse>> GetHseIncidentDocumentReferencesAsync(Int32 hseincidentId)
        {
            using var connection = _context.CreateConnection();

            var response = new HseIncidentReferenceResponse()
            {
                HseIncidentId = hseincidentId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("HseIncidentFormDocument", "HseIncidentFormId", "HseIncidentFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @hseincidentId";
            var refs = (await connection.QueryAsync<string>(sql, new { hseincidentId })).ToList();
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

            return new List<HseIncidentReferenceResponse> { response };
        }
        public async Task<IEnumerable<HseIncidentReferenceResponse>> GetHseIncidentReferencesAsync(Int32 hseincidentId)
        {
            var allResponses = new List<HseIncidentReferenceResponse>();

            var checkboxResponses = await GetHseIncidentAllControlReferencesAsync(hseincidentId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetHseIncidentAllControlReferencesAsync(hseincidentId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetHseIncidentDocumentReferencesAsync(hseincidentId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetHseIncidentParentChildReferencesAsync(hseincidentId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<HseIncidentReferenceResponse>> GetHseIncidentParentChildReferencesAsync(Int32 hseincidentId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new HseIncidentReferenceResponse()
              {
                  ParentIdColumn = hseincidentId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
                  ("hselossdetail", "hseincidentId", "HseLossDetail", "LossCategory", "Loss Type (Personal/Asset/Env/Auto)"),
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = hseincidentId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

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
         return new List<HseIncidentReferenceResponse> { response };
      }

    #endregion
    }
}
