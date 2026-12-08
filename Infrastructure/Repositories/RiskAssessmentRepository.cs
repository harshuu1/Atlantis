using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.RiskAssessment;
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
using Application.Modules.RiskAssessment.Queries;
using Entities.Models.Auth;

using DTOs.RiskAssessment.List;
using Services.Helper;
namespace Repositories
{
    public class RiskAssessmentRepository(DbContext context, UserInfo userInfo) : IRiskAssessment
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<RiskAssessmentModel?> GetRiskAssessmentById(Int32  riskassessment)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RiskAssessmentSQLQuery.GetById, "RiskAssessment", userPlantId) : RiskAssessmentSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<RiskAssessmentModel?>(sqlById, new { Id = riskassessment, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<RiskAssessmentModel>> GetAllRiskAssessment()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RiskAssessmentSQLQuery.Get, "RiskAssessment", userPlantId) : RiskAssessmentSQLQuery.Get;
               var result= await connection.QueryAsync<RiskAssessmentModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetRiskAssessment(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RiskAssessment.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["AssessorEmpId_Employee"] = "Employee_alias3.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[RiskAssessment].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RiskAssessmentSQLQuery.BaseQuery,
                RiskAssessmentSQLQuery.CountQuery,
                orderBy: "RiskAssessment.Id",
                tableAlias: "RiskAssessment",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<RiskAssessmentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetRiskAssessment_RiskAssessmentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RiskAssessment.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["AssessorEmpId_Employee"] = "Employee_alias3.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[RiskAssessment].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RiskAssessmentSQLQuery.BaseQuery_RiskAssessmentListProfile,
                RiskAssessmentSQLQuery.CountQuery_RiskAssessmentListProfile,
                orderBy: "RiskAssessment.Id",
                tableAlias: "RiskAssessment",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<RiskAssessmentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateRiskAssessment(RiskAssessmentModel riskassessment)
        {
            riskassessment.CREATEDBY = _userInfo.UserId;
            riskassessment.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(riskassessment, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(RiskAssessmentSQLQuery.Create, riskassessment);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create RiskAssessment" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateRiskAssessment(RiskAssessmentModel riskassessment)
        {
            riskassessment.MODIFIEDBY = _userInfo.UserId;
            riskassessment.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(RiskAssessmentSQLQuery.GetById, "RiskAssessment", userPlantId), new { Id = riskassessment.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(riskassessment, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(RiskAssessmentSQLQuery.Update, riskassessment);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = riskassessment.ID,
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

        public async Task<bool> DeleteRiskAssessment(Int32 riskassessment)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(RiskAssessmentSQLQuery.Delete, "", userPlantId) : RiskAssessmentSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = riskassessment, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for RiskAssessmentForm
        public async Task<CreationResponseModel<Int32>> CreateRiskAssessmentForm(RiskAssessmentModel riskassessment)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(riskassessment, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(RiskAssessmentSQLQuery.CreateRiskAssessmentForm, riskassessment);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateRiskAssessmentForm(RiskAssessmentModel riskassessment)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(RiskAssessmentSQLQuery.GetById, "RiskAssessment", userPlantId), new { Id = riskassessment.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(riskassessment, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(RiskAssessmentSQLQuery.UpdateRiskAssessmentForm, riskassessment);
             return new CreationResponseModel<Int32>{Id=riskassessment.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<RiskAssessmentReferenceResponse>> GetRiskAssessmentDocumentReferencesAsync(Int32 riskassessmentId)
        {
            using var connection = _context.CreateConnection();

            var response = new RiskAssessmentReferenceResponse()
            {
                RiskAssessmentId = riskassessmentId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("RiskAssessmentFormDocument", "RiskAssessmentFormId", "RiskAssessmentFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @riskassessmentId";
            var refs = (await connection.QueryAsync<string>(sql, new { riskassessmentId })).ToList();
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

            return new List<RiskAssessmentReferenceResponse> { response };
        }
        public async Task<IEnumerable<RiskAssessmentReferenceResponse>> GetRiskAssessmentReferencesAsync(Int32 riskassessmentId)
        {
            var allResponses = new List<RiskAssessmentReferenceResponse>();

            var documentResponses = await GetRiskAssessmentDocumentReferencesAsync(riskassessmentId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetRiskAssessmentParentChildReferencesAsync(riskassessmentId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<RiskAssessmentReferenceResponse>> GetRiskAssessmentParentChildReferencesAsync(Int32 riskassessmentId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new RiskAssessmentReferenceResponse()
              {
                  ParentIdColumn = riskassessmentId,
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

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = riskassessmentId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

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
         return new List<RiskAssessmentReferenceResponse> { response };
      }

    #endregion
    }
}
