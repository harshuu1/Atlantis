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
    "key": "delegationCode",
    "title": "Delegation Code"
  },
  {
    "key": "fromEmpId",
    "title": "Delegating Authority"
  },
  {
    "key": "toEmpId",
    "title": "Delegate Assignee"
  },
  {
    "key": "moduleScope",
    "title": "Delegated Module Scope"
  },
  {
    "key": "validFrom",
    "title": "Start Date"
  },
  {
    "key": "validTo",
    "title": "End Date"
  },
  {
    "key": "isActive",
    "title": "Active"
  }
];
const SEARCH_FIELDS: DynamicFieldConfig[] = [
  {
    "name": "delegationCode",
    "label": "Delegation Code",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  },
  {
    "name": "fromEmpId",
    "label": "Delegating Authority",
    "controlType": "DropDown",
    "lookupEndpoint": "/employees",
    "lookupValueField": "id",
    "lookupTextField": "firstName"
  },
  {
    "name": "toEmpId",
    "label": "Delegate Assignee",
    "controlType": "DropDown",
    "lookupEndpoint": "/employees",
    "lookupValueField": "id",
    "lookupTextField": "firstName"
  },
  {
    "name": "moduleScope",
    "label": "Delegated Module Scope",
    "controlType": "Nvarchar",
    "lookupEndpoint": null,
    "lookupValueField": "id",
    "lookupTextField": "name"
  }
];

export const AuthorityDelegationFormList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const { getPathPermissions } = usePermissions();
  const perms = getPathPermissions('/AuthorityDelegation/AuthorityDelegationFormList');

  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const loadRows = useCallback(async (filters: SearchFilterCriterion[] = []) => {
    setLoading(true);
    try {
      const res = await http.post<any>('/authoritydelegations/authoritydelegationlistprofile', {
        take: 500,
        skip: 0,
        page: 1,
        pageSize: 500,
        filter: filters.length ? { logic: 'and', filters } : null
      });
      const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : Array.isArray(res?.items) ? res.items : [];
      setRows(list);
    } catch (err: any) {
      showToast(err?.message || 'Failed to load AuthorityDelegation.', 'error');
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
      const usage = await http.get<any>(`/authoritydelegations/${rid}/usage`).catch(() => null);
      const refs = Array.isArray(usage) ? usage : usage?.references;
      if (Array.isArray(refs) && refs.some((r: any) => r.hasChildReferences)) {
        showToast('Cannot delete record because child references exist.', 'warning');
        return;
      }
      await http.del(`/authoritydelegations/${rid}`);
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
        exportFileName="AuthorityDelegation_AuthorityDelegationForm"
        onAdd={() => navigate('/AuthorityDelegation/AuthorityDelegationFormDetails')}
        onEdit={(row) => {
          const rid = row.id ?? row.ID ?? row.Id;
          navigate(`/AuthorityDelegation/AuthorityDelegationFormDetails/${rid}`);
        }}
        onDelete={handleDelete}
      />
    </div>
  );
};

export default AuthorityDelegationFormList;
