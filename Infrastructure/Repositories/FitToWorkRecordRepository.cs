using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.FitToWorkRecord;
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
using Application.Modules.FitToWorkRecord.Queries;
using Entities.Models.Auth;

using DTOs.FitToWorkRecord.List;
using Services.Helper;
namespace Repositories
{
    public class FitToWorkRecordRepository(DbContext context, UserInfo userInfo) : IFitToWorkRecord
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<FitToWorkRecordModel?> GetFitToWorkRecordById(Int32  fittoworkrecord)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FitToWorkRecordSQLQuery.GetById, "FitToWorkRecord", userPlantId) : FitToWorkRecordSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<FitToWorkRecordModel?>(sqlById, new { Id = fittoworkrecord, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<FitToWorkRecordModel>> GetAllFitToWorkRecord()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FitToWorkRecordSQLQuery.Get, "FitToWorkRecord", userPlantId) : FitToWorkRecordSQLQuery.Get;
               var result= await connection.QueryAsync<FitToWorkRecordModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetFitToWorkRecord(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FitToWorkRecord.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FitToWorkRecord].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FitToWorkRecordSQLQuery.BaseQuery,
                FitToWorkRecordSQLQuery.CountQuery,
                orderBy: "FitToWorkRecord.Id",
                tableAlias: "FitToWorkRecord",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FitToWorkRecordModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetFitToWorkRecord_FitToWorkRecordListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "FitToWorkRecord.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[FitToWorkRecord].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                FitToWorkRecordSQLQuery.BaseQuery_FitToWorkRecordListProfile,
                FitToWorkRecordSQLQuery.CountQuery_FitToWorkRecordListProfile,
                orderBy: "FitToWorkRecord.Id",
                tableAlias: "FitToWorkRecord",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<FitToWorkRecordListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateFitToWorkRecord(FitToWorkRecordModel fittoworkrecord)
        {
            fittoworkrecord.CREATEDBY = _userInfo.UserId;
            fittoworkrecord.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(fittoworkrecord, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(FitToWorkRecordSQLQuery.Create, fittoworkrecord);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create FitToWorkRecord" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateFitToWorkRecord(FitToWorkRecordModel fittoworkrecord)
        {
            fittoworkrecord.MODIFIEDBY = _userInfo.UserId;
            fittoworkrecord.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FitToWorkRecordSQLQuery.GetById, "FitToWorkRecord", userPlantId), new { Id = fittoworkrecord.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(fittoworkrecord, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(FitToWorkRecordSQLQuery.Update, fittoworkrecord);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = fittoworkrecord.ID,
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

        public async Task<bool> DeleteFitToWorkRecord(Int32 fittoworkrecord)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(FitToWorkRecordSQLQuery.Delete, "", userPlantId) : FitToWorkRecordSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = fittoworkrecord, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for FitToWorkRecordForm
        public async Task<CreationResponseModel<Int32>> CreateFitToWorkRecordForm(FitToWorkRecordModel fittoworkrecord)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(fittoworkrecord, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(FitToWorkRecordSQLQuery.CreateFitToWorkRecordForm, fittoworkrecord);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateFitToWorkRecordForm(FitToWorkRecordModel fittoworkrecord)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(FitToWorkRecordSQLQuery.GetById, "FitToWorkRecord", userPlantId), new { Id = fittoworkrecord.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(fittoworkrecord, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(FitToWorkRecordSQLQuery.UpdateFitToWorkRecordForm, fittoworkrecord);
             return new CreationResponseModel<Int32>{Id=fittoworkrecord.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<FitToWorkRecordReferenceResponse>> GetFitToWorkRecordDocumentReferencesAsync(Int32 fittoworkrecordId)
        {
            using var connection = _context.CreateConnection();

            var response = new FitToWorkRecordReferenceResponse()
            {
                FitToWorkRecordId = fittoworkrecordId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("FitToWorkRecordFormDocument", "FitToWorkRecordFormId", "FitToWorkRecordFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @fittoworkrecordId";
            var refs = (await connection.QueryAsync<string>(sql, new { fittoworkrecordId })).ToList();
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

            return new List<FitToWorkRecordReferenceResponse> { response };
        }
        public async Task<IEnumerable<FitToWorkRecordReferenceResponse>> GetFitToWorkRecordReferencesAsync(Int32 fittoworkrecordId)
        {
            var allResponses = new List<FitToWorkRecordReferenceResponse>();

            var documentResponses = await GetFitToWorkRecordDocumentReferencesAsync(fittoworkrecordId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
