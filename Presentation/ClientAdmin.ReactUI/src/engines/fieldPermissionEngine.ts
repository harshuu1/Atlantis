import { http } from '../api/httpClient';

export interface FieldPermissionRule {
  fieldName: string;
  isVisible: boolean;
  isEditable: boolean;
}

export async function fetchCurrentFieldPermissions(
  formId: number,
  tableName?: string
): Promise<Record<string, FieldPermissionRule>> {
  if (!formId && !tableName) return {};
  try {
    const qs = new URLSearchParams();
    if (formId) qs.set('formId', String(formId));
    if (tableName) qs.set('tableName', tableName);
    const res = await http.get<any>(`/field-permissions/current?${qs.toString()}`);
    const map: Record<string, FieldPermissionRule> = {};
    if (res && !Array.isArray(res) && typeof res === 'object' && !Array.isArray(res?.data)) {
      const dict = res?.data && typeof res.data === 'object' ? res.data : res;
      Object.entries(dict).forEach(([k, level]) => {
        const name = String(k || '').toLowerCase();
        const lvl = String(level || '').toLowerCase();
        if (name && (lvl === 'hidden' || lvl === 'readonly' || lvl === 'editable')) {
          map[name] = {
            fieldName: name,
            isVisible: lvl !== 'hidden',
            isEditable: lvl !== 'readonly' && lvl !== 'hidden'
          };
        }
      });
      return map;
    }
    const list = Array.isArray(res) ? res : Array.isArray(res?.data) ? res.data : [];
    list.forEach((item: any) => {
      const name = String(item.fieldName || item.name || '').toLowerCase();
      if (name) {
        map[name] = {
          fieldName: name,
          isVisible: item.isVisible ?? item.canView ?? true,
          isEditable: item.isEditable ?? item.canEdit ?? true
        };
      }
    });
    return map;
  } catch {
    return {};
  }
}
