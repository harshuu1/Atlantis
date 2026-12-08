using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.PermitTypeMaster;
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
using Application.Modules.PermitTypeMaster.Queries;
using Entities.Models.Auth;

using DTOs.PermitTypeMaster.List;
using Services.Helper;
namespace Repositories
{
    public class PermitTypeMasterRepository(DbContext context, UserInfo userInfo) : IPermitTypeMaster
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<PermitTypeMasterModel?> GetPermitTypeMasterById(Int32  permittypemaster)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<PermitTypeMasterModel?>(PermitTypeMasterSQLQuery.GetById, new { Id = permittypemaster });


                return result;
        }
        public async Task<List<PermitTypeMasterModel>> GetAllPermitTypeMaster()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<PermitTypeMasterModel>(PermitTypeMasterSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetPermitTypeMaster(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitTypeMaster.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitTypeMasterSQLQuery.BaseQuery,
                PermitTypeMasterSQLQuery.CountQuery,
                orderBy: "PermitTypeMaster.Id",
                tableAlias: "PermitTypeMaster",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitTypeMasterModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetPermitTypeMaster_PermitTypeMasterListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "PermitTypeMaster.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                PermitTypeMasterSQLQuery.BaseQuery_PermitTypeMasterListProfile,
                PermitTypeMasterSQLQuery.CountQuery_PermitTypeMasterListProfile,
                orderBy: "PermitTypeMaster.Id",
                tableAlias: "PermitTypeMaster",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<PermitTypeMasterListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreatePermitTypeMaster(PermitTypeMasterModel permittypemaster)
        {
            permittypemaster.CREATEDBY = _userInfo.UserId;
            permittypemaster.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(PermitTypeMasterSQLQuery.Create, permittypemaster);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create PermitTypeMaster" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdatePermitTypeMaster(PermitTypeMasterModel permittypemaster)
        {
            permittypemaster.MODIFIEDBY = _userInfo.UserId;
            permittypemaster.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(PermitTypeMasterSQLQuery.Update, permittypemaster);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = permittypemaster.ID,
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

        public async Task<bool> DeletePermitTypeMaster(Int32 permittypemaster)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(PermitTypeMasterSQLQuery.Delete, new { Id = permittypemaster });
            return rows > 0;
        }

        #endregion

        #region Post & Put for PermitTypeMasterForm
        public async Task<CreationResponseModel<Int32>> CreatePermitTypeMasterForm(PermitTypeMasterModel permittypemaster)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitTypeMasterSQLQuery.CreatePermitTypeMasterForm, permittypemaster);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdatePermitTypeMasterForm(PermitTypeMasterModel permittypemaster)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(PermitTypeMasterSQLQuery.UpdatePermitTypeMasterForm, permittypemaster);
             return new CreationResponseModel<Int32>{Id=permittypemaster.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<PermitTypeMasterReferenceResponse>> GetPermitTypeMasterAllControlReferencesAsync(Int32 permittypemasterId)
         {
             using var connection = _context.CreateConnection();
             var response = new PermitTypeMasterReferenceResponse
             {
                PermitTypeMasterId = permittypemasterId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PermitPrecaution","PermitTypeId","PermitTypeMaster","PermitTypeName","Permit Type","PermitPrecautionForm"),
               ("PermitToWork","PermitTypeId","PermitTypeMaster","PermitTypeName","Permit Type","PermitToWorkForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @permittypemasterId";

               var values = (await connection.QueryAsync<string>(sql, new { permittypemasterId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @permittypemasterId";

               var values = (await connection.QueryAsync<string>(sql, new { permittypemasterId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<PermitTypeMasterReferenceResponse> { response };
         }
         private static void InitResponseBuckets(PermitTypeMasterReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<PermitTypeMasterReferenceResponse>> GetPermitTypeMasterReferencesAsync(Int32 permittypemasterId)
        {
            var allResponses = new List<PermitTypeMasterReferenceResponse>();

            var checkboxResponses = await GetPermitTypeMasterAllControlReferencesAsync(permittypemasterId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetPermitTypeMasterAllControlReferencesAsync(permittypemasterId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
