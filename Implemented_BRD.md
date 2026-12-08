# Aegis Atlantis — Enterprise QHSE & Operational Risk Management Platform (`Implemented_BRD.md`)

**Generated Solution Path:** `C:\ClientProject\AegisA\AegisAtlantis`  
**Configuration Project Path:** `C:\ClientConfigurationProject\AegisA\AegisAtlantis`  
**Client Runtime Database:** `AEGISATLANTIS_AEGISA` on `(localdb)\MSSQLLocalDB`  
**Configuration Database:** `AegisAtlantis_Configuration` on `(localdb)\MSSQLLocalDB`  
**API Endpoint (Running Live):** `https://localhost:7292` (Swagger at `https://localhost:7292/swagger`)  
**React UI Dev Server (`Presentation\ClientAdmin.ReactUI`):** `npm run dev` (`http://localhost:44966`, built & verified via `tsc && vite build`)

---

## 1. Executive Architecture Summary

The generated **Aegis Atlantis** application implements the full Enterprise QHSE & Operational Risk Management BRD across **54 domain tables** (3 core HR/Organization starter entities + 51 QHSE master, transactional, and master-detail tables), **11 multi-stage approval workflows**, **14 validation rules**, **12 client+server calculated `FormulaExpr` fields**, **19 field-level role restrictions**, **Plant-based Row-Level Security (`PlantId`)**, and **9 Role-Based Dashboard Profiles** backed by live Predefined Queries, KPIs, Active Notifications, Charts, and Quick Navigation Links.

---

## 2. How Dashboards, Charts, KPIs, Live Counts & Notifications Work

1. **Role-Based Dashboard Auto-Selection (`NotificationDisplayPage.tsx`)**:
   - Upon login, `NotificationDisplayPage` queries `/dashboard-profiles` and `/roles/{roleId}`.
   - Non-administrator roles automatically land on and scope to their assigned `Role.DashboardProfileId`, whereas `SuperAdmin` (`IsAdministrator = true`) can inspect all 9 profiles from the dashboard selector dropdown.
2. **TileLayout Engine (`/tile-layouts?dashboardId={id}`)**:
   - Filters layout tiles by `DashboardProfileId` and `RoleId` (`UserId IS NULL`), resolving compact KPI tiles (`kpiId`), Live Notification Alert cards (`notificationId`), interactive Recharts visualizations (`chartConfigurationId`), KPI Summary Grids (`isKpiGrid`), Notification Summary Grids (`isNotificationGrid`), and Quick Links (`linkId`).
3. **Live Notification Counts vs. KPI Metrics**:
   - **Notifications (`admin.Notification`)**: Every notification links to a `PredefinedQueries` (`QueryTypeId = 3`) scalar count query and uses an active daily recurrence rule (`FREQ=DAILY;INTERVAL=1;UNTIL=20271231T235959Z;WKST=SU`). `GetTileLayoutsHandler` executes `DynamicQuery` dynamically at runtime via `ExecuteQueryCountAsync` (e.g., `Open Incidents Awaiting Triage = 5`, `Pending CAPA Action Closures = 7`, `MOC Changes Pending Authorization = 3`, `Published HSE Safety Bulletins = 4`). **Important:** Any notification shown in `DashboardNotificationGrid` must also be present as a notification tile on that `DashboardProfile` so `GetActiveForToday` marks it active.
   - **KPIs (`admin.Kpi` + `admin.KpiMesurement`)**: Each KPI stores `GoalValue`, `Threshold`, live-computed `ActualValue`, and `LinkedFormId`.
4. **Interactive Charts (`/charts/generate-chart?configId={id}`)**:
   - Backed by 12 `PredefinedQueries` (`QueryTypeId = 4`) covering **Pyramid**, **Donut**, **Pie**, **Bar**, **Line**, **Area**, **Funnel**, and **Radar** visualizations rendered via Recharts.

---

## 3. Configured Roles, Demo Logins & Role-Based Dashboard Profiles

All 8 newly seeded domain accounts share password **`Aegis@2026!`** (hashed with ASP.NET Core Identity V3 PBKDF2-HMAC-SHA512; complies with `PasswordPolicy` MinLength=10, Upper+Lower+Number+Special). The default `SuperAdmin` user (`admin@admin.com`) retains its original credentials.

