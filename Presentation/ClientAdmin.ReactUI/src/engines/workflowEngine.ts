import { http } from '../api/httpClient';

export interface WorkflowTransitionItem {
  transitionId: number;
  actionName: string;
  buttonLabel?: string;
  buttonColor?: string;
  requiresComments?: boolean;
  toStageId?: number;
  toStageName?: string;
  canExecute?: boolean;
  disabledReason?: string;
}

export interface WorkflowDefinition {
  workflowId?: number;
  currentStatus?: string;
  statuses?: Array<{ id: number; name: string; color?: string }>;
  transitions?: Array<{ id: number; actionName: string; buttonLabel?: string; targetStatus?: string; requiresComment?: boolean }>;
}

export async function fetchWorkflowByForm(formId: number, tableName?: string): Promise<WorkflowDefinition | null> {
  if (!formId) return null;
  try {
    const qs = tableName ? `?tableName=${encodeURIComponent(tableName)}` : '';
    return await http.get<WorkflowDefinition>(`/workflow/by-form/${formId}${qs}`);
  } catch {
    return null;
  }
}

export async function fetchWorkflowStatus(formId: number, recordId: number | string, tableName?: string): Promise<any> {
  if (!formId || !recordId || !tableName) return null;
  try {
    return await http.get(
      `/workflow/status?formId=${formId}&tableName=${encodeURIComponent(tableName)}&recordId=${encodeURIComponent(String(recordId))}`
    );
  } catch {
    return null;
  }
}

export async function triggerWorkflowTransition(payload: {
  formId: number;
  tableName: string;
  recordId: number | string;
  transitionId: number;
  comments?: string;
}): Promise<any> {
  return http.post('/workflow/transition', {
    formId: payload.formId,
    tableName: payload.tableName,
    recordId: String(payload.recordId),
    transitionId: payload.transitionId,
    comments: payload.comments ?? ''
  });
}
