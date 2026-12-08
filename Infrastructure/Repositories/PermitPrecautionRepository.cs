using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PermitPrecaution;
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
using Application.Modules.PermitPrecaution.Queries;
using Entities.Models.Auth;

using DTOs.PermitPrecaution.List;
using Services.Helper;
namespace Repositories
{
    public class PermitPrecautionRepository(DbContext context, UserInfo userInfo) : IPermitPrecaution
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PermitPrecautionModel?> GetPermitPrecautionById(Int32  permitprecaution)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PermitPrecautionModel?>(PermitPrecautionSQLQuery.GetById, new { Id = permitprecaution });


                return result;
        }
        public async Task<List<PermitPrecautionModel>> GetAllPermitPrecaution()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PermitPrecautionModel>(PermitPrecautionSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPermitPrecaution(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitPrecaution.Id",
                ["PermitTypeId_PermitTypeMaster"] = "PermitTypeMaster_alias1.PermitTypeName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitPrecautionSQLQuery.BaseQuery,
                PermitPrecautionSQLQuery.CountQuery,
                orderBy: "PermitPrecaution.Id",
                tableAlias: "PermitPrecaution",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitPrecautionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPermitPrecaution_PermitPrecautionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitPrecaution.Id",
                ["PermitTypeId_PermitTypeMaster"] = "PermitTypeMaster_alias1.PermitTypeName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitPrecautionSQLQuery.BaseQuery_PermitPrecautionListProfile,
                PermitPrecautionSQLQuery.CountQuery_PermitPrecautionListProfile,
                orderBy: "PermitPrecaution.Id",
                tableAlias: "PermitPrecaution",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitPrecautionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePermitPrecaution(PermitPrecautionModel permitprecaution)
        {
            permitprecaution.CREATEDBY = _userInfo.UserId;
            permitprecaution.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PermitPrecautionSQLQuery.Create, permitprecaution);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PermitPrecaution" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecaution(PermitPrecautionModel permitprecaution)
        {
            permitprecaution.MODIFIEDBY = _userInfo.UserId;
            permitprecaution.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PermitPrecautionSQLQuery.Update, permitprecaution);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = permitprecaution.ID,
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

        public async Task<bool> DeletePermitPrecaution(Int32 permitprecaution)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PermitPrecautionSQLQuery.Delete, new { Id = permitprecaution });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PermitPrecautionForm
        public async Task<CreationResponseModel<Int32>> CreatePermitPrecautionForm(PermitPrecautionModel permitprecaution)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitPrecautionSQLQuery.CreatePermitPrecautionForm, permitprecaution);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePermitPrecautionForm(PermitPrecautionModel permitprecaution)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitPrecautionSQLQuery.UpdatePermitPrecautionForm, permitprecaution);
             return new CreationResponseModel<Int32>{Id=permitprecaution.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<PermitPrecautionReferenceResponse>> GetPermitPrecautionAllControlReferencesAsync(Int32 permitprecautionId)
         {
             using var connection = _context.CreateConnection();
             var response = new PermitPrecautionReferenceResponse
             {
                PermitPrecautionId = permitprecautionId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PermitPrecautionLog","PrecautionId","PermitPrecaution","PrecautionTitle","Precaution","PermitPrecautionLogForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("PermitToWork_PrecautionsSelected","PermitPrecaution","permitprecautionId","PermitToWork","PrecautionTitle","Required Precautions","PrecautionsSelected","ID","PermitToWorkForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @permitprecautionId";

               var values = (await connection.QueryAsync<string>(sql, new { permitprecautionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @permitprecautionId";

               var values = (await connection.QueryAsync<string>(sql, new { permitprecautionId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<PermitPrecautionReferenceResponse> { response };
         }
         private static void InitResponseBuckets(PermitPrecautionReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<PermitPrecautionReferenceResponse>> GetPermitPrecautionReferencesAsync(Int32 permitprecautionId)
        {
            var allResponses = new List<PermitPrecautionReferenceResponse>();

            var checkboxResponses = await GetPermitPrecautionAllControlReferencesAsync(permitprecautionId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetPermitPrecautionAllControlReferencesAsync(permitprecautionId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
