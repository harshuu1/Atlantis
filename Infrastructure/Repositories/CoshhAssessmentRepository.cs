using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.CoshhAssessment;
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
using Application.Modules.CoshhAssessment.Queries;
using Entities.Models.Auth;

using DTOs.CoshhAssessment.List;
using Services.Helper;
namespace Repositories
{
    public class CoshhAssessmentRepository(DbContext context, UserInfo userInfo) : ICoshhAssessment
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CoshhAssessmentModel?> GetCoshhAssessmentById(Int32  coshhassessment)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CoshhAssessmentSQLQuery.GetById, "CoshhAssessment", userPlantId) : CoshhAssessmentSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<CoshhAssessmentModel?>(sqlById, new { Id = coshhassessment, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<CoshhAssessmentModel>> GetAllCoshhAssessment()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CoshhAssessmentSQLQuery.Get, "CoshhAssessment", userPlantId) : CoshhAssessmentSQLQuery.Get;
               var result= await connection.QueryAsync<CoshhAssessmentModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetCoshhAssessment(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CoshhAssessment.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias2.LocationName",
                ["RiskBandId_RiskMatrixBand"] = "RiskMatrixBand_alias3.BandName",
                ["AssessorEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[CoshhAssessment].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CoshhAssessmentSQLQuery.BaseQuery,
                CoshhAssessmentSQLQuery.CountQuery,
                orderBy: "CoshhAssessment.Id",
                tableAlias: "CoshhAssessment",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CoshhAssessmentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCoshhAssessment_CoshhAssessmentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CoshhAssessment.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["WorkLocationId_WorkLocation"] = "WorkLocation_alias2.LocationName",
                ["RiskBandId_RiskMatrixBand"] = "RiskMatrixBand_alias3.BandName",
                ["AssessorEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[CoshhAssessment].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CoshhAssessmentSQLQuery.BaseQuery_CoshhAssessmentListProfile,
                CoshhAssessmentSQLQuery.CountQuery_CoshhAssessmentListProfile,
                orderBy: "CoshhAssessment.Id",
                tableAlias: "CoshhAssessment",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CoshhAssessmentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCoshhAssessment(CoshhAssessmentModel coshhassessment)
        {
            coshhassessment.CREATEDBY = _userInfo.UserId;
            coshhassessment.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(coshhassessment, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CoshhAssessmentSQLQuery.Create, coshhassessment);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create CoshhAssessment" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCoshhAssessment(CoshhAssessmentModel coshhassessment)
        {
            coshhassessment.MODIFIEDBY = _userInfo.UserId;
            coshhassessment.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CoshhAssessmentSQLQuery.GetById, "CoshhAssessment", userPlantId), new { Id = coshhassessment.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(coshhassessment, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CoshhAssessmentSQLQuery.Update, coshhassessment);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = coshhassessment.ID,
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

        public async Task<bool> DeleteCoshhAssessment(Int32 coshhassessment)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CoshhAssessmentSQLQuery.Delete, "", userPlantId) : CoshhAssessmentSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = coshhassessment, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CoshhAssessmentForm
        public async Task<CreationResponseModel<Int32>> CreateCoshhAssessmentForm(CoshhAssessmentModel coshhassessment)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(coshhassessment, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(CoshhAssessmentSQLQuery.CreateCoshhAssessmentForm, coshhassessment);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCoshhAssessmentForm(CoshhAssessmentModel coshhassessment)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CoshhAssessmentSQLQuery.GetById, "CoshhAssessment", userPlantId), new { Id = coshhassessment.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(coshhassessment, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(CoshhAssessmentSQLQuery.UpdateCoshhAssessmentForm, coshhassessment);
             return new CreationResponseModel<Int32>{Id=coshhassessment.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<CoshhAssessmentReferenceResponse>> GetCoshhAssessmentDocumentReferencesAsync(Int32 coshhassessmentId)
        {
            using var connection = _context.CreateConnection();

            var response = new CoshhAssessmentReferenceResponse()
            {
                CoshhAssessmentId = coshhassessmentId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("CoshhAssessmentFormDocument", "CoshhAssessmentFormId", "CoshhAssessmentFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @coshhassessmentId";
            var refs = (await connection.QueryAsync<string>(sql, new { coshhassessmentId })).ToList();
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

            return new List<CoshhAssessmentReferenceResponse> { response };
        }
        public async Task<IEnumerable<CoshhAssessmentReferenceResponse>> GetCoshhAssessmentReferencesAsync(Int32 coshhassessmentId)
        {
            var allResponses = new List<CoshhAssessmentReferenceResponse>();

            var documentResponses = await GetCoshhAssessmentDocumentReferencesAsync(coshhassessmentId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
