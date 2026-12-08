import React from 'react';
import type { RouteObject } from 'react-router-dom';

const Department_DepartmentMasterFormDetails = React.lazy(() => import('../pages/generated/Department/DepartmentMasterFormDetails'));
const Department_DepartmentMasterFormList = React.lazy(() => import('../pages/generated/Department/DepartmentMasterFormList'));
const Designation_DesignationMasterFormDetails = React.lazy(() => import('../pages/generated/Designation/DesignationMasterFormDetails'));
const Designation_DesignationMasterFormList = React.lazy(() => import('../pages/generated/Designation/DesignationMasterFormList'));
const Employee_EmployeeMasterFormDetails = React.lazy(() => import('../pages/generated/Employee/EmployeeMasterFormDetails'));
const Employee_EmployeeMasterFormList = React.lazy(() => import('../pages/generated/Employee/EmployeeMasterFormList'));
const CompanyEntity_CompanyEntityFormDetails = React.lazy(() => import('../pages/generated/CompanyEntity/CompanyEntityFormDetails'));
const CompanyEntity_CompanyEntityFormList = React.lazy(() => import('../pages/generated/CompanyEntity/CompanyEntityFormList'));
const BusinessUnit_BusinessUnitFormDetails = React.lazy(() => import('../pages/generated/BusinessUnit/BusinessUnitFormDetails'));
const BusinessUnit_BusinessUnitFormList = React.lazy(() => import('../pages/generated/BusinessUnit/BusinessUnitFormList'));
const OperationalSite_OperationalSiteFormDetails = React.lazy(() => import('../pages/generated/OperationalSite/OperationalSiteFormDetails'));
const OperationalSite_OperationalSiteFormList = React.lazy(() => import('../pages/generated/OperationalSite/OperationalSiteFormList'));
const WorkLocation_WorkLocationFormDetails = React.lazy(() => import('../pages/generated/WorkLocation/WorkLocationFormDetails'));
const WorkLocation_WorkLocationFormList = React.lazy(() => import('../pages/generated/WorkLocation/WorkLocationFormList'));
const CrewShift_CrewShiftFormDetails = React.lazy(() => import('../pages/generated/CrewShift/CrewShiftFormDetails'));
const CrewShift_CrewShiftFormList = React.lazy(() => import('../pages/generated/CrewShift/CrewShiftFormList'));
const ContractorFirm_ContractorFirmFormDetails = React.lazy(() => import('../pages/generated/ContractorFirm/ContractorFirmFormDetails'));
const ContractorFirm_ContractorFirmFormList = React.lazy(() => import('../pages/generated/ContractorFirm/ContractorFirmFormList'));
const IncidentCategory_IncidentCategoryFormDetails = React.lazy(() => import('../pages/generated/IncidentCategory/IncidentCategoryFormDetails'));
const IncidentCategory_IncidentCategoryFormList = React.lazy(() => import('../pages/generated/IncidentCategory/IncidentCategoryFormList'));
const RootCauseFactor_RootCauseFactorFormDetails = React.lazy(() => import('../pages/generated/RootCauseFactor/RootCauseFactorFormDetails'));
const RootCauseFactor_RootCauseFactorFormList = React.lazy(() => import('../pages/generated/RootCauseFactor/RootCauseFactorFormList'));
const RiskMatrixBand_RiskMatrixBandFormDetails = React.lazy(() => import('../pages/generated/RiskMatrixBand/RiskMatrixBandFormDetails'));
const RiskMatrixBand_RiskMatrixBandFormList = React.lazy(() => import('../pages/generated/RiskMatrixBand/RiskMatrixBandFormList'));
const PermitTypeMaster_PermitTypeMasterFormDetails = React.lazy(() => import('../pages/generated/PermitTypeMaster/PermitTypeMasterFormDetails'));
const PermitTypeMaster_PermitTypeMasterFormList = React.lazy(() => import('../pages/generated/PermitTypeMaster/PermitTypeMasterFormList'));
const PermitPrecaution_PermitPrecautionFormDetails = React.lazy(() => import('../pages/generated/PermitPrecaution/PermitPrecautionFormDetails'));
const PermitPrecaution_PermitPrecautionFormList = React.lazy(() => import('../pages/generated/PermitPrecaution/PermitPrecautionFormList'));
const ObservationCategory_ObservationCategoryFormDetails = React.lazy(() => import('../pages/generated/ObservationCategory/ObservationCategoryFormDetails'));
const ObservationCategory_ObservationCategoryFormList = React.lazy(() => import('../pages/generated/ObservationCategory/ObservationCategoryFormList'));
const ActionPriority_ActionPriorityFormDetails = React.lazy(() => import('../pages/generated/ActionPriority/ActionPriorityFormDetails'));
const ActionPriority_ActionPriorityFormList = React.lazy(() => import('../pages/generated/ActionPriority/ActionPriorityFormList'));
const TrainingCourse_TrainingCourseFormDetails = React.lazy(() => import('../pages/generated/TrainingCourse/TrainingCourseFormDetails'));
const TrainingCourse_TrainingCourseFormList = React.lazy(() => import('../pages/generated/TrainingCourse/TrainingCourseFormList'));
const EquipmentCategory_EquipmentCategoryFormDetails = React.lazy(() => import('../pages/generated/EquipmentCategory/EquipmentCategoryFormDetails'));
const EquipmentCategory_EquipmentCategoryFormList = React.lazy(() => import('../pages/generated/EquipmentCategory/EquipmentCategoryFormList'));
const MeetingCategory_MeetingCategoryFormDetails = React.lazy(() => import('../pages/generated/MeetingCategory/MeetingCategoryFormDetails'));
const MeetingCategory_MeetingCategoryFormList = React.lazy(() => import('../pages/generated/MeetingCategory/MeetingCategoryFormList'));
const HseIncident_HseIncidentFormDetails = React.lazy(() => import('../pages/generated/HseIncident/HseIncidentFormDetails'));
const HseIncident_HseIncidentFormList = React.lazy(() => import('../pages/generated/HseIncident/HseIncidentFormList'));
const HseInvestigation_HseInvestigationFormDetails = React.lazy(() => import('../pages/generated/HseInvestigation/HseInvestigationFormDetails'));
const HseInvestigation_HseInvestigationFormList = React.lazy(() => import('../pages/generated/HseInvestigation/HseInvestigationFormList'));
const MedicalClinicLog_MedicalClinicLogFormDetails = React.lazy(() => import('../pages/generated/MedicalClinicLog/MedicalClinicLogFormDetails'));
const MedicalClinicLog_MedicalClinicLogFormList = React.lazy(() => import('../pages/generated/MedicalClinicLog/MedicalClinicLogFormList'));
const HseSafetyAlert_HseSafetyAlertFormDetails = React.lazy(() => import('../pages/generated/HseSafetyAlert/HseSafetyAlertFormDetails'));
const HseSafetyAlert_HseSafetyAlertFormList = React.lazy(() => import('../pages/generated/HseSafetyAlert/HseSafetyAlertFormList'));
const ServiceQualityEvent_ServiceQualityEventFormDetails = React.lazy(() => import('../pages/generated/ServiceQualityEvent/ServiceQualityEventFormDetails'));
const ServiceQualityEvent_ServiceQualityEventFormList = React.lazy(() => import('../pages/generated/ServiceQualityEvent/ServiceQualityEventFormList'));
const SafeTrackObservation_SafeTrackObservationFormDetails = React.lazy(() => import('../pages/generated/SafeTrackObservation/SafeTrackObservationFormDetails'));
const SafeTrackObservation_SafeTrackObservationFormList = React.lazy(() => import('../pages/generated/SafeTrackObservation/SafeTrackObservationFormList'));
const ComplianceTemplate_ComplianceTemplateFormDetails = React.lazy(() => import('../pages/generated/ComplianceTemplate/ComplianceTemplateFormDetails'));
const ComplianceTemplate_ComplianceTemplateFormList = React.lazy(() => import('../pages/generated/ComplianceTemplate/ComplianceTemplateFormList'));
const ComplianceExecution_ComplianceExecutionFormDetails = React.lazy(() => import('../pages/generated/ComplianceExecution/ComplianceExecutionFormDetails'));
const ComplianceExecution_ComplianceExecutionFormList = React.lazy(() => import('../pages/generated/ComplianceExecution/ComplianceExecutionFormList'));
const PermitToWork_PermitToWorkFormDetails = React.lazy(() => import('../pages/generated/PermitToWork/PermitToWorkFormDetails'));
const PermitToWork_PermitToWorkFormList = React.lazy(() => import('../pages/generated/PermitToWork/PermitToWorkFormList'));
const ChangeManagement_ChangeManagementFormDetails = React.lazy(() => import('../pages/generated/ChangeManagement/ChangeManagementFormDetails'));
const ChangeManagement_ChangeManagementFormList = React.lazy(() => import('../pages/generated/ChangeManagement/ChangeManagementFormList'));
const RiskAssessment_RiskAssessmentFormDetails = React.lazy(() => import('../pages/generated/RiskAssessment/RiskAssessmentFormDetails'));
const RiskAssessment_RiskAssessmentFormList = React.lazy(() => import('../pages/generated/RiskAssessment/RiskAssessmentFormList'));
const CoshhAssessment_CoshhAssessmentFormDetails = React.lazy(() => import('../pages/generated/CoshhAssessment/CoshhAssessmentFormDetails'));
const CoshhAssessment_CoshhAssessmentFormList = React.lazy(() => import('../pages/generated/CoshhAssessment/CoshhAssessmentFormList'));
const FoodSafetyIncident_FoodSafetyIncidentFormDetails = React.lazy(() => import('../pages/generated/FoodSafetyIncident/FoodSafetyIncidentFormDetails'));
const FoodSafetyIncident_FoodSafetyIncidentFormList = React.lazy(() => import('../pages/generated/FoodSafetyIncident/FoodSafetyIncidentFormList'));
const JourneyVehicle_JourneyVehicleFormDetails = React.lazy(() => import('../pages/generated/JourneyVehicle/JourneyVehicleFormDetails'));
const JourneyVehicle_JourneyVehicleFormList = React.lazy(() => import('../pages/generated/JourneyVehicle/JourneyVehicleFormList'));
const JourneyPlan_JourneyPlanFormDetails = React.lazy(() => import('../pages/generated/JourneyPlan/JourneyPlanFormDetails'));
const JourneyPlan_JourneyPlanFormList = React.lazy(() => import('../pages/generated/JourneyPlan/JourneyPlanFormList'));
const TrainingSession_TrainingSessionFormDetails = React.lazy(() => import('../pages/generated/TrainingSession/TrainingSessionFormDetails'));
const TrainingSession_TrainingSessionFormList = React.lazy(() => import('../pages/generated/TrainingSession/TrainingSessionFormList'));
const EmployeeCertification_EmployeeCertificationFormDetails = React.lazy(() => import('../pages/generated/EmployeeCertification/EmployeeCertificationFormDetails'));
const EmployeeCertification_EmployeeCertificationFormList = React.lazy(() => import('../pages/generated/EmployeeCertification/EmployeeCertificationFormList'));
const EquipmentRegistry_EquipmentRegistryFormDetails = React.lazy(() => import('../pages/generated/EquipmentRegistry/EquipmentRegistryFormDetails'));
const EquipmentRegistry_EquipmentRegistryFormList = React.lazy(() => import('../pages/generated/EquipmentRegistry/EquipmentRegistryFormList'));
const SafetyMeeting_SafetyMeetingFormDetails = React.lazy(() => import('../pages/generated/SafetyMeeting/SafetyMeetingFormDetails'));
const SafetyMeeting_SafetyMeetingFormList = React.lazy(() => import('../pages/generated/SafetyMeeting/SafetyMeetingFormList'));
const NonConformance_NonConformanceFormDetails = React.lazy(() => import('../pages/generated/NonConformance/NonConformanceFormDetails'));
const NonConformance_NonConformanceFormList = React.lazy(() => import('../pages/generated/NonConformance/NonConformanceFormList'));
const FitToWorkRecord_FitToWorkRecordFormDetails = React.lazy(() => import('../pages/generated/FitToWorkRecord/FitToWorkRecordFormDetails'));
const FitToWorkRecord_FitToWorkRecordFormList = React.lazy(() => import('../pages/generated/FitToWorkRecord/FitToWorkRecordFormList'));
const ActionItem_ActionItemFormDetails = React.lazy(() => import('../pages/generated/ActionItem/ActionItemFormDetails'));
const ActionItem_ActionItemFormList = React.lazy(() => import('../pages/generated/ActionItem/ActionItemFormList'));
const OperationalMetricsSheet_OperationalMetricsSheetFormDetails = React.lazy(() => import('../pages/generated/OperationalMetricsSheet/OperationalMetricsSheetFormDetails'));
const OperationalMetricsSheet_OperationalMetricsSheetFormList = React.lazy(() => import('../pages/generated/OperationalMetricsSheet/OperationalMetricsSheetFormList'));
const ControlledLibraryDoc_ControlledLibraryDocFormDetails = React.lazy(() => import('../pages/generated/ControlledLibraryDoc/ControlledLibraryDocFormDetails'));
const ControlledLibraryDoc_ControlledLibraryDocFormList = React.lazy(() => import('../pages/generated/ControlledLibraryDoc/ControlledLibraryDocFormList'));
const PortalDiscussion_PortalDiscussionFormDetails = React.lazy(() => import('../pages/generated/PortalDiscussion/PortalDiscussionFormDetails'));
const PortalDiscussion_PortalDiscussionFormList = React.lazy(() => import('../pages/generated/PortalDiscussion/PortalDiscussionFormList'));
const AuthorityDelegation_AuthorityDelegationFormDetails = React.lazy(() => import('../pages/generated/AuthorityDelegation/AuthorityDelegationFormDetails'));
const AuthorityDelegation_AuthorityDelegationFormList = React.lazy(() => import('../pages/generated/AuthorityDelegation/AuthorityDelegationFormList'));
const SystemNotification_SystemNotificationFormDetails = React.lazy(() => import('../pages/generated/SystemNotification/SystemNotificationFormDetails'));
const SystemNotification_SystemNotificationFormList = React.lazy(() => import('../pages/generated/SystemNotification/SystemNotificationFormList'));
const HseLossDetail_HseLossDetailFormDetails = React.lazy(() => import('../pages/generated/HseLossDetail/HseLossDetailFormDetails'));
const HseLossDetail_HseLossDetailFormList = React.lazy(() => import('../pages/generated/HseLossDetail/HseLossDetailFormList'));
const ChecklistQuestion_ChecklistQuestionFormDetails = React.lazy(() => import('../pages/generated/ChecklistQuestion/ChecklistQuestionFormDetails'));
const ChecklistQuestion_ChecklistQuestionFormList = React.lazy(() => import('../pages/generated/ChecklistQuestion/ChecklistQuestionFormList'));
const ChecklistResponse_ChecklistResponseFormDetails = React.lazy(() => import('../pages/generated/ChecklistResponse/ChecklistResponseFormDetails'));
const ChecklistResponse_ChecklistResponseFormList = React.lazy(() => import('../pages/generated/ChecklistResponse/ChecklistResponseFormList'));
const PermitPrecautionLog_PermitPrecautionLogFormDetails = React.lazy(() => import('../pages/generated/PermitPrecautionLog/PermitPrecautionLogFormDetails'));
const PermitPrecautionLog_PermitPrecautionLogFormList = React.lazy(() => import('../pages/generated/PermitPrecautionLog/PermitPrecautionLogFormList'));
const HazardControlItem_HazardControlItemFormDetails = React.lazy(() => import('../pages/generated/HazardControlItem/HazardControlItemFormDetails'));
const HazardControlItem_HazardControlItemFormList = React.lazy(() => import('../pages/generated/HazardControlItem/HazardControlItemFormList'));
const FscMealTrace_FscMealTraceFormDetails = React.lazy(() => import('../pages/generated/FscMealTrace/FscMealTraceFormDetails'));
const FscMealTrace_FscMealTraceFormList = React.lazy(() => import('../pages/generated/FscMealTrace/FscMealTraceFormList'));
const TrainingParticipant_TrainingParticipantFormDetails = React.lazy(() => import('../pages/generated/TrainingParticipant/TrainingParticipantFormDetails'));
const TrainingParticipant_TrainingParticipantFormList = React.lazy(() => import('../pages/generated/TrainingParticipant/TrainingParticipantFormList'));
const MeetingMinuteItem_MeetingMinuteItemFormDetails = React.lazy(() => import('../pages/generated/MeetingMinuteItem/MeetingMinuteItemFormDetails'));
const MeetingMinuteItem_MeetingMinuteItemFormList = React.lazy(() => import('../pages/generated/MeetingMinuteItem/MeetingMinuteItemFormList'));
const Employee_EmployeeMasterFormDocumentList = React.lazy(() => import('../pages/generated/Employee/EmployeeMasterFormDocumentList'));
const Employee_EmployeeMasterFormDocumentDetails = React.lazy(() => import('../pages/generated/Employee/EmployeeMasterFormDocumentDetails'));
const HseIncident_HseIncidentFormDocumentList = React.lazy(() => import('../pages/generated/HseIncident/HseIncidentFormDocumentList'));
const HseIncident_HseIncidentFormDocumentDetails = React.lazy(() => import('../pages/generated/HseIncident/HseIncidentFormDocumentDetails'));
const HseInvestigation_HseInvestigationFormDocumentList = React.lazy(() => import('../pages/generated/HseInvestigation/HseInvestigationFormDocumentList'));
const HseInvestigation_HseInvestigationFormDocumentDetails = React.lazy(() => import('../pages/generated/HseInvestigation/HseInvestigationFormDocumentDetails'));
const MedicalClinicLog_MedicalClinicLogFormDocumentList = React.lazy(() => import('../pages/generated/MedicalClinicLog/MedicalClinicLogFormDocumentList'));
const MedicalClinicLog_MedicalClinicLogFormDocumentDetails = React.lazy(() => import('../pages/generated/MedicalClinicLog/MedicalClinicLogFormDocumentDetails'));
const HseSafetyAlert_HseSafetyAlertFormDocumentList = React.lazy(() => import('../pages/generated/HseSafetyAlert/HseSafetyAlertFormDocumentList'));
const HseSafetyAlert_HseSafetyAlertFormDocumentDetails = React.lazy(() => import('../pages/generated/HseSafetyAlert/HseSafetyAlertFormDocumentDetails'));
const ServiceQualityEvent_ServiceQualityEventFormDocumentList = React.lazy(() => import('../pages/generated/ServiceQualityEvent/ServiceQualityEventFormDocumentList'));
const ServiceQualityEvent_ServiceQualityEventFormDocumentDetails = React.lazy(() => import('../pages/generated/ServiceQualityEvent/ServiceQualityEventFormDocumentDetails'));
const SafeTrackObservation_SafeTrackObservationFormDocumentList = React.lazy(() => import('../pages/generated/SafeTrackObservation/SafeTrackObservationFormDocumentList'));
const SafeTrackObservation_SafeTrackObservationFormDocumentDetails = React.lazy(() => import('../pages/generated/SafeTrackObservation/SafeTrackObservationFormDocumentDetails'));
const ComplianceExecution_ComplianceExecutionFormDocumentList = React.lazy(() => import('../pages/generated/ComplianceExecution/ComplianceExecutionFormDocumentList'));
const ComplianceExecution_ComplianceExecutionFormDocumentDetails = React.lazy(() => import('../pages/generated/ComplianceExecution/ComplianceExecutionFormDocumentDetails'));
const PermitToWork_PermitToWorkFormDocumentList = React.lazy(() => import('../pages/generated/PermitToWork/PermitToWorkFormDocumentList'));
const PermitToWork_PermitToWorkFormDocumentDetails = React.lazy(() => import('../pages/generated/PermitToWork/PermitToWorkFormDocumentDetails'));
const ChangeManagement_ChangeManagementFormDocumentList = React.lazy(() => import('../pages/generated/ChangeManagement/ChangeManagementFormDocumentList'));
const ChangeManagement_ChangeManagementFormDocumentDetails = React.lazy(() => import('../pages/generated/ChangeManagement/ChangeManagementFormDocumentDetails'));
const RiskAssessment_RiskAssessmentFormDocumentList = React.lazy(() => import('../pages/generated/RiskAssessment/RiskAssessmentFormDocumentList'));
const RiskAssessment_RiskAssessmentFormDocumentDetails = React.lazy(() => import('../pages/generated/RiskAssessment/RiskAssessmentFormDocumentDetails'));
const CoshhAssessment_CoshhAssessmentFormDocumentList = React.lazy(() => import('../pages/generated/CoshhAssessment/CoshhAssessmentFormDocumentList'));
const CoshhAssessment_CoshhAssessmentFormDocumentDetails = React.lazy(() => import('../pages/generated/CoshhAssessment/CoshhAssessmentFormDocumentDetails'));
const FoodSafetyIncident_FoodSafetyIncidentFormDocumentList = React.lazy(() => import('../pages/generated/FoodSafetyIncident/FoodSafetyIncidentFormDocumentList'));
const FoodSafetyIncident_FoodSafetyIncidentFormDocumentDetails = React.lazy(() => import('../pages/generated/FoodSafetyIncident/FoodSafetyIncidentFormDocumentDetails'));
const JourneyPlan_JourneyPlanFormDocumentList = React.lazy(() => import('../pages/generated/JourneyPlan/JourneyPlanFormDocumentList'));
const JourneyPlan_JourneyPlanFormDocumentDetails = React.lazy(() => import('../pages/generated/JourneyPlan/JourneyPlanFormDocumentDetails'));
const TrainingSession_TrainingSessionFormDocumentList = React.lazy(() => import('../pages/generated/TrainingSession/TrainingSessionFormDocumentList'));
const TrainingSession_TrainingSessionFormDocumentDetails = React.lazy(() => import('../pages/generated/TrainingSession/TrainingSessionFormDocumentDetails'));
const EmployeeCertification_EmployeeCertificationFormDocumentList = React.lazy(() => import('../pages/generated/EmployeeCertification/EmployeeCertificationFormDocumentList'));
const EmployeeCertification_EmployeeCertificationFormDocumentDetails = React.lazy(() => import('../pages/generated/EmployeeCertification/EmployeeCertificationFormDocumentDetails'));
const EquipmentRegistry_EquipmentRegistryFormDocumentList = React.lazy(() => import('../pages/generated/EquipmentRegistry/EquipmentRegistryFormDocumentList'));
const EquipmentRegistry_EquipmentRegistryFormDocumentDetails = React.lazy(() => import('../pages/generated/EquipmentRegistry/EquipmentRegistryFormDocumentDetails'));
const SafetyMeeting_SafetyMeetingFormDocumentList = React.lazy(() => import('../pages/generated/SafetyMeeting/SafetyMeetingFormDocumentList'));
const SafetyMeeting_SafetyMeetingFormDocumentDetails = React.lazy(() => import('../pages/generated/SafetyMeeting/SafetyMeetingFormDocumentDetails'));
const NonConformance_NonConformanceFormDocumentList = React.lazy(() => import('../pages/generated/NonConformance/NonConformanceFormDocumentList'));
const NonConformance_NonConformanceFormDocumentDetails = React.lazy(() => import('../pages/generated/NonConformance/NonConformanceFormDocumentDetails'));
const FitToWorkRecord_FitToWorkRecordFormDocumentList = React.lazy(() => import('../pages/generated/FitToWorkRecord/FitToWorkRecordFormDocumentList'));
const FitToWorkRecord_FitToWorkRecordFormDocumentDetails = React.lazy(() => import('../pages/generated/FitToWorkRecord/FitToWorkRecordFormDocumentDetails'));
const ActionItem_ActionItemFormDocumentList = React.lazy(() => import('../pages/generated/ActionItem/ActionItemFormDocumentList'));
const ActionItem_ActionItemFormDocumentDetails = React.lazy(() => import('../pages/generated/ActionItem/ActionItemFormDocumentDetails'));
const ControlledLibraryDoc_ControlledLibraryDocFormDocumentList = React.lazy(() => import('../pages/generated/ControlledLibraryDoc/ControlledLibraryDocFormDocumentList'));
const ControlledLibraryDoc_ControlledLibraryDocFormDocumentDetails = React.lazy(() => import('../pages/generated/ControlledLibraryDoc/ControlledLibraryDocFormDocumentDetails'));

