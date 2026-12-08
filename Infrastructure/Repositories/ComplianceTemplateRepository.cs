using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ComplianceTemplate;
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
using Application.Modules.ComplianceTemplate.Queries;
using Entities.Models.Auth;

using DTOs.ComplianceTemplate.List;
using Services.Helper;
namespace Repositories
{
    public class ComplianceTemplateRepository(DbContext context, UserInfo userInfo) : IComplianceTemplate
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ComplianceTemplateModel?> GetComplianceTemplateById(Int32  compliancetemplate)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ComplianceTemplateModel?>(ComplianceTemplateSQLQuery.GetById, new { Id = compliancetemplate });


                return result;
        }
        public async Task<List<ComplianceTemplateModel>> GetAllComplianceTemplate()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ComplianceTemplateModel>(ComplianceTemplateSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetComplianceTemplate(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ComplianceTemplate.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ComplianceTemplateSQLQuery.BaseQuery,
                ComplianceTemplateSQLQuery.CountQuery,
                orderBy: "ComplianceTemplate.Id",
                tableAlias: "ComplianceTemplate",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ComplianceTemplateModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetComplianceTemplate_ComplianceTemplateListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ComplianceTemplate.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ComplianceTemplateSQLQuery.BaseQuery_ComplianceTemplateListProfile,
                ComplianceTemplateSQLQuery.CountQuery_ComplianceTemplateListProfile,
                orderBy: "ComplianceTemplate.Id",
                tableAlias: "ComplianceTemplate",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ComplianceTemplateListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateComplianceTemplate(ComplianceTemplateModel compliancetemplate)
        {
            compliancetemplate.CREATEDBY = _userInfo.UserId;
            compliancetemplate.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ComplianceTemplateSQLQuery.Create, compliancetemplate);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ComplianceTemplate" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateComplianceTemplate(ComplianceTemplateModel compliancetemplate)
        {
            compliancetemplate.MODIFIEDBY = _userInfo.UserId;
            compliancetemplate.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ComplianceTemplateSQLQuery.Update, compliancetemplate);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = compliancetemplate.ID,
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

        public async Task<bool> DeleteComplianceTemplate(Int32 compliancetemplate)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ComplianceTemplateSQLQuery.Delete, new { Id = compliancetemplate });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ComplianceTemplateForm
        public async Task<CreationResponseModel<Int32>> CreateComplianceTemplateForm(ComplianceTemplateModel compliancetemplate)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ComplianceTemplateSQLQuery.CreateComplianceTemplateForm, compliancetemplate);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateComplianceTemplateForm(ComplianceTemplateModel compliancetemplate)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ComplianceTemplateSQLQuery.UpdateComplianceTemplateForm, compliancetemplate);
             return new CreationResponseModel<Int32>{Id=compliancetemplate.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ComplianceTemplateReferenceResponse>> GetComplianceTemplateAllControlReferencesAsync(Int32 compliancetemplateId)
         {
             using var connection = _context.CreateConnection();
             var response = new ComplianceTemplateReferenceResponse
             {
                ComplianceTemplateId = compliancetemplateId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ComplianceExecution","TemplateId","ComplianceTemplate","TemplateTitle","Checklist Template","ComplianceExecutionForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @compliancetemplateId";

               var values = (await connection.QueryAsync<string>(sql, new { compliancetemplateId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @compliancetemplateId";

               var values = (await connection.QueryAsync<string>(sql, new { compliancetemplateId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ComplianceTemplateReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ComplianceTemplateReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ComplianceTemplateReferenceResponse>> GetComplianceTemplateReferencesAsync(Int32 compliancetemplateId)
        {
            var allResponses = new List<ComplianceTemplateReferenceResponse>();

            var checkboxResponses = await GetComplianceTemplateAllControlReferencesAsync(compliancetemplateId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetComplianceTemplateAllControlReferencesAsync(compliancetemplateId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var ParentchildReference = await  GetComplianceTemplateParentChildReferencesAsync(compliancetemplateId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<ComplianceTemplateReferenceResponse>> GetComplianceTemplateParentChildReferencesAsync(Int32 compliancetemplateId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new ComplianceTemplateReferenceResponse()
              {
                  ParentIdColumn = compliancetemplateId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
                  ("checklistquestion", "compliancetemplateId", "ChecklistQuestion", "QuestionOrder", "Order"),
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = compliancetemplateId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                   if (!records.Any())
                       continue;

                   response.HasChildReferences = true;
                   if (!response.ChildTableNames.Contains(cleanFormName))
                       response.ChildTableNames.Add(cleanFormName);

                   response.DisplayColumnByTable.TryAdd(cleanFormName, child.UiDisplayName);
                   response.NamesByTable.TryAdd(cleanFormName, new List<string>());
                   response.NamesByTable[cleanFormName].AddRange(records);

                   if (!showAll && response.NamesByTable[cleanFormName].Count > 3)
                   {
                      int remaining = response.NamesByTable[cleanFormName].Count - 3;
                      response.MoreCountByTable[cleanFormName] = remaining;
                      response.MoreCountByTable[cleanFormName] = remaining;

                      var visible = response.NamesByTable[cleanFormName].Take(3).ToList();
                      visible.Add($"+{remaining} more...");
                      response.NamesByTable[cleanFormName] = visible;
                   }
               }
         return new List<ComplianceTemplateReferenceResponse> { response };
      }

    #endregion
    }
}
