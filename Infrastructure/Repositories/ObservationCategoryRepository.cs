using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ObservationCategory;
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
using Application.Modules.ObservationCategory.Queries;
using Entities.Models.Auth;

using DTOs.ObservationCategory.List;
using Services.Helper;
namespace Repositories
{
    public class ObservationCategoryRepository(DbContext context, UserInfo userInfo) : IObservationCategory
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ObservationCategoryModel?> GetObservationCategoryById(Int32  observationcategory)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ObservationCategoryModel?>(ObservationCategorySQLQuery.GetById, new { Id = observationcategory });


                return result;
        }
        public async Task<List<ObservationCategoryModel>> GetAllObservationCategory()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ObservationCategoryModel>(ObservationCategorySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetObservationCategory(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ObservationCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ObservationCategorySQLQuery.BaseQuery,
                ObservationCategorySQLQuery.CountQuery,
                orderBy: "ObservationCategory.Id",
                tableAlias: "ObservationCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ObservationCategoryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetObservationCategory_ObservationCategoryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ObservationCategory.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ObservationCategorySQLQuery.BaseQuery_ObservationCategoryListProfile,
                ObservationCategorySQLQuery.CountQuery_ObservationCategoryListProfile,
                orderBy: "ObservationCategory.Id",
                tableAlias: "ObservationCategory",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ObservationCategoryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateObservationCategory(ObservationCategoryModel observationcategory)
        {
            observationcategory.CREATEDBY = _userInfo.UserId;
            observationcategory.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ObservationCategorySQLQuery.Create, observationcategory);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ObservationCategory" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateObservationCategory(ObservationCategoryModel observationcategory)
        {
            observationcategory.MODIFIEDBY = _userInfo.UserId;
            observationcategory.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ObservationCategorySQLQuery.Update, observationcategory);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = observationcategory.ID,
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

        public async Task<bool> DeleteObservationCategory(Int32 observationcategory)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ObservationCategorySQLQuery.Delete, new { Id = observationcategory });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ObservationCategoryForm
        public async Task<CreationResponseModel<Int32>> CreateObservationCategoryForm(ObservationCategoryModel observationcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ObservationCategorySQLQuery.CreateObservationCategoryForm, observationcategory);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateObservationCategoryForm(ObservationCategoryModel observationcategory)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ObservationCategorySQLQuery.UpdateObservationCategoryForm, observationcategory);
             return new CreationResponseModel<Int32>{Id=observationcategory.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ObservationCategoryReferenceResponse>> GetObservationCategoryAllControlReferencesAsync(Int32 observationcategoryId)
         {
             using var connection = _context.CreateConnection();
             var response = new ObservationCategoryReferenceResponse
             {
                ObservationCategoryId = observationcategoryId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("SafeTrackObservation","ObsCategoryId","ObservationCategory","ObsCategoryName","Primary Category","SafeTrackObservationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("SafeTrackObservation_ObservationTypes","ObservationCategory","observationcategoryId","SafeTrackObservation","ObsCategoryName","Observed Behaviors","ObservationTypes","ID","SafeTrackObservationForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @observationcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { observationcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @observationcategoryId";

               var values = (await connection.QueryAsync<string>(sql, new { observationcategoryId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ObservationCategoryReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ObservationCategoryReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ObservationCategoryReferenceResponse>> GetObservationCategoryReferencesAsync(Int32 observationcategoryId)
        {
            var allResponses = new List<ObservationCategoryReferenceResponse>();

            var checkboxResponses = await GetObservationCategoryAllControlReferencesAsync(observationcategoryId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetObservationCategoryAllControlReferencesAsync(observationcategoryId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
