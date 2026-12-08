using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.MedicalClinicLog;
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
using Application.Modules.MedicalClinicLog.Queries;
using Entities.Models.Auth;

using DTOs.MedicalClinicLog.List;
using Services.Helper;
namespace Repositories
{
    public class MedicalClinicLogRepository(DbContext context, UserInfo userInfo) : IMedicalClinicLog
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<MedicalClinicLogModel?> GetMedicalClinicLogById(Int32  medicalcliniclog)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(MedicalClinicLogSQLQuery.GetById, "MedicalClinicLog", userPlantId) : MedicalClinicLogSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<MedicalClinicLogModel?>(sqlById, new { Id = medicalcliniclog, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<MedicalClinicLogModel>> GetAllMedicalClinicLog()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(MedicalClinicLogSQLQuery.Get, "MedicalClinicLog", userPlantId) : MedicalClinicLogSQLQuery.Get;
               var result= await connection.QueryAsync<MedicalClinicLogModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetMedicalClinicLog(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MedicalClinicLog.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["PatientEmpId_Employee"] = "Employee_alias2.FirstName",
                ["RelatedIncidentId_HseIncident"] = "HseIncident_alias3.EventNumber",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[MedicalClinicLog].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MedicalClinicLogSQLQuery.BaseQuery,
                MedicalClinicLogSQLQuery.CountQuery,
                orderBy: "MedicalClinicLog.Id",
                tableAlias: "MedicalClinicLog",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<MedicalClinicLogModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetMedicalClinicLog_MedicalClinicLogListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MedicalClinicLog.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["PatientEmpId_Employee"] = "Employee_alias2.FirstName",
                ["RelatedIncidentId_HseIncident"] = "HseIncident_alias3.EventNumber",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[MedicalClinicLog].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MedicalClinicLogSQLQuery.BaseQuery_MedicalClinicLogListProfile,
                MedicalClinicLogSQLQuery.CountQuery_MedicalClinicLogListProfile,
                orderBy: "MedicalClinicLog.Id",
                tableAlias: "MedicalClinicLog",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<MedicalClinicLogListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateMedicalClinicLog(MedicalClinicLogModel medicalcliniclog)
        {
            medicalcliniclog.CREATEDBY = _userInfo.UserId;
            medicalcliniclog.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(medicalcliniclog, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(MedicalClinicLogSQLQuery.Create, medicalcliniclog);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create MedicalClinicLog" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateMedicalClinicLog(MedicalClinicLogModel medicalcliniclog)
        {
            medicalcliniclog.MODIFIEDBY = _userInfo.UserId;
            medicalcliniclog.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(MedicalClinicLogSQLQuery.GetById, "MedicalClinicLog", userPlantId), new { Id = medicalcliniclog.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(medicalcliniclog, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(MedicalClinicLogSQLQuery.Update, medicalcliniclog);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = medicalcliniclog.ID,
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

        public async Task<bool> DeleteMedicalClinicLog(Int32 medicalcliniclog)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(MedicalClinicLogSQLQuery.Delete, "", userPlantId) : MedicalClinicLogSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = medicalcliniclog, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for MedicalClinicLogForm
        public async Task<CreationResponseModel<Int32>> CreateMedicalClinicLogForm(MedicalClinicLogModel medicalcliniclog)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(medicalcliniclog, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(MedicalClinicLogSQLQuery.CreateMedicalClinicLogForm, medicalcliniclog);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateMedicalClinicLogForm(MedicalClinicLogModel medicalcliniclog)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(MedicalClinicLogSQLQuery.GetById, "MedicalClinicLog", userPlantId), new { Id = medicalcliniclog.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(medicalcliniclog, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(MedicalClinicLogSQLQuery.UpdateMedicalClinicLogForm, medicalcliniclog);
             return new CreationResponseModel<Int32>{Id=medicalcliniclog.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<MedicalClinicLogReferenceResponse>> GetMedicalClinicLogDocumentReferencesAsync(Int32 medicalcliniclogId)
        {
            using var connection = _context.CreateConnection();

            var response = new MedicalClinicLogReferenceResponse()
            {
                MedicalClinicLogId = medicalcliniclogId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("MedicalClinicLogFormDocument", "MedicalClinicLogFormId", "MedicalClinicLogFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @medicalcliniclogId";
            var refs = (await connection.QueryAsync<string>(sql, new { medicalcliniclogId })).ToList();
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

            return new List<MedicalClinicLogReferenceResponse> { response };
        }
        public async Task<IEnumerable<MedicalClinicLogReferenceResponse>> GetMedicalClinicLogReferencesAsync(Int32 medicalcliniclogId)
        {
            var allResponses = new List<MedicalClinicLogReferenceResponse>();

            var documentResponses = await GetMedicalClinicLogDocumentReferencesAsync(medicalcliniclogId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