| Role ID | Role Name | Demo Login Email | Plant / BU Scope (`RLS`) | Assigned Dashboard Profile | Sidebar Menus / Form Permissions |
|---:|---|---|---|---|---|
| **1** | `SuperAdmin` | `admin@admin.com` | Global (`PlantId = NULL`, Admin) | **1 — Super Admin — Enterprise QHSE Command** | Full unrestricted menus & forms |
| **2** | `QhseDirector` | `director@aegisatlantis.com` | Global (`PlantId = NULL`, All 3 BUs) | **2 — QHSE Director Executive Dashboard** | 13 Root Folders / 54 Forms |
| **3** | `BuQhseManager` | `bumanager@aegisatlantis.com` | BU 1 (`Atlantic Offshore Energy`) | **3 — BU QHSE Manager Control Center** | 13 Root Folders / 54 Forms |
| **4** | `HseOfficer` | `hseofficer@aegisatlantis.com` | BU 1 (`Atlantic Offshore Energy`) | **4 — HSE Officer Field Safety Console** | 12 Root Folders / 39 Forms |
| **5** | `DepartmentManager` | `deptmanager@aegisatlantis.com` | BU 2 (`Gulf Marine & Logistics`) | **5 — Operations & Dept Manager Hub** | 10 Root Folders / 30 Forms |
| **6** | `Auditor` | `auditor@aegisatlantis.com` | Global (`PlantId = NULL`, All 3 BUs) | **6 — Lead Auditor Compliance Workspace** | 10 Root Folders / 30 Forms |
| **7** | `MedicFscLead` | `medic@aegisatlantis.com` | BU 1 (`Atlantic Offshore Energy`) | **7 — Medical & Catering Hygiene Desk** | 9 Root Folders / 19 Forms |
| **8** | `FleetCoordinator` | `fleet@aegisatlantis.com` | BU 2 (`Gulf Marine & Logistics`) | **8 — Journey & Fleet Dispatch Center** | 9 Root Folders / 20 Forms |
| **9** | `FrontlineEmployee` | `worker@aegisatlantis.com` | BU 1 (`Atlantic Offshore Energy`) | **9 — Frontline Worker Safety Portal** | 9 Root Folders / 16 Forms |

---

## 4. Dashboard Profile Matrix (Charts, KPIs, Live Notifications & Quick Links)

- **Profile 1 (`SuperAdmin`) & Profile 2 (`QhseDirector`)**:
  - **Charts:** Enterprise Safety Pyramid (`Pyramid`), TRCF Safety Rate Trend (`Line`), Top Initial Risk Funnel (`Funnel`), CAPA Action Status Split (`Pie`), Audit Compliance % by BU (`Bar`), Exposure Man-Hours Volume (`Area`), Incidents by Category (`Donut`).
  - **KPIs & Live Notifications:** High-Potential Events (`3`), Open CAPA Actions (`7`), Pending MOC Reviews (`3`), Audits Completed (`5`), Open Incidents Awaiting Triage (`5`), Published HSE Safety Bulletins (`4`).
- **Profile 3 (`BuQhseManager`)**:
  - **Charts:** Incidents by Category (`Donut`), CAPA Action Status Split (`Pie`), Permit to Work Pipeline (`Bar`), SafeTrack BBS Categories (`Bar`).
  - **KPIs & Live Notifications:** Open Incidents, Open CAPA, Active PTWs, Open NCs, Pending MOC Authorizations.
- **Profile 4 (`HseOfficer`)**:
  - **Charts:** Incidents by Category (`Donut`), SafeTrack BBS Categories (`Bar`), Permit to Work Pipeline (`Bar`).
  - **KPIs & Live Notifications:** Open Incidents, Active PTWs, SafeTrack Cards, Due/Overdue Equipment Calibrations, Published Safety Bulletins.
- **Profile 5 (`DepartmentManager`)**:
  - **Charts:** CAPA Action Status Split (`Pie`), Permit to Work Pipeline (`Bar`), Exposure Man-Hours Volume (`Area`).
  - **KPIs & Live Notifications:** Open CAPA, Open MOCs, Equipment Due, Expiring Certifications.
- **Profile 6 (`Auditor`)**:
  - **Charts:** Audit Compliance % by BU (`Bar`), Non-Conformances by Standard (`Radar`), CAPA Action Status Split (`Pie`).
  - **KPIs & Live Notifications:** Audits, Open NCs, Open CAPA, Expiring Certifications.
- **Profile 7 (`MedicFscLead`)**:
  - **Charts:** Clinic Visits Breakdown (`Donut`), SafeTrack BBS Categories (`Bar`), CAPA Action Status Split (`Pie`).
  - **KPIs & Live Notifications:** Medical Clinic Logs, Pending/Restricted Fit-to-Work, Expiring Certifications, Open CAPA.
- **Profile 8 (`FleetCoordinator`)**:
  - **Charts:** Journey Plan Dispatch Split (`Pie`), Exposure Man-Hours Volume (`Area`), Incidents by Category (`Donut`).
  - **KPIs & Live Notifications:** Active Road Journeys, Due/Overdue Equipment, SafeTrack Cards, Published Safety Bulletins.