export const generatedRoutes: RouteObject[] = [
  { path: '/Department/DepartmentMasterFormDetails', element: <Department_DepartmentMasterFormDetails /> },
  { path: '/Department/DepartmentMasterFormDetails/:id', element: <Department_DepartmentMasterFormDetails /> },
  { path: '/Department/DepartmentMasterFormList', element: <Department_DepartmentMasterFormList /> },
  { path: '/Designation/DesignationMasterFormDetails', element: <Designation_DesignationMasterFormDetails /> },
  { path: '/Designation/DesignationMasterFormDetails/:id', element: <Designation_DesignationMasterFormDetails /> },
  { path: '/Designation/DesignationMasterFormList', element: <Designation_DesignationMasterFormList /> },
  { path: '/Employee/EmployeeMasterFormDetails', element: <Employee_EmployeeMasterFormDetails /> },
  { path: '/Employee/EmployeeMasterFormDetails/:id', element: <Employee_EmployeeMasterFormDetails /> },
  { path: '/Employee/EmployeeMasterFormList', element: <Employee_EmployeeMasterFormList /> },
  { path: '/CompanyEntity/CompanyEntityFormDetails', element: <CompanyEntity_CompanyEntityFormDetails /> },
  { path: '/CompanyEntity/CompanyEntityFormDetails/:id', element: <CompanyEntity_CompanyEntityFormDetails /> },
  { path: '/CompanyEntity/CompanyEntityFormList', element: <CompanyEntity_CompanyEntityFormList /> },
  { path: '/BusinessUnit/BusinessUnitFormDetails', element: <BusinessUnit_BusinessUnitFormDetails /> },
  { path: '/BusinessUnit/BusinessUnitFormDetails/:id', element: <BusinessUnit_BusinessUnitFormDetails /> },
  { path: '/BusinessUnit/BusinessUnitFormList', element: <BusinessUnit_BusinessUnitFormList /> },
  { path: '/OperationalSite/OperationalSiteFormDetails', element: <OperationalSite_OperationalSiteFormDetails /> },
  { path: '/OperationalSite/OperationalSiteFormDetails/:id', element: <OperationalSite_OperationalSiteFormDetails /> },
  { path: '/OperationalSite/OperationalSiteFormList', element: <OperationalSite_OperationalSiteFormList /> },
  { path: '/WorkLocation/WorkLocationFormDetails', element: <WorkLocation_WorkLocationFormDetails /> },
  { path: '/WorkLocation/WorkLocationFormDetails/:id', element: <WorkLocation_WorkLocationFormDetails /> },
  { path: '/WorkLocation/WorkLocationFormList', element: <WorkLocation_WorkLocationFormList /> },
  { path: '/CrewShift/CrewShiftFormDetails', element: <CrewShift_CrewShiftFormDetails /> },
  { path: '/CrewShift/CrewShiftFormDetails/:id', element: <CrewShift_CrewShiftFormDetails /> },
  { path: '/CrewShift/CrewShiftFormList', element: <CrewShift_CrewShiftFormList /> },
  { path: '/ContractorFirm/ContractorFirmFormDetails', element: <ContractorFirm_ContractorFirmFormDetails /> },
  { path: '/ContractorFirm/ContractorFirmFormDetails/:id', element: <ContractorFirm_ContractorFirmFormDetails /> },
  { path: '/ContractorFirm/ContractorFirmFormList', element: <ContractorFirm_ContractorFirmFormList /> },
  { path: '/IncidentCategory/IncidentCategoryFormDetails', element: <IncidentCategory_IncidentCategoryFormDetails /> },
  { path: '/IncidentCategory/IncidentCategoryFormDetails/:id', element: <IncidentCategory_IncidentCategoryFormDetails /> },
  { path: '/IncidentCategory/IncidentCategoryFormList', element: <IncidentCategory_IncidentCategoryFormList /> },
  { path: '/RootCauseFactor/RootCauseFactorFormDetails', element: <RootCauseFactor_RootCauseFactorFormDetails /> },
  { path: '/RootCauseFactor/RootCauseFactorFormDetails/:id', element: <RootCauseFactor_RootCauseFactorFormDetails /> },
  { path: '/RootCauseFactor/RootCauseFactorFormList', element: <RootCauseFactor_RootCauseFactorFormList /> },
  { path: '/RiskMatrixBand/RiskMatrixBandFormDetails', element: <RiskMatrixBand_RiskMatrixBandFormDetails /> },
  { path: '/RiskMatrixBand/RiskMatrixBandFormDetails/:id', element: <RiskMatrixBand_RiskMatrixBandFormDetails /> },
  { path: '/RiskMatrixBand/RiskMatrixBandFormList', element: <RiskMatrixBand_RiskMatrixBandFormList /> },
  { path: '/PermitTypeMaster/PermitTypeMasterFormDetails', element: <PermitTypeMaster_PermitTypeMasterFormDetails /> },
  { path: '/PermitTypeMaster/PermitTypeMasterFormDetails/:id', element: <PermitTypeMaster_PermitTypeMasterFormDetails /> },
  { path: '/PermitTypeMaster/PermitTypeMasterFormList', element: <PermitTypeMaster_PermitTypeMasterFormList /> },
  { path: '/PermitPrecaution/PermitPrecautionFormDetails', element: <PermitPrecaution_PermitPrecautionFormDetails /> },
  { path: '/PermitPrecaution/PermitPrecautionFormDetails/:id', element: <PermitPrecaution_PermitPrecautionFormDetails /> },
  { path: '/PermitPrecaution/PermitPrecautionFormList', element: <PermitPrecaution_PermitPrecautionFormList /> },
  { path: '/ObservationCategory/ObservationCategoryFormDetails', element: <ObservationCategory_ObservationCategoryFormDetails /> },
  { path: '/ObservationCategory/ObservationCategoryFormDetails/:id', element: <ObservationCategory_ObservationCategoryFormDetails /> },
  { path: '/ObservationCategory/ObservationCategoryFormList', element: <ObservationCategory_ObservationCategoryFormList /> },
  { path: '/ActionPriority/ActionPriorityFormDetails', element: <ActionPriority_ActionPriorityFormDetails /> },
  { path: '/ActionPriority/ActionPriorityFormDetails/:id', element: <ActionPriority_ActionPriorityFormDetails /> },
  { path: '/ActionPriority/ActionPriorityFormList', element: <ActionPriority_ActionPriorityFormList /> },
  { path: '/TrainingCourse/TrainingCourseFormDetails', element: <TrainingCourse_TrainingCourseFormDetails /> },
  { path: '/TrainingCourse/TrainingCourseFormDetails/:id', element: <TrainingCourse_TrainingCourseFormDetails /> },
  { path: '/TrainingCourse/TrainingCourseFormList', element: <TrainingCourse_TrainingCourseFormList /> },
  { path: '/EquipmentCategory/EquipmentCategoryFormDetails', element: <EquipmentCategory_EquipmentCategoryFormDetails /> },
  { path: '/EquipmentCategory/EquipmentCategoryFormDetails/:id', element: <EquipmentCategory_EquipmentCategoryFormDetails /> },
  { path: '/EquipmentCategory/EquipmentCategoryFormList', element: <EquipmentCategory_EquipmentCategoryFormList /> },
  { path: '/MeetingCategory/MeetingCategoryFormDetails', element: <MeetingCategory_MeetingCategoryFormDetails /> },
  { path: '/MeetingCategory/MeetingCategoryFormDetails/:id', element: <MeetingCategory_MeetingCategoryFormDetails /> },
  { path: '/MeetingCategory/MeetingCategoryFormList', element: <MeetingCategory_MeetingCategoryFormList /> },
  { path: '/HseIncident/HseIncidentFormDetails', element: <HseIncident_HseIncidentFormDetails /> },
  { path: '/HseIncident/HseIncidentFormDetails/:id', element: <HseIncident_HseIncidentFormDetails /> },
  { path: '/HseIncident/HseIncidentFormList', element: <HseIncident_HseIncidentFormList /> },
  { path: '/HseInvestigation/HseInvestigationFormDetails', element: <HseInvestigation_HseInvestigationFormDetails /> },
  { path: '/HseInvestigation/HseInvestigationFormDetails/:id', element: <HseInvestigation_HseInvestigationFormDetails /> },
  { path: '/HseInvestigation/HseInvestigationFormList', element: <HseInvestigation_HseInvestigationFormList /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormDetails', element: <MedicalClinicLog_MedicalClinicLogFormDetails /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormDetails/:id', element: <MedicalClinicLog_MedicalClinicLogFormDetails /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormList', element: <MedicalClinicLog_MedicalClinicLogFormList /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormDetails', element: <HseSafetyAlert_HseSafetyAlertFormDetails /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormDetails/:id', element: <HseSafetyAlert_HseSafetyAlertFormDetails /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormList', element: <HseSafetyAlert_HseSafetyAlertFormList /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormDetails', element: <ServiceQualityEvent_ServiceQualityEventFormDetails /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormDetails/:id', element: <ServiceQualityEvent_ServiceQualityEventFormDetails /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormList', element: <ServiceQualityEvent_ServiceQualityEventFormList /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormDetails', element: <SafeTrackObservation_SafeTrackObservationFormDetails /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormDetails/:id', element: <SafeTrackObservation_SafeTrackObservationFormDetails /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormList', element: <SafeTrackObservation_SafeTrackObservationFormList /> },
  { path: '/ComplianceTemplate/ComplianceTemplateFormDetails', element: <ComplianceTemplate_ComplianceTemplateFormDetails /> },
  { path: '/ComplianceTemplate/ComplianceTemplateFormDetails/:id', element: <ComplianceTemplate_ComplianceTemplateFormDetails /> },
  { path: '/ComplianceTemplate/ComplianceTemplateFormList', element: <ComplianceTemplate_ComplianceTemplateFormList /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormDetails', element: <ComplianceExecution_ComplianceExecutionFormDetails /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormDetails/:id', element: <ComplianceExecution_ComplianceExecutionFormDetails /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormList', element: <ComplianceExecution_ComplianceExecutionFormList /> },
  { path: '/PermitToWork/PermitToWorkFormDetails', element: <PermitToWork_PermitToWorkFormDetails /> },
  { path: '/PermitToWork/PermitToWorkFormDetails/:id', element: <PermitToWork_PermitToWorkFormDetails /> },
  { path: '/PermitToWork/PermitToWorkFormList', element: <PermitToWork_PermitToWorkFormList /> },
  { path: '/ChangeManagement/ChangeManagementFormDetails', element: <ChangeManagement_ChangeManagementFormDetails /> },
  { path: '/ChangeManagement/ChangeManagementFormDetails/:id', element: <ChangeManagement_ChangeManagementFormDetails /> },
  { path: '/ChangeManagement/ChangeManagementFormList', element: <ChangeManagement_ChangeManagementFormList /> },
  { path: '/RiskAssessment/RiskAssessmentFormDetails', element: <RiskAssessment_RiskAssessmentFormDetails /> },
  { path: '/RiskAssessment/RiskAssessmentFormDetails/:id', element: <RiskAssessment_RiskAssessmentFormDetails /> },
  { path: '/RiskAssessment/RiskAssessmentFormList', element: <RiskAssessment_RiskAssessmentFormList /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormDetails', element: <CoshhAssessment_CoshhAssessmentFormDetails /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormDetails/:id', element: <CoshhAssessment_CoshhAssessmentFormDetails /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormList', element: <CoshhAssessment_CoshhAssessmentFormList /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormDetails', element: <FoodSafetyIncident_FoodSafetyIncidentFormDetails /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormDetails/:id', element: <FoodSafetyIncident_FoodSafetyIncidentFormDetails /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormList', element: <FoodSafetyIncident_FoodSafetyIncidentFormList /> },
  { path: '/JourneyVehicle/JourneyVehicleFormDetails', element: <JourneyVehicle_JourneyVehicleFormDetails /> },
  { path: '/JourneyVehicle/JourneyVehicleFormDetails/:id', element: <JourneyVehicle_JourneyVehicleFormDetails /> },
  { path: '/JourneyVehicle/JourneyVehicleFormList', element: <JourneyVehicle_JourneyVehicleFormList /> },
  { path: '/JourneyPlan/JourneyPlanFormDetails', element: <JourneyPlan_JourneyPlanFormDetails /> },
  { path: '/JourneyPlan/JourneyPlanFormDetails/:id', element: <JourneyPlan_JourneyPlanFormDetails /> },
  { path: '/JourneyPlan/JourneyPlanFormList', element: <JourneyPlan_JourneyPlanFormList /> },
  { path: '/TrainingSession/TrainingSessionFormDetails', element: <TrainingSession_TrainingSessionFormDetails /> },
  { path: '/TrainingSession/TrainingSessionFormDetails/:id', element: <TrainingSession_TrainingSessionFormDetails /> },
  { path: '/TrainingSession/TrainingSessionFormList', element: <TrainingSession_TrainingSessionFormList /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormDetails', element: <EmployeeCertification_EmployeeCertificationFormDetails /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormDetails/:id', element: <EmployeeCertification_EmployeeCertificationFormDetails /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormList', element: <EmployeeCertification_EmployeeCertificationFormList /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormDetails', element: <EquipmentRegistry_EquipmentRegistryFormDetails /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormDetails/:id', element: <EquipmentRegistry_EquipmentRegistryFormDetails /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormList', element: <EquipmentRegistry_EquipmentRegistryFormList /> },
  { path: '/SafetyMeeting/SafetyMeetingFormDetails', element: <SafetyMeeting_SafetyMeetingFormDetails /> },
  { path: '/SafetyMeeting/SafetyMeetingFormDetails/:id', element: <SafetyMeeting_SafetyMeetingFormDetails /> },
  { path: '/SafetyMeeting/SafetyMeetingFormList', element: <SafetyMeeting_SafetyMeetingFormList /> },
  { path: '/NonConformance/NonConformanceFormDetails', element: <NonConformance_NonConformanceFormDetails /> },
  { path: '/NonConformance/NonConformanceFormDetails/:id', element: <NonConformance_NonConformanceFormDetails /> },
  { path: '/NonConformance/NonConformanceFormList', element: <NonConformance_NonConformanceFormList /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormDetails', element: <FitToWorkRecord_FitToWorkRecordFormDetails /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormDetails/:id', element: <FitToWorkRecord_FitToWorkRecordFormDetails /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormList', element: <FitToWorkRecord_FitToWorkRecordFormList /> },
  { path: '/ActionItem/ActionItemFormDetails', element: <ActionItem_ActionItemFormDetails /> },
  { path: '/ActionItem/ActionItemFormDetails/:id', element: <ActionItem_ActionItemFormDetails /> },
  { path: '/ActionItem/ActionItemFormList', element: <ActionItem_ActionItemFormList /> },
  { path: '/OperationalMetricsSheet/OperationalMetricsSheetFormDetails', element: <OperationalMetricsSheet_OperationalMetricsSheetFormDetails /> },
  { path: '/OperationalMetricsSheet/OperationalMetricsSheetFormDetails/:id', element: <OperationalMetricsSheet_OperationalMetricsSheetFormDetails /> },
  { path: '/OperationalMetricsSheet/OperationalMetricsSheetFormList', element: <OperationalMetricsSheet_OperationalMetricsSheetFormList /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormDetails', element: <ControlledLibraryDoc_ControlledLibraryDocFormDetails /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormDetails/:id', element: <ControlledLibraryDoc_ControlledLibraryDocFormDetails /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormList', element: <ControlledLibraryDoc_ControlledLibraryDocFormList /> },
  { path: '/PortalDiscussion/PortalDiscussionFormDetails', element: <PortalDiscussion_PortalDiscussionFormDetails /> },
  { path: '/PortalDiscussion/PortalDiscussionFormDetails/:id', element: <PortalDiscussion_PortalDiscussionFormDetails /> },
  { path: '/PortalDiscussion/PortalDiscussionFormList', element: <PortalDiscussion_PortalDiscussionFormList /> },
  { path: '/AuthorityDelegation/AuthorityDelegationFormDetails', element: <AuthorityDelegation_AuthorityDelegationFormDetails /> },
  { path: '/AuthorityDelegation/AuthorityDelegationFormDetails/:id', element: <AuthorityDelegation_AuthorityDelegationFormDetails /> },
  { path: '/AuthorityDelegation/AuthorityDelegationFormList', element: <AuthorityDelegation_AuthorityDelegationFormList /> },
  { path: '/SystemNotification/SystemNotificationFormDetails', element: <SystemNotification_SystemNotificationFormDetails /> },
  { path: '/SystemNotification/SystemNotificationFormDetails/:id', element: <SystemNotification_SystemNotificationFormDetails /> },
  { path: '/SystemNotification/SystemNotificationFormList', element: <SystemNotification_SystemNotificationFormList /> },
  { path: '/HseLossDetail/HseLossDetailFormDetails', element: <HseLossDetail_HseLossDetailFormDetails /> },
  { path: '/HseLossDetail/HseLossDetailFormDetails/:id', element: <HseLossDetail_HseLossDetailFormDetails /> },
  { path: '/HseLossDetail/HseLossDetailFormList', element: <HseLossDetail_HseLossDetailFormList /> },
  { path: '/ChecklistQuestion/ChecklistQuestionFormDetails', element: <ChecklistQuestion_ChecklistQuestionFormDetails /> },
  { path: '/ChecklistQuestion/ChecklistQuestionFormDetails/:id', element: <ChecklistQuestion_ChecklistQuestionFormDetails /> },
  { path: '/ChecklistQuestion/ChecklistQuestionFormList', element: <ChecklistQuestion_ChecklistQuestionFormList /> },
  { path: '/ChecklistResponse/ChecklistResponseFormDetails', element: <ChecklistResponse_ChecklistResponseFormDetails /> },
  { path: '/ChecklistResponse/ChecklistResponseFormDetails/:id', element: <ChecklistResponse_ChecklistResponseFormDetails /> },
  { path: '/ChecklistResponse/ChecklistResponseFormList', element: <ChecklistResponse_ChecklistResponseFormList /> },
  { path: '/PermitPrecautionLog/PermitPrecautionLogFormDetails', element: <PermitPrecautionLog_PermitPrecautionLogFormDetails /> },
  { path: '/PermitPrecautionLog/PermitPrecautionLogFormDetails/:id', element: <PermitPrecautionLog_PermitPrecautionLogFormDetails /> },
  { path: '/PermitPrecautionLog/PermitPrecautionLogFormList', element: <PermitPrecautionLog_PermitPrecautionLogFormList /> },
  { path: '/HazardControlItem/HazardControlItemFormDetails', element: <HazardControlItem_HazardControlItemFormDetails /> },
  { path: '/HazardControlItem/HazardControlItemFormDetails/:id', element: <HazardControlItem_HazardControlItemFormDetails /> },
  { path: '/HazardControlItem/HazardControlItemFormList', element: <HazardControlItem_HazardControlItemFormList /> },
  { path: '/FscMealTrace/FscMealTraceFormDetails', element: <FscMealTrace_FscMealTraceFormDetails /> },
  { path: '/FscMealTrace/FscMealTraceFormDetails/:id', element: <FscMealTrace_FscMealTraceFormDetails /> },
  { path: '/FscMealTrace/FscMealTraceFormList', element: <FscMealTrace_FscMealTraceFormList /> },
  { path: '/TrainingParticipant/TrainingParticipantFormDetails', element: <TrainingParticipant_TrainingParticipantFormDetails /> },
  { path: '/TrainingParticipant/TrainingParticipantFormDetails/:id', element: <TrainingParticipant_TrainingParticipantFormDetails /> },
  { path: '/TrainingParticipant/TrainingParticipantFormList', element: <TrainingParticipant_TrainingParticipantFormList /> },
  { path: '/MeetingMinuteItem/MeetingMinuteItemFormDetails', element: <MeetingMinuteItem_MeetingMinuteItemFormDetails /> },
  { path: '/MeetingMinuteItem/MeetingMinuteItemFormDetails/:id', element: <MeetingMinuteItem_MeetingMinuteItemFormDetails /> },
  { path: '/MeetingMinuteItem/MeetingMinuteItemFormList', element: <MeetingMinuteItem_MeetingMinuteItemFormList /> },
  { path: '/Employee/EmployeeMasterFormDocumentList', element: <Employee_EmployeeMasterFormDocumentList /> },
  { path: '/Employee/EmployeeMasterFormDocumentDetails', element: <Employee_EmployeeMasterFormDocumentDetails /> },
  { path: '/Employee/EmployeeMasterFormDocumentDetails/:id', element: <Employee_EmployeeMasterFormDocumentDetails /> },
  { path: '/HseIncident/HseIncidentFormDocumentList', element: <HseIncident_HseIncidentFormDocumentList /> },
  { path: '/HseIncident/HseIncidentFormDocumentDetails', element: <HseIncident_HseIncidentFormDocumentDetails /> },
  { path: '/HseIncident/HseIncidentFormDocumentDetails/:id', element: <HseIncident_HseIncidentFormDocumentDetails /> },
  { path: '/HseInvestigation/HseInvestigationFormDocumentList', element: <HseInvestigation_HseInvestigationFormDocumentList /> },
  { path: '/HseInvestigation/HseInvestigationFormDocumentDetails', element: <HseInvestigation_HseInvestigationFormDocumentDetails /> },
  { path: '/HseInvestigation/HseInvestigationFormDocumentDetails/:id', element: <HseInvestigation_HseInvestigationFormDocumentDetails /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormDocumentList', element: <MedicalClinicLog_MedicalClinicLogFormDocumentList /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormDocumentDetails', element: <MedicalClinicLog_MedicalClinicLogFormDocumentDetails /> },
  { path: '/MedicalClinicLog/MedicalClinicLogFormDocumentDetails/:id', element: <MedicalClinicLog_MedicalClinicLogFormDocumentDetails /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormDocumentList', element: <HseSafetyAlert_HseSafetyAlertFormDocumentList /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormDocumentDetails', element: <HseSafetyAlert_HseSafetyAlertFormDocumentDetails /> },
  { path: '/HseSafetyAlert/HseSafetyAlertFormDocumentDetails/:id', element: <HseSafetyAlert_HseSafetyAlertFormDocumentDetails /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormDocumentList', element: <ServiceQualityEvent_ServiceQualityEventFormDocumentList /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormDocumentDetails', element: <ServiceQualityEvent_ServiceQualityEventFormDocumentDetails /> },
  { path: '/ServiceQualityEvent/ServiceQualityEventFormDocumentDetails/:id', element: <ServiceQualityEvent_ServiceQualityEventFormDocumentDetails /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormDocumentList', element: <SafeTrackObservation_SafeTrackObservationFormDocumentList /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormDocumentDetails', element: <SafeTrackObservation_SafeTrackObservationFormDocumentDetails /> },
  { path: '/SafeTrackObservation/SafeTrackObservationFormDocumentDetails/:id', element: <SafeTrackObservation_SafeTrackObservationFormDocumentDetails /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormDocumentList', element: <ComplianceExecution_ComplianceExecutionFormDocumentList /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormDocumentDetails', element: <ComplianceExecution_ComplianceExecutionFormDocumentDetails /> },
  { path: '/ComplianceExecution/ComplianceExecutionFormDocumentDetails/:id', element: <ComplianceExecution_ComplianceExecutionFormDocumentDetails /> },
  { path: '/PermitToWork/PermitToWorkFormDocumentList', element: <PermitToWork_PermitToWorkFormDocumentList /> },
  { path: '/PermitToWork/PermitToWorkFormDocumentDetails', element: <PermitToWork_PermitToWorkFormDocumentDetails /> },
  { path: '/PermitToWork/PermitToWorkFormDocumentDetails/:id', element: <PermitToWork_PermitToWorkFormDocumentDetails /> },
  { path: '/ChangeManagement/ChangeManagementFormDocumentList', element: <ChangeManagement_ChangeManagementFormDocumentList /> },
  { path: '/ChangeManagement/ChangeManagementFormDocumentDetails', element: <ChangeManagement_ChangeManagementFormDocumentDetails /> },
  { path: '/ChangeManagement/ChangeManagementFormDocumentDetails/:id', element: <ChangeManagement_ChangeManagementFormDocumentDetails /> },
  { path: '/RiskAssessment/RiskAssessmentFormDocumentList', element: <RiskAssessment_RiskAssessmentFormDocumentList /> },
  { path: '/RiskAssessment/RiskAssessmentFormDocumentDetails', element: <RiskAssessment_RiskAssessmentFormDocumentDetails /> },
  { path: '/RiskAssessment/RiskAssessmentFormDocumentDetails/:id', element: <RiskAssessment_RiskAssessmentFormDocumentDetails /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormDocumentList', element: <CoshhAssessment_CoshhAssessmentFormDocumentList /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormDocumentDetails', element: <CoshhAssessment_CoshhAssessmentFormDocumentDetails /> },
  { path: '/CoshhAssessment/CoshhAssessmentFormDocumentDetails/:id', element: <CoshhAssessment_CoshhAssessmentFormDocumentDetails /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormDocumentList', element: <FoodSafetyIncident_FoodSafetyIncidentFormDocumentList /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormDocumentDetails', element: <FoodSafetyIncident_FoodSafetyIncidentFormDocumentDetails /> },
  { path: '/FoodSafetyIncident/FoodSafetyIncidentFormDocumentDetails/:id', element: <FoodSafetyIncident_FoodSafetyIncidentFormDocumentDetails /> },
  { path: '/JourneyPlan/JourneyPlanFormDocumentList', element: <JourneyPlan_JourneyPlanFormDocumentList /> },
  { path: '/JourneyPlan/JourneyPlanFormDocumentDetails', element: <JourneyPlan_JourneyPlanFormDocumentDetails /> },
  { path: '/JourneyPlan/JourneyPlanFormDocumentDetails/:id', element: <JourneyPlan_JourneyPlanFormDocumentDetails /> },
  { path: '/TrainingSession/TrainingSessionFormDocumentList', element: <TrainingSession_TrainingSessionFormDocumentList /> },
  { path: '/TrainingSession/TrainingSessionFormDocumentDetails', element: <TrainingSession_TrainingSessionFormDocumentDetails /> },
  { path: '/TrainingSession/TrainingSessionFormDocumentDetails/:id', element: <TrainingSession_TrainingSessionFormDocumentDetails /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormDocumentList', element: <EmployeeCertification_EmployeeCertificationFormDocumentList /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormDocumentDetails', element: <EmployeeCertification_EmployeeCertificationFormDocumentDetails /> },
  { path: '/EmployeeCertification/EmployeeCertificationFormDocumentDetails/:id', element: <EmployeeCertification_EmployeeCertificationFormDocumentDetails /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormDocumentList', element: <EquipmentRegistry_EquipmentRegistryFormDocumentList /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormDocumentDetails', element: <EquipmentRegistry_EquipmentRegistryFormDocumentDetails /> },
  { path: '/EquipmentRegistry/EquipmentRegistryFormDocumentDetails/:id', element: <EquipmentRegistry_EquipmentRegistryFormDocumentDetails /> },
  { path: '/SafetyMeeting/SafetyMeetingFormDocumentList', element: <SafetyMeeting_SafetyMeetingFormDocumentList /> },
  { path: '/SafetyMeeting/SafetyMeetingFormDocumentDetails', element: <SafetyMeeting_SafetyMeetingFormDocumentDetails /> },
  { path: '/SafetyMeeting/SafetyMeetingFormDocumentDetails/:id', element: <SafetyMeeting_SafetyMeetingFormDocumentDetails /> },
  { path: '/NonConformance/NonConformanceFormDocumentList', element: <NonConformance_NonConformanceFormDocumentList /> },
  { path: '/NonConformance/NonConformanceFormDocumentDetails', element: <NonConformance_NonConformanceFormDocumentDetails /> },
  { path: '/NonConformance/NonConformanceFormDocumentDetails/:id', element: <NonConformance_NonConformanceFormDocumentDetails /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormDocumentList', element: <FitToWorkRecord_FitToWorkRecordFormDocumentList /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormDocumentDetails', element: <FitToWorkRecord_FitToWorkRecordFormDocumentDetails /> },
  { path: '/FitToWorkRecord/FitToWorkRecordFormDocumentDetails/:id', element: <FitToWorkRecord_FitToWorkRecordFormDocumentDetails /> },
  { path: '/ActionItem/ActionItemFormDocumentList', element: <ActionItem_ActionItemFormDocumentList /> },
  { path: '/ActionItem/ActionItemFormDocumentDetails', element: <ActionItem_ActionItemFormDocumentDetails /> },
  { path: '/ActionItem/ActionItemFormDocumentDetails/:id', element: <ActionItem_ActionItemFormDocumentDetails /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormDocumentList', element: <ControlledLibraryDoc_ControlledLibraryDocFormDocumentList /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormDocumentDetails', element: <ControlledLibraryDoc_ControlledLibraryDocFormDocumentDetails /> },
  { path: '/ControlledLibraryDoc/ControlledLibraryDocFormDocumentDetails/:id', element: <ControlledLibraryDoc_ControlledLibraryDocFormDocumentDetails /> },
];
