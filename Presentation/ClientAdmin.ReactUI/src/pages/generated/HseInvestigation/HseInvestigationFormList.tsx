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
    "key": "investigationNo",
    "title": "Investigation No"
  },
  {
    "key": "hseIncidentId",
    "title": "HSE Incident"
  },
  {
    "key": "plantId",
    "title": "Business Unit"
  },
  {
    "key": "teamLeadEmpId",
    "title": "Investigation Lead"
  },
  {
    "key": "lifeSavingRuleBreach",
    "title": "Life-Saving Rule Breach"
  },
  {
    "key": "probabilityRating",
    "title": "Probability (1-5)"
  },
  {
    "key": "potentialSeverity",
    "title": "Potential Severity (1-5)"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "investigationNo",
    "label": "Investigation No",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "hseIncidentId",
    "label": "HSE Incident",
    "controlType": "DropDown",
    "lookupEndpoint": "/hseincidents",
    "lookupValueField": "id",
    "lookupTextField": "eventNumber"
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
    "name": "teamLeadEmpId",
    "label": "Investigation Lead",
    "controlType": "DropDown",
    "lookupEndpoint": "/employees",
    "lookupValueField": "id",
    "lookupTextField": "firstName"
  }
];

export const HseInvestigationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/HseInvestigation/HseInvestigationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/hseinvestigations/hseinvestigationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load HseInvestigation.', 'error');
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
      const usage = await http.get<any>(`/hseinvestigations/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/hseinvestigations/${rid}`);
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
        exportFileName="HseInvestigation_HseInvestigationForm"
        onAdd={() => navigate('/HseInvestigation/HseInvestigationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/HseInvestigation/HseInvestigationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default HseInvestigationFormList;
