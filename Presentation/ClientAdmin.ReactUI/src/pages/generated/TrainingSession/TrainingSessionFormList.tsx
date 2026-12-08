import React, { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { DataGrid, GridColumnConfig } from '../../../components/grid/DataGrid';
import { SearchCriteriaPanel, SearchFilterCriterion } from '../../../components/search/SearchCriteriaPanel';
import { DynamicFieldConfig } from '../../../components/controls/DynamicField';
import { useToast } from '../../../contexts/ToastContext';
import { usePermissions } from '../../../contexts/PermissionContext';

const COLUMNS: GridColumnConfig[] = [
  {
    "key": "sessionCode",
    "title": "Session Code"
  },
  {
    "key": "courseId",
    "title": "Training Course"
  },
  {
    "key": "plantId",
    "title": "Business Unit"
  },
  {
    "key": "siteId",
    "title": "Venue / Site"
  },
  {
    "key": "instructorName",
    "title": "Lead Instructor"
  },
  {
    "key": "sessionDate",
    "title": "Session Date"
  },
  {
    "key": "durationHours",
    "title": "Session Duration"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "sessionCode",
    "label": "Session Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "employeeId",
    "label": "Trainee Employee",
    "controlType": "DropDown",
    "lookupEndpoint": "/employees",
    "lookupValueField": "id",
    "lookupTextField": "firstName"
  },
  {
    "name": "courseId",
    "label": "Training Course",
    "controlType": "DropDown",
    "lookupEndpoint": "/trainingcourses",
    "lookupValueField": "id",
    "lookupTextField": "courseTitle"
  },
  {
    "name": "attendanceStatus",
    "label": "Attendance",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "plantId",
    "label": "Business Unit",
    "controlType": "DropDown",
    "lookupEndpoint": "/businessunits",
    "lookupValueField": "id",
    "lookupTextField": "buName"
  },
  {
    "name": "assessmentScore",
    "label": "Score (%)",
    "controlType": "Decimal",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "siteId",
    "label": "Venue / Site",
    "controlType": "DropDown",
    "lookupEndpoint": "/operationalsites",
    "lookupValueField": "id",
    "lookupTextField": "siteName"
  }
];

export const TrainingSessionFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/TrainingSession/TrainingSessionFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/trainingsessions/trainingsessionlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load TrainingSession.', 'error');
      setRows([]);
    } finally {
      setLoading(false);
    }
  }, [showToast]);

  useEffect(() => {
    loadRows();
  }, [loadRows]);

  const handleDelete = async (row: any) => {
    const rid = row.id ?? row.ID ?? row.Id;
    if (!rid) return;
    if (!window.confirm('Are you sure you want to delete this record?')) return;
    try {
      const usage = await http.get<any>(`/trainingsessions/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/trainingsessions/${rid}`);
      showToast('Record deleted successfully.', 'success');
      loadRows();
    } catch (err: any) {
      showToast(err?.message || 'Delete failed.', 'error');
    }
  };

  return (
    <div>
      <SearchCriteriaPanel
        fields={SEARCH_FIELDS}
        onSearch={(filters) => loadRows(filters)}
        onClear={() => loadRows([])}
      />
      <DataGrid
        columns={COLUMNS}
        data={rows}
        loading={loading}
        canAdd={perms.canAdd}
        canEdit={perms.canEdit}
        canDelete={perms.canDelete}
        canExport={perms.canExport}
        selectable={ false }
        isBarcodePrinting={ false }
        exportFileName="TrainingSession_TrainingSessionForm"
        onAdd={() => navigate('/TrainingSession/TrainingSessionFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/TrainingSession/TrainingSessionFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default TrainingSessionFormList;
