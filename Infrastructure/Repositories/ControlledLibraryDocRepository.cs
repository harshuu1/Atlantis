using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ControlledLibraryDoc;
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
using Application.Modules.ControlledLibraryDoc.Queries;
using Entities.Models.Auth;

using DTOs.ControlledLibraryDoc.List;
using Services.Helper;
namespace Repositories
{
    public class ControlledLibraryDocRepository(DbContext context, UserInfo userInfo) : IControlledLibraryDoc
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ControlledLibraryDocModel?> GetControlledLibraryDocById(Int32  controlledlibrarydoc)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ControlledLibraryDocSQLQuery.GetById, "ControlledLibraryDoc", userPlantId) : ControlledLibraryDocSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ControlledLibraryDocModel?>(sqlById, new { Id = controlledlibrarydoc, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ControlledLibraryDocModel>> GetAllControlledLibraryDoc()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ControlledLibraryDocSQLQuery.Get, "ControlledLibraryDoc", userPlantId) : ControlledLibraryDocSQLQuery.Get;
               var result= await connection.QueryAsync<ControlledLibraryDocModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetControlledLibraryDoc(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ControlledLibraryDoc.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["OwnerEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ControlledLibraryDoc].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ControlledLibraryDocSQLQuery.BaseQuery,
                ControlledLibraryDocSQLQuery.CountQuery,
                orderBy: "ControlledLibraryDoc.Id",
                tableAlias: "ControlledLibraryDoc",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ControlledLibraryDocModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetControlledLibraryDoc_ControlledLibraryDocListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ControlledLibraryDoc.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["OwnerEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ControlledLibraryDoc].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ControlledLibraryDocSQLQuery.BaseQuery_ControlledLibraryDocListProfile,
                ControlledLibraryDocSQLQuery.CountQuery_ControlledLibraryDocListProfile,
                orderBy: "ControlledLibraryDoc.Id",
                tableAlias: "ControlledLibraryDoc",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ControlledLibraryDocListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateControlledLibraryDoc(ControlledLibraryDocModel controlledlibrarydoc)
        {
            controlledlibrarydoc.CREATEDBY = _userInfo.UserId;
            controlledlibrarydoc.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(controlledlibrarydoc, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ControlledLibraryDocSQLQuery.Create, controlledlibrarydoc);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ControlledLibraryDoc" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateControlledLibraryDoc(ControlledLibraryDocModel controlledlibrarydoc)
        {
            controlledlibrarydoc.MODIFIEDBY = _userInfo.UserId;
            controlledlibrarydoc.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ControlledLibraryDocSQLQuery.GetById, "ControlledLibraryDoc", userPlantId), new { Id = controlledlibrarydoc.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(controlledlibrarydoc, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ControlledLibraryDocSQLQuery.Update, controlledlibrarydoc);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = controlledlibrarydoc.ID,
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

        public async Task<bool> DeleteControlledLibraryDoc(Int32 controlledlibrarydoc)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ControlledLibraryDocSQLQuery.Delete, "", userPlantId) : ControlledLibraryDocSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = controlledlibrarydoc, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ControlledLibraryDocForm
        public async Task<CreationResponseModel<Int32>> CreateControlledLibraryDocForm(ControlledLibraryDocModel controlledlibrarydoc)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(controlledlibrarydoc, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ControlledLibraryDocSQLQuery.CreateControlledLibraryDocForm, controlledlibrarydoc);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateControlledLibraryDocForm(ControlledLibraryDocModel controlledlibrarydoc)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ControlledLibraryDocSQLQuery.GetById, "ControlledLibraryDoc", userPlantId), new { Id = controlledlibrarydoc.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(controlledlibrarydoc, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ControlledLibraryDocSQLQuery.UpdateControlledLibraryDocForm, controlledlibrarydoc);
             return new CreationResponseModel<Int32>{Id=controlledlibrarydoc.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<ControlledLibraryDocReferenceResponse>> GetControlledLibraryDocDocumentReferencesAsync(Int32 controlledlibrarydocId)
        {
            using var connection = _context.CreateConnection();

            var response = new ControlledLibraryDocReferenceResponse()
            {
                ControlledLibraryDocId = controlledlibrarydocId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ControlledLibraryDocFormDocument", "ControlledLibraryDocFormId", "ControlledLibraryDocFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @controlledlibrarydocId";
            var refs = (await connection.QueryAsync<string>(sql, new { controlledlibrarydocId })).ToList();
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

            return new List<ControlledLibraryDocReferenceResponse> { response };
        }
        public async Task<IEnumerable<ControlledLibraryDocReferenceResponse>> GetControlledLibraryDocReferencesAsync(Int32 controlledlibrarydocId)
        {
            var allResponses = new List<ControlledLibraryDocReferenceResponse>();

            var documentResponses = await GetControlledLibraryDocDocumentReferencesAsync(controlledlibrarydocId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