- **Profile 9 (`FrontlineEmployee`)**:
  - **Charts:** SafeTrack BBS Categories (`Bar`), Permit to Work Pipeline (`Bar`).
  - **KPIs & Live Notifications:** SafeTrack Cards, Active PTWs, Published Safety Bulletins, Quick Reporting Links (`/HseIncident/HseIncidentFormList`, `/SafeTrackObservation/SafeTrackObservationFormList`, `/PermitToWork/PermitToWorkFormList`, `/ControlledLibraryDoc/ControlledLibraryDocFormList`).

---

## 5. Implemented BRD Modules & Where to Test Every Functionality in the UI

After starting the React UI (`npm --prefix C:\ClientProject\AegisA\AegisAtlantis\Presentation\ClientAdmin.ReactUI run dev`) and visiting `http://localhost:44966` (talking to `https://localhost:7292`):

1. **Multi-Role Dashboards, Charts, Live Notifications & KPIs**
   - **Where to test:** `/Notification/NotificationDisplay` (default landing screen right after login).
   - **What to verify:** Log in as `director@aegisatlantis.com`, `hseofficer@aegisatlantis.com`, `auditor@aegisatlantis.com`, `medic@aegisatlantis.com`, `fleet@aegisatlantis.com`, or `worker@aegisatlantis.com` (password `Aegis@2026!`) and verify different dashboards, charts, KPI cards, live alert counts, and sidebar menus appear per role.
2. **Row-Level Security (`PlantId`) Isolation**
   - **Where to test:** `/HseIncident/HseIncidentFormList`
   - **What to verify:** `director@aegisatlantis.com` sees all **6** incidents across BU 1, BU 2, and BU 3; `hseofficer@aegisatlantis.com` (`PlantId=1`) sees only **3** North Sea incidents; `deptmanager@aegisatlantis.com` (`PlantId=2`) sees only **2** Gulf Marine incidents.
3. **Module 1: HSE Incidents, Master-Detail Loss Grid, Formula Score, Signatures & Investigations**
   - **Where to test:** `HSE Incidents & Medical` -> `HSE Incidents` (`/HseIncident/HseIncidentFormList`), `HSE Investigations` (`/HseInvestigation/HseInvestigationFormList`), `Medical Clinic Logs` (`/MedicalClinicLog/MedicalClinicLogFormList`), `HSE Safety Alerts` (`/HseSafetyAlert/HseSafetyAlertFormList`).
   - **What to verify:** Open any Incident -> see `HseLossDetail` child grid (`QuantityLost * UnitCost = TotalLossCost` formula), `CalculatedRiskScore = SeverityLevel * LikelihoodLevel`, Reporter Signature pad, and active Workflow status banner. Open an Investigation -> see `RootCauseFactors` multi-select tags.
4. **Module 2 & 3: Service Quality (SQ) & Behavioral Safety (SafeTrack BBS)**
   - **Where to test:** `Service Quality & BBS` -> `Service Quality Events` (`/ServiceQualityEvent/ServiceQualityEventFormList`) and `SafeTrack Observations` (`/SafeTrackObservation/SafeTrackObservationFormList`).
   - **What to verify:** `EstimatedImpactCost = NonProductiveHours * HourlyRate` auto-calculation; multi-select Observation Categories on `SafeTrackObservation`.
5. **Module 4: Compliance Templates, Audits & Question/Response Master-Detail**
   - **Where to test:** `Audits & Inspections` -> `Checklist Templates` (`/ComplianceTemplate/ComplianceTemplateFormList`) and `Perform Audits & Inspections` (`/ComplianceExecution/ComplianceExecutionFormList`).
   - **What to verify:** Child `ChecklistQuestion` items under templates, `ChecklistResponse` items under audit executions, and live `CompliancePercent = ROUND((QuestionsCompliant * 100.0) / MAX(1, QuestionsChecked), 2)` formula.
6. **Module 5 & 6: Permit to Work (PTW + Barcodes) & Management of Change (MOC)**
   - **Where to test:** `Permits & Management of Change` -> `Permit to Work (PTW)` (`/PermitToWork/PermitToWorkFormList`) and `Management of Change (MOC)` (`/ChangeManagement/ChangeManagementFormList`).
   - **What to verify:** Printable `PermitBarcode` on PTWs, `PermitPrecautionLog` verification child grid, `PrecautionsSelected` checklist, `IssuerSignature`, and multi-stage MOC/PTW workflows (`WorkflowStage` synced with `admin.Role`).
