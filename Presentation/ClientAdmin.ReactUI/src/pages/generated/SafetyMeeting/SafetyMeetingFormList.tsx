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
    "key": "meetingCode",
    "title": "Meeting Code"
  },
  {
    "key": "meetingCategoryId",
    "title": "Meeting Type"
  },
  {
    "key": "plantId",
    "title": "Business Unit"
  },
  {
    "key": "meetingDate",
    "title": "Meeting Date & Time"
  },
  {
    "key": "venueLocationId",
    "title": "Venue"
  },
  {
    "key": "chairEmpId",
    "title": "Meeting Chair"
  },
  {
    "key": "meetingTitle",
    "title": "Meeting Subject"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "meetingCode",
    "label": "Meeting Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "itemOrder",
    "label": "Agenda No",
    "controlType": "Int",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "meetingCategoryId",
    "label": "Meeting Type",
    "controlType": "DropDown",
    "lookupEndpoint": "/meetingcategorys",
    "lookupValueField": "id",
    "lookupTextField": "meetingTypeName"
  },
  {
    "name": "discussionTopic",
    "label": "Agenda / Discussion Point",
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
    "name": "decisionSummary",
    "label": "Decision / Resolution",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "meetingDate",
    "label": "Meeting Date & Time",
    "controlType": "Datetime",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "ownerEmpId",
    "label": "Action Owner",
    "controlType": "DropDown",
    "lookupEndpoint": "/employees",
    "lookupValueField": "id",
    "lookupTextField": "firstName"
  }
];

export const SafetyMeetingFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/SafetyMeeting/SafetyMeetingFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/safetymeetings/safetymeetinglistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load SafetyMeeting.', 'error');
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
      const usage = await http.get<any>(`/safetymeetings/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/safetymeetings/${rid}`);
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
        exportFileName="SafetyMeeting_SafetyMeetingForm"
        onAdd={() => navigate('/SafetyMeeting/SafetyMeetingFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/SafetyMeeting/SafetyMeetingFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default SafetyMeetingFormList;
