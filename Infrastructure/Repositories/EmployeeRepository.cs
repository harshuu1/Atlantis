using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.Employee;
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
using Application.Modules.Employee.Queries;
using Entities.Models.Auth;

using DTOs.Employee.List;
using Services.Helper;
namespace Repositories
{
    public class EmployeeRepository(DbContext context, UserInfo userInfo) : IEmployee
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<EmployeeModel?> GetEmployeeById(Int32  employee)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<EmployeeModel?>(EmployeeSQLQuery.GetById, new { Id = employee });


                return result;
        }
        public async Task<List<EmployeeModel>> GetAllEmployee()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<EmployeeModel>(EmployeeSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetEmployee(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Employee.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
                ["DesignationId_Designation"] = "Designation_alias2.DesignationTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeeSQLQuery.BaseQuery,
                EmployeeSQLQuery.CountQuery,
                orderBy: "Employee.Id",
                tableAlias: "Employee",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<EmployeeModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetEmployee_EmployeeListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "Employee.Id",
                ["DepartmentId_Department"] = "Department_alias1.DepartmentName",
                ["DesignationId_Designation"] = "Designation_alias2.DesignationTitle",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EmployeeSQLQuery.BaseQuery_EmployeeListProfile,
                EmployeeSQLQuery.CountQuery_EmployeeListProfile,
                orderBy: "Employee.Id",
                tableAlias: "Employee",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<EmployeeListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateEmployee(EmployeeModel employee)
        {
            employee.CREATEDBY = _userInfo.UserId;
            employee.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(EmployeeSQLQuery.Create, employee);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create Employee" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateEmployee(EmployeeModel employee)
        {
            employee.MODIFIEDBY = _userInfo.UserId;
            employee.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(EmployeeSQLQuery.Update, employee);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = employee.ID,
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

        public async Task<bool> DeleteEmployee(Int32 employee)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(EmployeeSQLQuery.Delete, new { Id = employee });
            return rows > 0;
        }

        #endregion

        #region Post & Put for EmployeeMasterForm
        public async Task<CreationResponseModel<Int32>> CreateEmployeeMasterForm(EmployeeModel employee)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeeSQLQuery.CreateEmployeeMasterForm, employee);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateEmployeeMasterForm(EmployeeModel employee)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(EmployeeSQLQuery.UpdateEmployeeMasterForm, employee);
             return new CreationResponseModel<Int32>{Id=employee.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<EmployeeReferenceResponse>> GetEmployeeAllControlReferencesAsync(Int32 employeeId)
         {
             using var connection = _context.CreateConnection();
             var response = new EmployeeReferenceResponse
             {
                EmployeeId = employeeId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("HseIncident","ReportedByEmpId","Employee","FirstName","Reported By","HseIncidentForm"),
               ("HseInvestigation","TeamLeadEmpId","Employee","FirstName","Investigation Lead","HseInvestigationForm"),
               ("MedicalClinicLog","PatientEmpId","Employee","FirstName","Patient Employee","MedicalClinicLogForm"),
               ("SafeTrackObservation","ObserverEmpId","Employee","FirstName","Observer","SafeTrackObservationForm"),
               ("ComplianceExecution","AuditorEmpId","Employee","FirstName","Auditor / Inspector","ComplianceExecutionForm"),
               ("PermitToWork","ApplicantEmpId","Employee","FirstName","Permit Applicant","PermitToWorkForm"),
               ("ChangeManagement","CoordinatorEmpId","Employee","FirstName","MOC Coordinator","ChangeManagementForm"),
               ("RiskAssessment","AssessorEmpId","Employee","FirstName","Lead Assessor","RiskAssessmentForm"),
               ("CoshhAssessment","AssessorEmpId","Employee","FirstName","Assessed By","CoshhAssessmentForm"),
               ("JourneyPlan","PrimaryDriverEmpId","Employee","FirstName","Primary Driver","JourneyPlanForm"),
               ("EmployeeCertification","EmployeeId","Employee","FirstName","Employee","EmployeeCertificationForm"),
               ("SafetyMeeting","ChairEmpId","Employee","FirstName","Meeting Chair","SafetyMeetingForm"),
               ("NonConformance","OwnerEmpId","Employee","FirstName","NC Owner","NonConformanceForm"),
               ("FitToWorkRecord","EmployeeId","Employee","FirstName","Employee","FitToWorkRecordForm"),
               ("ActionItem","AssignedEmpId","Employee","FirstName","Responsible Party","ActionItemForm"),
               ("ControlledLibraryDoc","OwnerEmpId","Employee","FirstName","Document Custodian","ControlledLibraryDocForm"),
               ("PortalDiscussion","AuthorEmpId","Employee","FirstName","Author","PortalDiscussionForm"),
               ("AuthorityDelegation","FromEmpId","Employee","FirstName","Delegating Authority","AuthorityDelegationForm"),
               ("TrainingParticipant","EmployeeId","Employee","FirstName","Trainee Employee","TrainingParticipantForm"),
               ("MeetingMinuteItem","OwnerEmpId","Employee","FirstName","Action Owner","MeetingMinuteItemForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @employeeId";

               var values = (await connection.QueryAsync<string>(sql, new { employeeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @employeeId";

               var values = (await connection.QueryAsync<string>(sql, new { employeeId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<EmployeeReferenceResponse> { response };
         }
         private static void InitResponseBuckets(EmployeeReferenceResponse response,string formName,string uiLabel)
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
        private async Task<IEnumerable<EmployeeReferenceResponse>> GetEmployeeDocumentReferencesAsync(Int32 employeeId)
        {
            using var connection = _context.CreateConnection();

            var response = new EmployeeReferenceResponse()
            {
                EmployeeId = employeeId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("EmployeeMasterFormDocument", "EmployeeMasterFormId", "EmployeeMasterFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @employeeId";
            var refs = (await connection.QueryAsync<string>(sql, new { employeeId })).ToList();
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

            return new List<EmployeeReferenceResponse> { response };
        }
        public async Task<IEnumerable<EmployeeReferenceResponse>> GetEmployeeReferencesAsync(Int32 employeeId)
        {
            var allResponses = new List<EmployeeReferenceResponse>();

            var checkboxResponses = await GetEmployeeAllControlReferencesAsync(employeeId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetEmployeeAllControlReferencesAsync(employeeId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            var documentResponses = await GetEmployeeDocumentReferencesAsync(employeeId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