7. **Module 7 & 8: Risk Assessments (HEMP/RIA), Hazard Controls & COSHH**
   - **Where to test:** `Risk Assessments (HEMP/COSHH)` -> `HEMP & RIA Assessments` (`/RiskAssessment/RiskAssessmentFormList`) and `COSHH Chemical Register` (`/CoshhAssessment/CoshhAssessmentFormList`).
   - **What to verify:** `HazardControlItem` child table with both `InitialRiskRating` & `ResidualRiskRating` formulas, plus parent `RiskReductionPct` calculation.
8. **Module 9 & 14: Food Safety & Catering (FSC), Meal Trace & Fit-to-Work**
   - **Where to test:** `Food Safety & Fit-to-Work` -> `Food Safety & Catering (FSC)` (`/FoodSafetyIncident/FoodSafetyIncidentFormList`) and `Fit To Work Clearances` (`/FitToWorkRecord/FitToWorkRecordFormList`).
9. **Module 10: Journey Management & Fleet Safety**
   - **Where to test:** `Journey & Fleet Safety` -> `Journey Plans` (`/JourneyPlan/JourneyPlanFormList`) and `Journey Vehicle Registry` (`/JourneyVehicle/JourneyVehicleFormList`).
   - **What to verify:** Printable `TripPassBarcode` and pre-trip checklist validation.
10. **Module 11 & 12: Training Sessions, Employee Certifications (Barcodes) & Equipment Registry**
    - **Where to test:** `Training & Equipment Compliance` -> `Training Sessions` (`/TrainingSession/TrainingSessionFormList`), `Employee Certifications` (`/EmployeeCertification/EmployeeCertificationFormList`), and `Equipment & Asset Registry` (`/EquipmentRegistry/EquipmentRegistryFormList`).
11. **Module 13, 15, 16, 17: Meetings (MOM), Non-Conformance, Consolidated CAPA Engine, KPI Sheets, Document Library, Forum, Delegations & Notifications**
    - **Where to test:**
      - `Meetings, NC & CAPA` -> `Consolidated Action Items`, `Non-Conformance (NC)`, `Safety Meetings (MOM)` (`MeetingMinuteItem` child grid).
      - `KPI Sheets, Library & Governance` -> `Operational Metrics Sheets` (auto `CalculatedLtifr` & `CalculatedTrcf` per million man-hours), `Controlled Document Library`, `QHSE Forum & Ticker`, `Authority Delegations`, and `Operational Notifications`.

---

## 6. Seeded Data Summary (`AEGISATLANTIS_AEGISA`)

- **Security & Dashboards:** 9 Roles, 9 AppUsers, 314 MenuPermissions, 258 FormPermissions, 19 FieldRoleMappings, 9 DashboardProfiles, 31 PredefinedQueries, 12 KPIs (+ 12 KpiMesurement rows), 10 Active Notifications, 10 Quick Links, 12 ChartConfigurations, 128 TileLayouts, 11 WorkflowHeaders, 5 Active WorkflowInstances + WorkflowHistory logs.
- **Organization & Masters:** 6 Departments, 8 Designations, 12 Employees, 2 CompanyEntities, 3 BusinessUnits, 6 OperationalSites, 8 WorkLocations, 4 CrewShifts, 4 ContractorFirms, 8 IncidentCategories, 9 RootCauseFactors, 5 RiskMatrixBands, 5 PermitTypes, 8 PermitPrecautions, 6 ObservationCategories, 4 ActionPriorities, 6 TrainingCourses, 5 EquipmentCategories, 4 MeetingCategories.
- **Operational QHSE Records:** 6 HseIncidents (+ 6 HseLossDetails), 4 HseInvestigations, 5 MedicalClinicLogs, 4 HseSafetyAlerts, 4 ServiceQualityEvents, 8 SafeTrackObservations, 3 ComplianceTemplates (+ 9 ChecklistQuestions), 5 ComplianceExecutions (+ 6 ChecklistResponses), 6 PermitToWorks (+ 5 PermitPrecautionLogs), 4 ChangeManagements, 4 RiskAssessments (+ 5 HazardControlItems), 4 CoshhAssessments, 3 FoodSafetyIncidents (+ 3 FscMealTraces), 6 FitToWorkRecords, 5 JourneyVehicles, 5 JourneyPlans, 4 TrainingSessions (+ 7 TrainingParticipants), 7 EmployeeCertifications, 6 EquipmentRegistry items, 4 SafetyMeetings (+ 4 MeetingMinuteItems), 4 NonConformances, 8 ActionItems, 6 OperationalMetricsSheets, 5 ControlledLibraryDocs, 4 PortalDiscussions, 3 AuthorityDelegations, 4 SystemNotifications.
