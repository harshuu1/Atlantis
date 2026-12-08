using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.IncidentCategory;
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
using Application.Modules.IncidentCategory.Queries;
using Entities.Models.Auth;

using DTOs.IncidentCategory.List;
using Services.Helper;
namespace Repositories
{
    public class IncidentCategoryRepository(DbContext context, UserInfo userInfo) : IIncidentCategory
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<IncidentCategoryModel?> GetIncidentCategoryById(Int32  incidentcategory)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<IncidentCategoryModel?>(IncidentCategorySQLQuery.GetById, new { Id = incidentcategory });


                return result;
        }
        public async Task<List<IncidentCategoryModel>> GetAllIncidentCategory()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<IncidentCategoryModel>(IncidentCategorySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetIncidentCategory(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IncidentCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IncidentCategorySQLQuery.BaseQuery,
                IncidentCategorySQLQuery.CountQuery,
                orderBy: "IncidentCategory.Id",
                tableAlias: "IncidentCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<IncidentCategoryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetIncidentCategory_IncidentCategoryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "IncidentCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                IncidentCategorySQLQuery.BaseQuery_IncidentCategoryListProfile,
                IncidentCategorySQLQuery.CountQuery_IncidentCategoryListProfile,
                orderBy: "IncidentCategory.Id",
                tableAlias: "IncidentCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<IncidentCategoryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateIncidentCategory(IncidentCategoryModel incidentcategory)
        {
            incidentcategory.CREATEDBY = _userInfo.UserId;
            incidentcategory.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(IncidentCategorySQLQuery.Create, incidentcategory);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create IncidentCategory" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateIncidentCategory(IncidentCategoryModel incidentcategory)
        {
            incidentcategory.MODIFIEDBY = _userInfo.UserId;
            incidentcategory.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(IncidentCategorySQLQuery.Update, incidentcategory);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = incidentcategory.ID,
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

        public async Task<bool> DeleteIncidentCategory(Int32 incidentcategory)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(IncidentCategorySQLQuery.Delete, new { Id = incidentcategory });
            return rows > 0;
        }

        #endregion

        #region Post & Put for IncidentCategoryForm
        public async Task<CreationResponseModel<Int32>> CreateIncidentCategoryForm(IncidentCategoryModel incidentcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(IncidentCategorySQLQuery.CreateIncidentCategoryForm, incidentcategory);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateIncidentCategoryForm(IncidentCategoryModel incidentcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(IncidentCategorySQLQuery.UpdateIncidentCategoryForm, incidentcategory);
             return new CreationResponseModel<Int32>{Id=incidentcategory.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<IncidentCategoryReferenceResponse>> GetIncidentCategoryAllControlReferencesAsync(Int32 incidentcategoryId)
         {
             using var connection = _context.CreateConnection();
             var response = new IncidentCategoryReferenceResponse
             {
                IncidentCategoryId = incidentcategoryId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HseIncident","IncidentCategoryId","IncidentCategory","CategoryName","Incident Type","HseIncidentForm"),
               ("ServiceQualityEvent","SqCategoryId","IncidentCategory","CategoryName","SQ Category","ServiceQualityEventForm"),
               ("NonConformance","NcCategoryId","IncidentCategory","CategoryName","NC Classification","NonConformanceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @incidentcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { incidentcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @incidentcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { incidentcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<IncidentCategoryReferenceResponse> { response };
         }
         private static void InitResponseBuckets(IncidentCategoryReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<IncidentCategoryReferenceResponse>> GetIncidentCategoryReferencesAsync(Int32 incidentcategoryId)
        {
            var allResponses = new List<IncidentCategoryReferenceResponse>();

            var checkboxResponses = await GetIncidentCategoryAllControlReferencesAsync(incidentcategoryId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetIncidentCategoryAllControlReferencesAsync(incidentcategoryId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
