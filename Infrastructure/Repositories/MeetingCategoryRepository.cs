using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.MeetingCategory;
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
using Application.Modules.MeetingCategory.Queries;
using Entities.Models.Auth;

using DTOs.MeetingCategory.List;
using Services.Helper;
namespace Repositories
{
    public class MeetingCategoryRepository(DbContext context, UserInfo userInfo) : IMeetingCategory
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<MeetingCategoryModel?> GetMeetingCategoryById(Int32  meetingcategory)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<MeetingCategoryModel?>(MeetingCategorySQLQuery.GetById, new { Id = meetingcategory });


                return result;
        }
        public async Task<List<MeetingCategoryModel>> GetAllMeetingCategory()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<MeetingCategoryModel>(MeetingCategorySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetMeetingCategory(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MeetingCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MeetingCategorySQLQuery.BaseQuery,
                MeetingCategorySQLQuery.CountQuery,
                orderBy: "MeetingCategory.Id",
                tableAlias: "MeetingCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<MeetingCategoryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetMeetingCategory_MeetingCategoryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MeetingCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MeetingCategorySQLQuery.BaseQuery_MeetingCategoryListProfile,
                MeetingCategorySQLQuery.CountQuery_MeetingCategoryListProfile,
                orderBy: "MeetingCategory.Id",
                tableAlias: "MeetingCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<MeetingCategoryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateMeetingCategory(MeetingCategoryModel meetingcategory)
        {
            meetingcategory.CREATEDBY = _userInfo.UserId;
            meetingcategory.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(MeetingCategorySQLQuery.Create, meetingcategory);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create MeetingCategory" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateMeetingCategory(MeetingCategoryModel meetingcategory)
        {
            meetingcategory.MODIFIEDBY = _userInfo.UserId;
            meetingcategory.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(MeetingCategorySQLQuery.Update, meetingcategory);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = meetingcategory.ID,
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

        public async Task<bool> DeleteMeetingCategory(Int32 meetingcategory)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(MeetingCategorySQLQuery.Delete, new { Id = meetingcategory });
            return rows > 0;
        }

        #endregion

        #region Post & Put for MeetingCategoryForm
        public async Task<CreationResponseModel<Int32>> CreateMeetingCategoryForm(MeetingCategoryModel meetingcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(MeetingCategorySQLQuery.CreateMeetingCategoryForm, meetingcategory);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateMeetingCategoryForm(MeetingCategoryModel meetingcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(MeetingCategorySQLQuery.UpdateMeetingCategoryForm, meetingcategory);
             return new CreationResponseModel<Int32>{Id=meetingcategory.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<MeetingCategoryReferenceResponse>> GetMeetingCategoryAllControlReferencesAsync(Int32 meetingcategoryId)
         {
             using var connection = _context.CreateConnection();
             var response = new MeetingCategoryReferenceResponse
             {
                MeetingCategoryId = meetingcategoryId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("SafetyMeeting","MeetingCategoryId","MeetingCategory","MeetingTypeName","Meeting Type","SafetyMeetingForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @meetingcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { meetingcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @meetingcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { meetingcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<MeetingCategoryReferenceResponse> { response };
         }
         private static void InitResponseBuckets(MeetingCategoryReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<MeetingCategoryReferenceResponse>> GetMeetingCategoryReferencesAsync(Int32 meetingcategoryId)
        {
            var allResponses = new List<MeetingCategoryReferenceResponse>();

            var checkboxResponses = await GetMeetingCategoryAllControlReferencesAsync(meetingcategoryId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetMeetingCategoryAllControlReferencesAsync(meetingcategoryId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
