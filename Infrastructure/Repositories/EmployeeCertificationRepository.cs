using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.EmployeeCertification;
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
using Application.Modules.EmployeeCertification.Queries;
using Entities.Models.Auth;

using DTOs.EmployeeCertification.List;
using Services.Helper;
namespace Repositories
{
    public class EmployeeCertificationRepository(DbContext context, UserInfo userInfo) : IEmployeeCertification
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<EmployeeCertificationModel?> GetEmployeeCertificationById(Int32  employeecertification)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeeCertificationSQLQuery.GetById, "EmployeeCertification", userPlantId) : EmployeeCertificationSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<EmployeeCertificationModel?>(sqlById, new { Id = employeecertification, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<EmployeeCertificationModel>> GetAllEmployeeCertification()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeeCertificationSQLQuery.Get, "EmployeeCertification", userPlantId) : EmployeeCertificationSQLQuery.Get;
               var result= await connection.QueryAsync<EmployeeCertificationModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetEmployeeCertification(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EmployeeCertification.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
                ["CourseId_TrainingCourse"] = "TrainingCourse_alias2.CourseTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias3.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EmployeeCertification].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeeCertificationSQLQuery.BaseQuery,
                EmployeeCertificationSQLQuery.CountQuery,
                orderBy: "EmployeeCertification.Id",
                tableAlias: "EmployeeCertification",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EmployeeCertificationModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetEmployeeCertification_EmployeeCertificationListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EmployeeCertification.Id",
                ["EmployeeId_Employee"] = "Employee_alias1.FirstName",
                ["CourseId_TrainingCourse"] = "TrainingCourse_alias2.CourseTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias3.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EmployeeCertification].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeeCertificationSQLQuery.BaseQuery_EmployeeCertificationListProfile,
                EmployeeCertificationSQLQuery.CountQuery_EmployeeCertificationListProfile,
                orderBy: "EmployeeCertification.Id",
                tableAlias: "EmployeeCertification",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EmployeeCertificationListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateEmployeeCertification(EmployeeCertificationModel employeecertification)
        {
            employeecertification.CREATEDBY = _userInfo.UserId;
            employeecertification.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(employeecertification, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(EmployeeCertificationSQLQuery.Create, employeecertification);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create EmployeeCertification" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateEmployeeCertification(EmployeeCertificationModel employeecertification)
        {
            employeecertification.MODIFIEDBY = _userInfo.UserId;
            employeecertification.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EmployeeCertificationSQLQuery.GetById, "EmployeeCertification", userPlantId), new { Id = employeecertification.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(employeecertification, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(EmployeeCertificationSQLQuery.Update, employeecertification);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = employeecertification.ID,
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

        public async Task<bool> DeleteEmployeeCertification(Int32 employeecertification)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EmployeeCertificationSQLQuery.Delete, "", userPlantId) : EmployeeCertificationSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = employeecertification, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for EmployeeCertificationForm
        public async Task<CreationResponseModel<Int32>> CreateEmployeeCertificationForm(EmployeeCertificationModel employeecertification)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(employeecertification, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeeCertificationSQLQuery.CreateEmployeeCertificationForm, employeecertification);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateEmployeeCertificationForm(EmployeeCertificationModel employeecertification)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EmployeeCertificationSQLQuery.GetById, "EmployeeCertification", userPlantId), new { Id = employeecertification.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(employeecertification, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeeCertificationSQLQuery.UpdateEmployeeCertificationForm, employeecertification);
             return new CreationResponseModel<Int32>{Id=employeecertification.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<EmployeeCertificationReferenceResponse>> GetEmployeeCertificationDocumentReferencesAsync(Int32 employeecertificationId)
        {
            using var connection = _context.CreateConnection();

            var response = new EmployeeCertificationReferenceResponse()
            {
                EmployeeCertificationId = employeecertificationId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("EmployeeCertificationFormDocument", "EmployeeCertificationFormId", "EmployeeCertificationFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @employeecertificationId";
            var refs = (await connection.QueryAsync<string>(sql, new { employeecertificationId })).ToList();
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

            return new List<EmployeeCertificationReferenceResponse> { response };
        }
        public async Task<IEnumerable<EmployeeCertificationReferenceResponse>> GetEmployeeCertificationReferencesAsync(Int32 employeecertificationId)
        {
            var allResponses = new List<EmployeeCertificationReferenceResponse>();

            var documentResponses = await GetEmployeeCertificationDocumentReferencesAsync(employeecertificationId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
