using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ActionItem;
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
using Application.Modules.ActionItem.Queries;
using Entities.Models.Auth;

using DTOs.ActionItem.List;
using Services.Helper;
namespace Repositories
{
    public class ActionItemRepository(DbContext context, UserInfo userInfo) : IActionItem
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ActionItemModel?> GetActionItemById(Int32  actionitem)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ActionItemSQLQuery.GetById, "ActionItem", userPlantId) : ActionItemSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<ActionItemModel?>(sqlById, new { Id = actionitem, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<ActionItemModel>> GetAllActionItem()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ActionItemSQLQuery.Get, "ActionItem", userPlantId) : ActionItemSQLQuery.Get;
               var result= await connection.QueryAsync<ActionItemModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetActionItem(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ActionItem.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["AssignedEmpId_Employee"] = "Employee_alias2.FirstName",
                ["ApproverEmpId_Employee"] = "Employee_alias3.FirstName",
                ["PriorityId_ActionPriority"] = "ActionPriority_alias4.PriorityName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ActionItem].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ActionItemSQLQuery.BaseQuery,
                ActionItemSQLQuery.CountQuery,
                orderBy: "ActionItem.Id",
                tableAlias: "ActionItem",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ActionItemModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetActionItem_ActionItemListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ActionItem.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
                ["AssignedEmpId_Employee"] = "Employee_alias2.FirstName",
                ["ApproverEmpId_Employee"] = "Employee_alias3.FirstName",
                ["PriorityId_ActionPriority"] = "ActionPriority_alias4.PriorityName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[ActionItem].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ActionItemSQLQuery.BaseQuery_ActionItemListProfile,
                ActionItemSQLQuery.CountQuery_ActionItemListProfile,
                orderBy: "ActionItem.Id",
                tableAlias: "ActionItem",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<ActionItemListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateActionItem(ActionItemModel actionitem)
        {
            actionitem.CREATEDBY = _userInfo.UserId;
            actionitem.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(actionitem, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ActionItemSQLQuery.Create, actionitem);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ActionItem" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateActionItem(ActionItemModel actionitem)
        {
            actionitem.MODIFIEDBY = _userInfo.UserId;
            actionitem.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ActionItemSQLQuery.GetById, "ActionItem", userPlantId), new { Id = actionitem.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(actionitem, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ActionItemSQLQuery.Update, actionitem);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = actionitem.ID,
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

        public async Task<bool> DeleteActionItem(Int32 actionitem)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(ActionItemSQLQuery.Delete, "", userPlantId) : ActionItemSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = actionitem, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ActionItemForm
        public async Task<CreationResponseModel<Int32>> CreateActionItemForm(ActionItemModel actionitem)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(actionitem, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(ActionItemSQLQuery.CreateActionItemForm, actionitem);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateActionItemForm(ActionItemModel actionitem)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(ActionItemSQLQuery.GetById, "ActionItem", userPlantId), new { Id = actionitem.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(actionitem, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(ActionItemSQLQuery.UpdateActionItemForm, actionitem);
             return new CreationResponseModel<Int32>{Id=actionitem.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<ActionItemReferenceResponse>> GetActionItemDocumentReferencesAsync(Int32 actionitemId)
        {
            using var connection = _context.CreateConnection();

            var response = new ActionItemReferenceResponse()
            {
                ActionItemId = actionitemId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("ActionItemFormDocument", "ActionItemFormId", "ActionItemFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @actionitemId";
            var refs = (await connection.QueryAsync<string>(sql, new { actionitemId })).ToList();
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

            return new List<ActionItemReferenceResponse> { response };
        }
        public async Task<IEnumerable<ActionItemReferenceResponse>> GetActionItemReferencesAsync(Int32 actionitemId)
        {
            var allResponses = new List<ActionItemReferenceResponse>();

            var documentResponses = await GetActionItemDocumentReferencesAsync(actionitemId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
