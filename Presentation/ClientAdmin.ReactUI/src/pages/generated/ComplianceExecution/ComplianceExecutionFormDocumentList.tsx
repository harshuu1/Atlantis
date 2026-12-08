import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { DataGrid } from '../../../components/grid/DataGrid';
import { useToast } from '../../../contexts/ToastContext';

export const ComplianceExecutionFormDocumentList: React.FC = () => {
  const navigate = useNavigate();
  const { showToast } = useToast();
  const [rows, setRows] = useState<any[]>([]);
  const [loading, setLoading] = useState(false);

  const load = () => {
    setLoading(true);
    http
      .get<any>('/complianceexecutionformdocuments')
      .then((res) => setRows(Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : []))
      .catch((err: any) => showToast(err?.message || 'Could not load documents.', 'error'))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, []);

  return (
    <DataGrid
      columns={[
        { key: 'documentName', title: 'Document Name' },
        { key: 'fileName', title: 'File Name' },
        { key: 'createdDate', title: 'Created Date' }
      ]}
      data={rows}
      loading={loading}
      exportFileName="ComplianceExecutionFormDocument"
      onAdd={() => navigate('/ComplianceExecution/ComplianceExecutionFormDocumentDetails')}
      onEdit={(row) => navigate(`/ComplianceExecution/ComplianceExecutionFormDocumentDetails/${row.id ?? row.ID}`)}
    />
  );
};

export default ComplianceExecutionFormDocumentList;
