using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ComplianceExecution;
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
using Application.Modules.ComplianceExecution.Queries;
using Entities.Models.Auth;

using DTOs.ComplianceExecution.List;
using Services.Helper;
namespace Repositories
{
    public class ComplianceExecutionRepository(DbContext context, UserInfo userInfo) : IComplianceExecution
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ComplianceExecutionModel?> GetComplianceExecutionById(Int32  complianceexecution)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ComplianceExecutionSQLQuery.GetById, "ComplianceExecution", userPlantId) : ComplianceExecutionSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ComplianceExecutionModel?>(sqlById, new { Id = complianceexecution, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ComplianceExecutionModel>> GetAllComplianceExecution()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ComplianceExecutionSQLQuery.Get, "ComplianceExecution", userPlantId) : ComplianceExecutionSQLQuery.Get;
               var result= await connection.QueryAsync<ComplianceExecutionModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetComplianceExecution(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ComplianceExecution.Id",
                ["TemplateId_ComplianceTemplate"] = "ComplianceTemplate_alias1.TemplateTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
                ["AuditorEmpId_Employee"] = "Employee_alias4.FirstName",
                ["ApproverEmpId_Employee"] = "Employee_alias5.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ComplianceExecution].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ComplianceExecutionSQLQuery.BaseQuery,
                ComplianceExecutionSQLQuery.CountQuery,
                orderBy: "ComplianceExecution.Id",
                tableAlias: "ComplianceExecution",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ComplianceExecutionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetComplianceExecution_ComplianceExecutionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ComplianceExecution.Id",
                ["TemplateId_ComplianceTemplate"] = "ComplianceTemplate_alias1.TemplateTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
                ["AuditorEmpId_Employee"] = "Employee_alias4.FirstName",
                ["ApproverEmpId_Employee"] = "Employee_alias5.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ComplianceExecution].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ComplianceExecutionSQLQuery.BaseQuery_ComplianceExecutionListProfile,
                ComplianceExecutionSQLQuery.CountQuery_ComplianceExecutionListProfile,
                orderBy: "ComplianceExecution.Id",
                tableAlias: "ComplianceExecution",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ComplianceExecutionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateComplianceExecution(ComplianceExecutionModel complianceexecution)
        {
            complianceexecution.CREATEDBY = _userInfo.UserId;
            complianceexecution.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(complianceexecution, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ComplianceExecutionSQLQuery.Create, complianceexecution);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ComplianceExecution" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateComplianceExecution(ComplianceExecutionModel complianceexecution)
        {
            complianceexecution.MODIFIEDBY = _userInfo.UserId;
            complianceexecution.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ComplianceExecutionSQLQuery.GetById, "ComplianceExecution", userPlantId), new { Id = complianceexecution.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(complianceexecution, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ComplianceExecutionSQLQuery.Update, complianceexecution);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = complianceexecution.ID,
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

        public async Task<bool> DeleteComplianceExecution(Int32 complianceexecution)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ComplianceExecutionSQLQuery.Delete, "", userPlantId) : ComplianceExecutionSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = complianceexecution, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ComplianceExecutionForm
        public async Task<CreationResponseModel<Int32>> CreateComplianceExecutionForm(ComplianceExecutionModel complianceexecution)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(complianceexecution, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ComplianceExecutionSQLQuery.CreateComplianceExecutionForm, complianceexecution);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateComplianceExecutionForm(ComplianceExecutionModel complianceexecution)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ComplianceExecutionSQLQuery.GetById, "ComplianceExecution", userPlantId), new { Id = complianceexecution.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(complianceexecution, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ComplianceExecutionSQLQuery.UpdateComplianceExecutionForm, complianceexecution);
             return new CreationResponseModel<Int32>{Id=complianceexecution.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<ComplianceExecutionReferenceResponse>> GetComplianceExecutionDocumentReferencesAsync(Int32 complianceexecutionId)
        {
            using var connection = _context.CreateConnection();

            var response = new ComplianceExecutionReferenceResponse()
            {
                ComplianceExecutionId = complianceexecutionId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ComplianceExecutionFormDocument", "ComplianceExecutionFormId", "ComplianceExecutionFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @complianceexecutionId";
            var refs = (await connection.QueryAsync<string>(sql, new { complianceexecutionId })).ToList();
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

            return new List<ComplianceExecutionReferenceResponse> { response };
        }
        public async Task<IEnumerable<ComplianceExecutionReferenceResponse>> GetComplianceExecutionReferencesAsync(Int32 complianceexecutionId)
        {
            var allResponses = new List<ComplianceExecutionReferenceResponse>();

            var documentResponses = await GetComplianceExecutionDocumentReferencesAsync(complianceexecutionId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetComplianceExecutionParentChildReferencesAsync(complianceexecutionId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<ComplianceExecutionReferenceResponse>> GetComplianceExecutionParentChildReferencesAsync(Int32 complianceexecutionId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new ComplianceExecutionReferenceResponse()
              {
                  ParentIdColumn = complianceexecutionId,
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

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = complianceexecutionId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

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
         return new List<ComplianceExecutionReferenceResponse> { response };
      }

    #endregion
    }
}
