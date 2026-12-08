using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PermitToWork;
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
using Application.Modules.PermitToWork.Queries;
using Entities.Models.Auth;

using DTOs.PermitToWork.List;
using Services.Helper;
namespace Repositories
{
    public class PermitToWorkRepository(DbContext context, UserInfo userInfo) : IPermitToWork
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region PermitToWork_PrecautionsSelected Mapping Methods

        public async Task DeletePermitToWork_PrecautionsSelectedMappingsByPermitToWorkId(Int32 permittoworkId)
        {
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(PermitToWorkSQLQuery.DeletePermitToWork_PrecautionsSelectedMappingsByPermitToWorkId, new { PermitToWorkID = permittoworkId });
        }

        public async Task SavePermitToWork_PrecautionsSelectedMappings(List<PermitToWork_PrecautionsSelectedModel> mappings)
        {
            if (mappings == null || !mappings.Any()) return;
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(PermitToWorkSQLQuery.InsertPermitToWork_PrecautionsSelectedMappings, mappings);
        }

        #endregion


        #region GET

        public async Task<PermitToWorkModel?> GetPermitToWorkById(Int32  permittowork)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PermitToWorkSQLQuery.GetById, "PermitToWork", userPlantId) : PermitToWorkSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<PermitToWorkModel?>(sqlById, new { Id = permittowork, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<PermitToWorkModel>> GetAllPermitToWork()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PermitToWorkSQLQuery.Get, "PermitToWork", userPlantId) : PermitToWorkSQLQuery.Get;
               var result= await connection.QueryAsync<PermitToWorkModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetPermitToWork(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitToWork.Id",
                ["PermitTypeId_PermitTypeMaster"] = "PermitTypeMaster_alias1.PermitTypeName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias4.LocationName",
                ["ContractorId_ContractorFirm"] = "ContractorFirm_alias5.ContractorName",
                ["ApplicantEmpId_Employee"] = "Employee_alias6.FirstName",
                ["PrecautionsSelected_PermitPrecaution"] = "PrecautionsSelected_ms_values.PrecautionsSelected_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[PermitToWork].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitToWorkSQLQuery.BaseQuery,
                PermitToWorkSQLQuery.CountQuery,
                orderBy: "PermitToWork.Id",
                tableAlias: "PermitToWork",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<PermitToWorkModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPermitToWork_PermitToWorkListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitToWork.Id",
                ["PermitTypeId_PermitTypeMaster"] = "PermitTypeMaster_alias1.PermitTypeName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias4.LocationName",
                ["ContractorId_ContractorFirm"] = "ContractorFirm_alias5.ContractorName",
                ["ApplicantEmpId_Employee"] = "Employee_alias6.FirstName",
                ["PrecautionsSelected_PermitPrecaution"] = "PrecautionsSelected_ms_values.PrecautionsSelected_ms",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[PermitToWork].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitToWorkSQLQuery.BaseQuery_PermitToWorkListProfile,
                PermitToWorkSQLQuery.CountQuery_PermitToWorkListProfile,
                orderBy: "PermitToWork.Id",
                tableAlias: "PermitToWork",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<PermitToWorkListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePermitToWork(PermitToWorkModel permittowork)
        {
            permittowork.CREATEDBY = _userInfo.UserId;
            permittowork.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(permittowork, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PermitToWorkSQLQuery.Create, permittowork);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PermitToWork" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePermitToWork(PermitToWorkModel permittowork)
        {
            permittowork.MODIFIEDBY = _userInfo.UserId;
            permittowork.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(PermitToWorkSQLQuery.GetById, "PermitToWork", userPlantId), new { Id = permittowork.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(permittowork, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PermitToWorkSQLQuery.Update, permittowork);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = permittowork.ID,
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

        public async Task<bool> DeletePermitToWork(Int32 permittowork)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PermitToWorkSQLQuery.Delete, "", userPlantId) : PermitToWorkSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = permittowork, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PermitToWorkForm
        public async Task<CreationResponseModel<Int32>> CreatePermitToWorkForm(PermitToWorkModel permittowork)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(permittowork, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(PermitToWorkSQLQuery.CreatePermitToWorkForm, permittowork);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePermitToWorkForm(PermitToWorkModel permittowork)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(PermitToWorkSQLQuery.GetById, "PermitToWork", userPlantId), new { Id = permittowork.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(permittowork, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(PermitToWorkSQLQuery.UpdatePermitToWorkForm, permittowork);
             return new CreationResponseModel<Int32>{Id=permittowork.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<PermitToWorkReferenceResponse>> GetPermitToWorkDocumentReferencesAsync(Int32 permittoworkId)
        {
            using var connection = _context.CreateConnection();

            var response = new PermitToWorkReferenceResponse()
            {
                PermitToWorkId = permittoworkId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("PermitToWorkFormDocument", "PermitToWorkFormId", "PermitToWorkFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @permittoworkId";
            var refs = (await connection.QueryAsync<string>(sql, new { permittoworkId })).ToList();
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

            return new List<PermitToWorkReferenceResponse> { response };
        }
        public async Task<IEnumerable<PermitToWorkReferenceResponse>> GetPermitToWorkReferencesAsync(Int32 permittoworkId)
        {
            var allResponses = new List<PermitToWorkReferenceResponse>();

            var documentResponses = await GetPermitToWorkDocumentReferencesAsync(permittoworkId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetPermitToWorkParentChildReferencesAsync(permittoworkId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<PermitToWorkReferenceResponse>> GetPermitToWorkParentChildReferencesAsync(Int32 permittoworkId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new PermitToWorkReferenceResponse()
              {
                  ParentIdColumn = permittoworkId,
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

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = permittoworkId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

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
         return new List<PermitToWorkReferenceResponse> { response };
      }

    #endregion
    }
}
