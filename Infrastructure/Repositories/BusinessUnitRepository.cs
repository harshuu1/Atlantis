using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.BusinessUnit;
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
using Application.Modules.BusinessUnit.Queries;
using Entities.Models.Auth;

using DTOs.BusinessUnit.List;
using Services.Helper;
namespace Repositories
{
    public class BusinessUnitRepository(DbContext context, UserInfo userInfo) : IBusinessUnit
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<BusinessUnitModel?> GetBusinessUnitById(Int32  businessunit)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<BusinessUnitModel?>(BusinessUnitSQLQuery.GetById, new { Id = businessunit });


                return result;
        }
        public async Task<List<BusinessUnitModel>> GetAllBusinessUnit()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<BusinessUnitModel>(BusinessUnitSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetBusinessUnit(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "BusinessUnit.Id",
                ["CompanyId_CompanyEntity"] = "CompanyEntity_alias1.CompanyName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                BusinessUnitSQLQuery.BaseQuery,
                BusinessUnitSQLQuery.CountQuery,
                orderBy: "BusinessUnit.Id",
                tableAlias: "BusinessUnit",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<BusinessUnitModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetBusinessUnit_BusinessUnitListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "BusinessUnit.Id",
                ["CompanyId_CompanyEntity"] = "CompanyEntity_alias1.CompanyName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                BusinessUnitSQLQuery.BaseQuery_BusinessUnitListProfile,
                BusinessUnitSQLQuery.CountQuery_BusinessUnitListProfile,
                orderBy: "BusinessUnit.Id",
                tableAlias: "BusinessUnit",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<BusinessUnitListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateBusinessUnit(BusinessUnitModel businessunit)
        {
            businessunit.CREATEDBY = _userInfo.UserId;
            businessunit.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(BusinessUnitSQLQuery.Create, businessunit);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create BusinessUnit" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateBusinessUnit(BusinessUnitModel businessunit)
        {
            businessunit.MODIFIEDBY = _userInfo.UserId;
            businessunit.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(BusinessUnitSQLQuery.Update, businessunit);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = businessunit.ID,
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

        public async Task<bool> DeleteBusinessUnit(Int32 businessunit)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(BusinessUnitSQLQuery.Delete, new { Id = businessunit });
            return rows > 0;
        }

        #endregion

        #region Post & Put for BusinessUnitForm
        public async Task<CreationResponseModel<Int32>> CreateBusinessUnitForm(BusinessUnitModel businessunit)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(BusinessUnitSQLQuery.CreateBusinessUnitForm, businessunit);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateBusinessUnitForm(BusinessUnitModel businessunit)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(BusinessUnitSQLQuery.UpdateBusinessUnitForm, businessunit);
             return new CreationResponseModel<Int32>{Id=businessunit.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<BusinessUnitReferenceResponse>> GetBusinessUnitAllControlReferencesAsync(Int32 businessunitId)
         {
             using var connection = _context.CreateConnection();
             var response = new BusinessUnitReferenceResponse
             {
                BusinessUnitId = businessunitId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("OperationalSite","PlantId","BusinessUnit","BuName","Business Unit","OperationalSiteForm"),
               ("WorkLocation","PlantId","BusinessUnit","BuName","Business Unit","WorkLocationForm"),
               ("CrewShift","PlantId","BusinessUnit","BuName","Business Unit","CrewShiftForm"),
               ("HseIncident","PlantId","BusinessUnit","BuName","Business Unit","HseIncidentForm"),
               ("HseInvestigation","PlantId","BusinessUnit","BuName","Business Unit","HseInvestigationForm"),
               ("MedicalClinicLog","PlantId","BusinessUnit","BuName","Business Unit","MedicalClinicLogForm"),
               ("HseSafetyAlert","PlantId","BusinessUnit","BuName","Issuing Business Unit","HseSafetyAlertForm"),
               ("ServiceQualityEvent","PlantId","BusinessUnit","BuName","Business Unit","ServiceQualityEventForm"),
               ("SafeTrackObservation","PlantId","BusinessUnit","BuName","Business Unit","SafeTrackObservationForm"),
               ("ComplianceExecution","PlantId","BusinessUnit","BuName","Business Unit","ComplianceExecutionForm"),
               ("PermitToWork","PlantId","BusinessUnit","BuName","Business Unit","PermitToWorkForm"),
               ("ChangeManagement","PlantId","BusinessUnit","BuName","Business Unit","ChangeManagementForm"),
               ("RiskAssessment","PlantId","BusinessUnit","BuName","Business Unit","RiskAssessmentForm"),
               ("CoshhAssessment","PlantId","BusinessUnit","BuName","Business Unit","CoshhAssessmentForm"),
               ("FoodSafetyIncident","PlantId","BusinessUnit","BuName","Business Unit","FoodSafetyIncidentForm"),
               ("JourneyVehicle","PlantId","BusinessUnit","BuName","Business Unit","JourneyVehicleForm"),
               ("JourneyPlan","PlantId","BusinessUnit","BuName","Business Unit","JourneyPlanForm"),
               ("TrainingSession","PlantId","BusinessUnit","BuName","Business Unit","TrainingSessionForm"),
               ("EmployeeCertification","PlantId","BusinessUnit","BuName","Business Unit","EmployeeCertificationForm"),
               ("EquipmentRegistry","PlantId","BusinessUnit","BuName","Business Unit","EquipmentRegistryForm"),
               ("SafetyMeeting","PlantId","BusinessUnit","BuName","Business Unit","SafetyMeetingForm"),
               ("NonConformance","PlantId","BusinessUnit","BuName","Business Unit","NonConformanceForm"),
               ("FitToWorkRecord","PlantId","BusinessUnit","BuName","Business Unit","FitToWorkRecordForm"),
               ("ActionItem","PlantId","BusinessUnit","BuName","Business Unit","ActionItemForm"),
               ("OperationalMetricsSheet","PlantId","BusinessUnit","BuName","Business Unit","OperationalMetricsSheetForm"),
               ("ControlledLibraryDoc","PlantId","BusinessUnit","BuName","Business Unit","ControlledLibraryDocForm"),
               ("PortalDiscussion","PlantId","BusinessUnit","BuName","Business Unit","PortalDiscussionForm"),
               ("SystemNotification","PlantId","BusinessUnit","BuName","Business Unit","SystemNotificationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
                   ("HseSafetyAlert_TargetBusinessUnits","BusinessUnit","businessunitId","HseSafetyAlert","BuName","Target Business Units","TargetBusinessUnits","ID","HseSafetyAlertForm"),
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @businessunitId";

               var values = (await connection.QueryAsync<string>(sql, new { businessunitId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @businessunitId";

               var values = (await connection.QueryAsync<string>(sql, new { businessunitId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<BusinessUnitReferenceResponse> { response };
         }
         private static void InitResponseBuckets(BusinessUnitReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<BusinessUnitReferenceResponse>> GetBusinessUnitReferencesAsync(Int32 businessunitId)
        {
            var allResponses = new List<BusinessUnitReferenceResponse>();

            var checkboxResponses = await GetBusinessUnitAllControlReferencesAsync(businessunitId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetBusinessUnitAllControlReferencesAsync(businessunitId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
