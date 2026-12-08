using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.RootCauseFactor;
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
using Application.Modules.RootCauseFactor.Queries;
using Entities.Models.Auth;

using DTOs.RootCauseFactor.List;
using Services.Helper;
namespace Repositories
{
    public class RootCauseFactorRepository(DbContext context, UserInfo userInfo) : IRootCauseFactor
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<RootCauseFactorModel?> GetRootCauseFactorById(Int32  rootcausefactor)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<RootCauseFactorModel?>(RootCauseFactorSQLQuery.GetById, new { Id = rootcausefactor });


                return result;
        }
        public async Task<List<RootCauseFactorModel>> GetAllRootCauseFactor()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<RootCauseFactorModel>(RootCauseFactorSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetRootCauseFactor(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RootCauseFactor.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RootCauseFactorSQLQuery.BaseQuery,
                RootCauseFactorSQLQuery.CountQuery,
                orderBy: "RootCauseFactor.Id",
                tableAlias: "RootCauseFactor",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RootCauseFactorModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetRootCauseFactor_RootCauseFactorListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RootCauseFactor.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RootCauseFactorSQLQuery.BaseQuery_RootCauseFactorListProfile,
                RootCauseFactorSQLQuery.CountQuery_RootCauseFactorListProfile,
                orderBy: "RootCauseFactor.Id",
                tableAlias: "RootCauseFactor",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RootCauseFactorListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateRootCauseFactor(RootCauseFactorModel rootcausefactor)
        {
            rootcausefactor.CREATEDBY = _userInfo.UserId;
            rootcausefactor.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(RootCauseFactorSQLQuery.Create, rootcausefactor);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create RootCauseFactor" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateRootCauseFactor(RootCauseFactorModel rootcausefactor)
        {
            rootcausefactor.MODIFIEDBY = _userInfo.UserId;
            rootcausefactor.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(RootCauseFactorSQLQuery.Update, rootcausefactor);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = rootcausefactor.ID,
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

        public async Task<bool> DeleteRootCauseFactor(Int32 rootcausefactor)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(RootCauseFactorSQLQuery.Delete, new { Id = rootcausefactor });
            return rows > 0;
        }

        #endregion

        #region Post & Put for RootCauseFactorForm
        public async Task<CreationResponseModel<Int32>> CreateRootCauseFactorForm(RootCauseFactorModel rootcausefactor)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RootCauseFactorSQLQuery.CreateRootCauseFactorForm, rootcausefactor);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateRootCauseFactorForm(RootCauseFactorModel rootcausefactor)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RootCauseFactorSQLQuery.UpdateRootCauseFactorForm, rootcausefactor);
             return new CreationResponseModel<Int32>{Id=rootcausefactor.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<RootCauseFactorReferenceResponse>> GetRootCauseFactorAllControlReferencesAsync(Int32 rootcausefactorId)
         {
             using var connection = _context.CreateConnection();
             var response = new RootCauseFactorReferenceResponse
             {
                RootCauseFactorId = rootcausefactorId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ServiceQualityEvent","RootCauseId","RootCauseFactor","FactorName","SQ Root Cause","ServiceQualityEventForm"),
               ("NonConformance","PossibleCauseId","RootCauseFactor","FactorName","Possible Root Cause","NonConformanceForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("HseInvestigation_RootCauseFactors","RootCauseFactor","rootcausefactorId","HseInvestigation","FactorName","Root Cause Factors","RootCauseFactors","ID","HseInvestigationForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @rootcausefactorId";

               var values = (await connection.QueryAsync<string>(sql, new { rootcausefactorId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @rootcausefactorId";

               var values = (await connection.QueryAsync<string>(sql, new { rootcausefactorId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<RootCauseFactorReferenceResponse> { response };
         }
         private static void InitResponseBuckets(RootCauseFactorReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<RootCauseFactorReferenceResponse>> GetRootCauseFactorReferencesAsync(Int32 rootcausefactorId)
        {
            var allResponses = new List<RootCauseFactorReferenceResponse>();

            var checkboxResponses = await GetRootCauseFactorAllControlReferencesAsync(rootcausefactorId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetRootCauseFactorAllControlReferencesAsync(rootcausefactorId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
