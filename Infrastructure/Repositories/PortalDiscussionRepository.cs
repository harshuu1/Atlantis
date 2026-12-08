using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PortalDiscussion;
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
using Application.Modules.PortalDiscussion.Queries;
using Entities.Models.Auth;

using DTOs.PortalDiscussion.List;
using Services.Helper;
namespace Repositories
{
    public class PortalDiscussionRepository(DbContext context, UserInfo userInfo) : IPortalDiscussion
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PortalDiscussionModel?> GetPortalDiscussionById(Int32  portaldiscussion)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PortalDiscussionSQLQuery.GetById, "PortalDiscussion", userPlantId) : PortalDiscussionSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<PortalDiscussionModel?>(sqlById, new { Id = portaldiscussion, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<PortalDiscussionModel>> GetAllPortalDiscussion()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PortalDiscussionSQLQuery.Get, "PortalDiscussion", userPlantId) : PortalDiscussionSQLQuery.Get;
               var result= await connection.QueryAsync<PortalDiscussionModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetPortalDiscussion(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PortalDiscussion.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["AuthorEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[PortalDiscussion].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PortalDiscussionSQLQuery.BaseQuery,
                PortalDiscussionSQLQuery.CountQuery,
                orderBy: "PortalDiscussion.Id",
                tableAlias: "PortalDiscussion",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<PortalDiscussionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPortalDiscussion_PortalDiscussionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PortalDiscussion.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["AuthorEmpId_Employee"] = "Employee_alias2.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[PortalDiscussion].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PortalDiscussionSQLQuery.BaseQuery_PortalDiscussionListProfile,
                PortalDiscussionSQLQuery.CountQuery_PortalDiscussionListProfile,
                orderBy: "PortalDiscussion.Id",
                tableAlias: "PortalDiscussion",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<PortalDiscussionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePortalDiscussion(PortalDiscussionModel portaldiscussion)
        {
            portaldiscussion.CREATEDBY = _userInfo.UserId;
            portaldiscussion.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(portaldiscussion, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PortalDiscussionSQLQuery.Create, portaldiscussion);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PortalDiscussion" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePortalDiscussion(PortalDiscussionModel portaldiscussion)
        {
            portaldiscussion.MODIFIEDBY = _userInfo.UserId;
            portaldiscussion.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(PortalDiscussionSQLQuery.GetById, "PortalDiscussion", userPlantId), new { Id = portaldiscussion.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(portaldiscussion, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PortalDiscussionSQLQuery.Update, portaldiscussion);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = portaldiscussion.ID,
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

        public async Task<bool> DeletePortalDiscussion(Int32 portaldiscussion)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(PortalDiscussionSQLQuery.Delete, "", userPlantId) : PortalDiscussionSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = portaldiscussion, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PortalDiscussionForm
        public async Task<CreationResponseModel<Int32>> CreatePortalDiscussionForm(PortalDiscussionModel portaldiscussion)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(portaldiscussion, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(PortalDiscussionSQLQuery.CreatePortalDiscussionForm, portaldiscussion);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePortalDiscussionForm(PortalDiscussionModel portaldiscussion)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(PortalDiscussionSQLQuery.GetById, "PortalDiscussion", userPlantId), new { Id = portaldiscussion.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(portaldiscussion, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(PortalDiscussionSQLQuery.UpdatePortalDiscussionForm, portaldiscussion);
             return new CreationResponseModel<Int32>{Id=portaldiscussion.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<PortalDiscussionReferenceResponse>> GetPortalDiscussionReferencesAsync(Int32 portaldiscussionId)
        {
            var allResponses = new List<PortalDiscussionReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
