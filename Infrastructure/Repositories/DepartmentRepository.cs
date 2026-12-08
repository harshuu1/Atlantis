using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.Department;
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
using Application.Modules.Department.Queries;
using Entities.Models.Auth;

using DTOs.Department.List;
using Services.Helper;
namespace Repositories
{
    public class DepartmentRepository(DbContext context, UserInfo userInfo) : IDepartment
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<DepartmentModel?> GetDepartmentById(Int32  department)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<DepartmentModel?>(DepartmentSQLQuery.GetById, new { Id = department });


                return result;
        }
        public async Task<List<DepartmentModel>> GetAllDepartment()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<DepartmentModel>(DepartmentSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetDepartment(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Department.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DepartmentSQLQuery.BaseQuery,
                DepartmentSQLQuery.CountQuery,
                orderBy: "Department.Id",
                tableAlias: "Department",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<DepartmentModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetDepartment_DepartmentListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Department.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                DepartmentSQLQuery.BaseQuery_DepartmentListProfile,
                DepartmentSQLQuery.CountQuery_DepartmentListProfile,
                orderBy: "Department.Id",
                tableAlias: "Department",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<DepartmentListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateDepartment(DepartmentModel department)
        {
            department.CREATEDBY = _userInfo.UserId;
            department.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(DepartmentSQLQuery.Create, department);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create Department" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateDepartment(DepartmentModel department)
        {
            department.MODIFIEDBY = _userInfo.UserId;
            department.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(DepartmentSQLQuery.Update, department);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = department.ID,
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

        public async Task<bool> DeleteDepartment(Int32 department)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(DepartmentSQLQuery.Delete, new { Id = department });
            return rows > 0;
        }

        #endregion

        #region Post & Put for DepartmentMasterForm
        public async Task<CreationResponseModel<Int32>> CreateDepartmentMasterForm(DepartmentModel department)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(DepartmentSQLQuery.CreateDepartmentMasterForm, department);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateDepartmentMasterForm(DepartmentModel department)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(DepartmentSQLQuery.UpdateDepartmentMasterForm, department);
             return new CreationResponseModel<Int32>{Id=department.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<DepartmentReferenceResponse>> GetDepartmentAllControlReferencesAsync(Int32 departmentId)
         {
             using var connection = _context.CreateConnection();
             var response = new DepartmentReferenceResponse
             {
                DepartmentId = departmentId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("Employee","DepartmentId","Department","DepartmentName","Department","EmployeeMasterForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @departmentId";

               var values = (await connection.QueryAsync<string>(sql, new { departmentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @departmentId";

               var values = (await connection.QueryAsync<string>(sql, new { departmentId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<DepartmentReferenceResponse> { response };
         }
         private static void InitResponseBuckets(DepartmentReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<DepartmentReferenceResponse>> GetDepartmentReferencesAsync(Int32 departmentId)
        {
            var allResponses = new List<DepartmentReferenceResponse>();

            var checkboxResponses = await GetDepartmentAllControlReferencesAsync(departmentId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetDepartmentAllControlReferencesAsync(departmentId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
