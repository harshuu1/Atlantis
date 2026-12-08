using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ActionPriority;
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
using Application.Modules.ActionPriority.Queries;
using Entities.Models.Auth;

using DTOs.ActionPriority.List;
using Services.Helper;
namespace Repositories
{
    public class ActionPriorityRepository(DbContext context, UserInfo userInfo) : IActionPriority
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ActionPriorityModel?> GetActionPriorityById(Int32  actionpriority)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ActionPriorityModel?>(ActionPrioritySQLQuery.GetById, new { Id = actionpriority });


                return result;
        }
        public async Task<List<ActionPriorityModel>> GetAllActionPriority()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ActionPriorityModel>(ActionPrioritySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetActionPriority(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ActionPriority.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ActionPrioritySQLQuery.BaseQuery,
                ActionPrioritySQLQuery.CountQuery,
                orderBy: "ActionPriority.Id",
                tableAlias: "ActionPriority",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ActionPriorityModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetActionPriority_ActionPriorityListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ActionPriority.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ActionPrioritySQLQuery.BaseQuery_ActionPriorityListProfile,
                ActionPrioritySQLQuery.CountQuery_ActionPriorityListProfile,
                orderBy: "ActionPriority.Id",
                tableAlias: "ActionPriority",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ActionPriorityListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateActionPriority(ActionPriorityModel actionpriority)
        {
            actionpriority.CREATEDBY = _userInfo.UserId;
            actionpriority.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ActionPrioritySQLQuery.Create, actionpriority);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ActionPriority" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateActionPriority(ActionPriorityModel actionpriority)
        {
            actionpriority.MODIFIEDBY = _userInfo.UserId;
            actionpriority.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ActionPrioritySQLQuery.Update, actionpriority);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = actionpriority.ID,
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

        public async Task<bool> DeleteActionPriority(Int32 actionpriority)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ActionPrioritySQLQuery.Delete, new { Id = actionpriority });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ActionPriorityForm
        public async Task<CreationResponseModel<Int32>> CreateActionPriorityForm(ActionPriorityModel actionpriority)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ActionPrioritySQLQuery.CreateActionPriorityForm, actionpriority);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateActionPriorityForm(ActionPriorityModel actionpriority)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ActionPrioritySQLQuery.UpdateActionPriorityForm, actionpriority);
             return new CreationResponseModel<Int32>{Id=actionpriority.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ActionPriorityReferenceResponse>> GetActionPriorityAllControlReferencesAsync(Int32 actionpriorityId)
         {
             using var connection = _context.CreateConnection();
             var response = new ActionPriorityReferenceResponse
             {
                ActionPriorityId = actionpriorityId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ActionItem","PriorityId","ActionPriority","PriorityName","Priority","ActionItemForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @actionpriorityId";

               var values = (await connection.QueryAsync<string>(sql, new { actionpriorityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @actionpriorityId";

               var values = (await connection.QueryAsync<string>(sql, new { actionpriorityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ActionPriorityReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ActionPriorityReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<ActionPriorityReferenceResponse>> GetActionPriorityReferencesAsync(Int32 actionpriorityId)
        {
            var allResponses = new List<ActionPriorityReferenceResponse>();

            var checkboxResponses = await GetActionPriorityAllControlReferencesAsync(actionpriorityId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetActionPriorityAllControlReferencesAsync(actionpriorityId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
