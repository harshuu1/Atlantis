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
    "key": "ptwNumber",
    "title": "PTW Number"
  },
  {
    "key": "permitTypeId",
    "title": "Permit Type"
  },
  {
    "key": "plantId",
    "title": "Business Unit"
  },
  {
    "key": "siteId",
    "title": "Site / Rig"
  },
  {
    "key": "workLocationId",
    "title": "Work Area"
  },
  {
    "key": "contractorId",
    "title": "Performing Contractor"
  },
  {
    "key": "applicantEmpId",
    "title": "Permit Applicant"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "ptwNumber",
    "label": "PTW Number",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "precautionId",
    "label": "Precaution",
    "controlType": "DropDown",
    "lookupEndpoint": "/permitprecautions",
    "lookupValueField": "id",
    "lookupTextField": "precautionTitle"
  },
  {
    "name": "permitTypeId",
    "label": "Permit Type",
    "controlType": "DropDown",
    "lookupEndpoint": "/permittypemasters",
    "lookupValueField": "id",
    "lookupTextField": "permitTypeName"
  },
  {
    "name": "verifierNotes",
    "label": "Verifier Remarks",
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
    "name": "siteId",
    "label": "Site / Rig",
    "controlType": "DropDown",
    "lookupEndpoint": "/operationalsites",
    "lookupValueField": "id",
    "lookupTextField": "siteName"
  }
];

export const PermitToWorkFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/PermitToWork/PermitToWorkFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/permittoworks/permittoworklistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load PermitToWork.', 'error');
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
      const usage = await http.get<any>(`/permittoworks/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/permittoworks/${rid}`);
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
        isBarcodePrinting={ true }
        exportFileName="PermitToWork_PermitToWorkForm"
        onAdd={() => navigate('/PermitToWork/PermitToWorkFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/PermitToWork/PermitToWorkFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default PermitToWorkFormList;
