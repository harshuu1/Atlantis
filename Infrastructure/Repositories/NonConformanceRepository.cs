using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.NonConformance;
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
using Application.Modules.NonConformance.Queries;
using Entities.Models.Auth;

using DTOs.NonConformance.List;
using Services.Helper;
namespace Repositories
{
    public class NonConformanceRepository(DbContext context, UserInfo userInfo) : INonConformance
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<NonConformanceModel?> GetNonConformanceById(Int32  nonconformance)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(NonConformanceSQLQuery.GetById, "NonConformance", userPlantId) : NonConformanceSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<NonConformanceModel?>(sqlById, new { Id = nonconformance, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<NonConformanceModel>> GetAllNonConformance()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(NonConformanceSQLQuery.Get, "NonConformance", userPlantId) : NonConformanceSQLQuery.Get;
               var result= await connection.QueryAsync<NonConformanceModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetNonConformance(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "NonConformance.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["NcCategoryId_IncidentCategory"] = "IncidentCategory_alias3.CategoryName",
                ["OwnerEmpId_Employee"] = "Employee_alias4.FirstName",
                ["PossibleCauseId_RootCauseFactor"] = "RootCauseFactor_alias5.FactorName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[NonConformance].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                NonConformanceSQLQuery.BaseQuery,
                NonConformanceSQLQuery.CountQuery,
                orderBy: "NonConformance.Id",
                tableAlias: "NonConformance",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<NonConformanceModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetNonConformance_NonConformanceListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "NonConformance.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias2.SiteName",
                ["NcCategoryId_IncidentCategory"] = "IncidentCategory_alias3.CategoryName",
                ["OwnerEmpId_Employee"] = "Employee_alias4.FirstName",
                ["PossibleCauseId_RootCauseFactor"] = "RootCauseFactor_alias5.FactorName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[NonConformance].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                NonConformanceSQLQuery.BaseQuery_NonConformanceListProfile,
                NonConformanceSQLQuery.CountQuery_NonConformanceListProfile,
                orderBy: "NonConformance.Id",
                tableAlias: "NonConformance",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<NonConformanceListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateNonConformance(NonConformanceModel nonconformance)
        {
            nonconformance.CREATEDBY = _userInfo.UserId;
            nonconformance.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(nonconformance, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(NonConformanceSQLQuery.Create, nonconformance);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create NonConformance" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateNonConformance(NonConformanceModel nonconformance)
        {
            nonconformance.MODIFIEDBY = _userInfo.UserId;
            nonconformance.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(NonConformanceSQLQuery.GetById, "NonConformance", userPlantId), new { Id = nonconformance.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(nonconformance, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(NonConformanceSQLQuery.Update, nonconformance);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = nonconformance.ID,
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

        public async Task<bool> DeleteNonConformance(Int32 nonconformance)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(NonConformanceSQLQuery.Delete, "", userPlantId) : NonConformanceSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = nonconformance, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for NonConformanceForm
        public async Task<CreationResponseModel<Int32>> CreateNonConformanceForm(NonConformanceModel nonconformance)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(nonconformance, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(NonConformanceSQLQuery.CreateNonConformanceForm, nonconformance);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateNonConformanceForm(NonConformanceModel nonconformance)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(NonConformanceSQLQuery.GetById, "NonConformance", userPlantId), new { Id = nonconformance.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(nonconformance, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(NonConformanceSQLQuery.UpdateNonConformanceForm, nonconformance);
             return new CreationResponseModel<Int32>{Id=nonconformance.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<NonConformanceReferenceResponse>> GetNonConformanceDocumentReferencesAsync(Int32 nonconformanceId)
        {
            using var connection = _context.CreateConnection();

            var response = new NonConformanceReferenceResponse()
            {
                NonConformanceId = nonconformanceId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("NonConformanceFormDocument", "NonConformanceFormId", "NonConformanceFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @nonconformanceId";
            var refs = (await connection.QueryAsync<string>(sql, new { nonconformanceId })).ToList();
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

            return new List<NonConformanceReferenceResponse> { response };
        }
        public async Task<IEnumerable<NonConformanceReferenceResponse>> GetNonConformanceReferencesAsync(Int32 nonconformanceId)
        {
            var allResponses = new List<NonConformanceReferenceResponse>();

            var documentResponses = await GetNonConformanceDocumentReferencesAsync(nonconformanceId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
