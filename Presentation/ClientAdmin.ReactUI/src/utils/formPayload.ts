import { DynamicFieldConfig } from '../components/controls/DynamicField';
import { FormSectionConfig } from '../components/form/FormShell';
import { applyFormulas, FormulaRule } from '../engines/formulaEngine';

function findKeyCi(obj: Record<string, any>, target: string): string | undefined {
  if (!obj || typeof obj !== 'object') return undefined;
  if (obj[target] !== undefined) return target;
  const low = target.toLowerCase();
  return Object.keys(obj).find((k) => k.toLowerCase() === low);
}

export function findIdsKeyForField(obj: Record<string, any>, field: DynamicFieldConfig): string | undefined {
  if (field.idsField) {
    const existing = findKeyCi(obj, field.idsField);
    if (existing) return existing;
  }
  const prefix = `${field.name.toLowerCase()}_`;
  const match = Object.keys(obj).find((k) => k.toLowerCase().startsWith(prefix) && k.toLowerCase().endsWith('ids'));
  if (match) return match;
  return field.idsField;
}

function toDataUrlIfBase64(val: any): string {
  if (typeof val !== 'string' || !val.trim()) return '';
  if (val.startsWith('data:') || val.startsWith('http://') || val.startsWith('https://') || val.startsWith('/')) {
    return val;
  }
  if (val.length > 32 && /^[A-Za-z0-9+/=]+$/.test(val.trim())) {
    return `data:image/png;base64,${val.trim()}`;
  }
  return val;
}

function stripDataUrlPrefix(val: any): string | null {
  if (typeof val !== 'string') return null;
  const trimmed = val.trim();
  if (!trimmed) return null;
  if (trimmed.startsWith('data:')) {
    const idx = trimmed.indexOf(',');
    return idx >= 0 ? trimmed.slice(idx + 1) : null;
  }
  return trimmed;
}

/**
 * Normalizes API response / DEFAULTS into form state ready for all React controls
 * (including Multiselect/Checkboxgroup *_Ids, Signature/Image base64, RangeSlider Min/Max, and FormulaExpr).
 */
export function hydrateFormValues(
  sections: FormSectionConfig[],
  source: Record<string, any>,
  defaults: Record<string, any> = {},
  formulas: FormulaRule[] = []
): Record<string, any> {
  const out: Record<string, any> = { ...defaults, ...source };
  const keys = Object.keys(out);

  sections.forEach((sec) => {
    sec.fields.forEach((f) => {
      const ct = (f.controlType || f.dataType || '').toLowerCase();
      if (out[f.name] === undefined) {
        const ci = keys.find((k) => k.toLowerCase() === f.name.toLowerCase());
        if (ci && out[ci] !== undefined) out[f.name] = out[ci];
      }

      const v = out[f.name];

      if (ct === 'bit' || ct === 'switches' || ct === 'boolean') {
        if (typeof v === 'string') {
          out[f.name] = v.toLowerCase() === 'true' || v === '1';
        }
      } else if (['int', 'bigint', 'smallint', 'tinyint', 'decimal', 'float', 'money', 'numeric', 'slider', 'rating'].includes(ct)) {
        if (typeof v === 'string' && v.trim() !== '' && !isNaN(Number(v))) {
          out[f.name] = Number(v);
        }
      } else if (ct === 'multiselect' || ct === 'checkboxgroup') {
        const idsKey = findIdsKeyForField(out, f);
        const idsRaw = idsKey ? out[idsKey] : undefined;
        if (Array.isArray(idsRaw)) {
          out[f.name] = idsRaw.map(String);
        } else if (typeof idsRaw === 'string' && idsRaw.trim() !== '') {
          out[f.name] = idsRaw
            .split(',')
            .map((x) => x.trim())
            .filter(Boolean);
        } else if (typeof v === 'string' && v.trim() !== '') {
          out[f.name] = v
            .split(',')
            .map((x) => x.trim())
            .filter(Boolean);
        }
      } else if (ct === 'rangeslider') {
        const minKey = findKeyCi(out, `${f.name}Min`) || `${f.name}Min`;
        const maxKey = findKeyCi(out, `${f.name}Max`) || `${f.name}Max`;
        if ((out[minKey] === undefined || out[maxKey] === undefined) && typeof v === 'string' && v.includes(',')) {
          const [a, b] = v.split(',').map((x) => Number(x.trim()));
          if (!isNaN(a) && out[minKey] === undefined) out[minKey] = a;
          if (!isNaN(b) && out[maxKey] === undefined) out[maxKey] = b;
        }
        const curMin = out[minKey] ?? f.min ?? 0;
        const curMax = out[maxKey] ?? f.max ?? 100;
        out[minKey] = curMin;
        out[maxKey] = curMax;
        out[f.name] = `${curMin},${curMax}`;
      } else if (ct === 'signature') {
        const b64Key = findKeyCi(out, `${f.name}Base64`) || `${f.name}Base64`;
        const b64 = out[b64Key];
        const raw = out[f.name];
        const display = b64 || (raw ? toDataUrlIfBase64(raw) : '');
        if (display) {
          out[f.name] = display;
          out[b64Key] = display.startsWith('data:') ? display : toDataUrlIfBase64(display);
        }
      } else if (ct === 'image' || ct === 'imageupload' || ct === 'varbinary') {
        const b64Key = findKeyCi(out, `${f.name}ImageBase64`) || `${f.name}ImageBase64`;
        const b64 = out[b64Key];
        const raw = out[f.name];
        const display = b64 || (raw ? toDataUrlIfBase64(raw) : '');
        if (display) {
          out[f.name] = display;
          out[b64Key] = display;
        }
      }
    });
  });

  return formulas && formulas.length > 0 ? applyFormulas(formulas, out) : out;
}

/**
 * Serializes React form state cleanly into the exact ASP.NET Core DTO contract before POST/PUT:
 * - Multiselect / Checkboxgroup -> populates `{field}_{Table}Ids` as comma-separated IDs and nulls array on scalar field
 * - Signature / Image -> populates `*Base64` / `*ImageBase64` AND strips data: prefix on `byte[]?` property (or nulls if empty)
 * - Rangeslider -> populates `{field}Min` and `{field}Max` numeric decimals
 * - Empty string `""` on date / time / number / dropdown -> `null`
 */
export function prepareFormPayload(sections: FormSectionConfig[], values: Record<string, any>): Record<string, any> {
  const payload: Record<string, any> = { ...values };

  sections.forEach((sec) => {
    sec.fields.forEach((f) => {
      const ct = (f.controlType || f.dataType || '').toLowerCase();
      const scalarKey = findKeyCi(payload, f.name) || f.name;
      const rawVal = payload[scalarKey];

      if (ct === 'multiselect' || ct === 'checkboxgroup') {
        const idsKey = findIdsKeyForField(payload, f);
        let idList: string[] = [];
        if (Array.isArray(rawVal)) {
          idList = rawVal.map((x) => String(x).trim()).filter(Boolean);
        } else if (typeof rawVal === 'string' && rawVal.trim() !== '') {
          idList = rawVal
            .split(',')
            .map((x) => x.trim())
            .filter(Boolean);
        } else if (idsKey && typeof payload[idsKey] === 'string' && payload[idsKey].trim() !== '') {
          idList = payload[idsKey]
            .split(',')
            .map((x: string) => x.trim())
            .filter(Boolean);
        }

        const uniqueIds = Array.from(new Set(idList));
        if (idsKey) {
          payload[idsKey] = uniqueIds.join(',');
        }
        // Clear array from scalar DTO property (which is typically Int32? or string?) to avoid JSON 400 parse errors
        payload[scalarKey] = null;
        if (scalarKey !== f.name) payload[f.name] = null;
      } else if (ct === 'signature') {
        const b64Key = findKeyCi(payload, `${f.name}Base64`) || `${f.name}Base64`;
        const dataUrl = typeof rawVal === 'string' && rawVal.startsWith('data:') ? rawVal : payload[b64Key];
        const pureB64 = stripDataUrlPrefix(rawVal) || stripDataUrlPrefix(dataUrl);
        if (pureB64) {
          payload[scalarKey] = pureB64;
          payload[b64Key] = dataUrl && typeof dataUrl === 'string' && dataUrl.startsWith('data:') ? dataUrl : `data:image/png;base64,${pureB64}`;
        } else {
          payload[scalarKey] = null;
          payload[b64Key] = null;
        }
      } else if (ct === 'image' || ct === 'imageupload' || ct === 'varbinary') {
        const b64Key = findKeyCi(payload, `${f.name}ImageBase64`) || `${f.name}ImageBase64`;
        const pureB64 = stripDataUrlPrefix(rawVal) || stripDataUrlPrefix(payload[b64Key]);
        if (typeof rawVal === 'string' && rawVal.startsWith('data:')) {
          payload[b64Key] = rawVal;
          payload[scalarKey] = pureB64;
        } else if (pureB64) {
          payload[scalarKey] = pureB64;
        } else {
          payload[scalarKey] = null;
          payload[b64Key] = null;
        }
      } else if (ct === 'rangeslider') {
        const minKey = findKeyCi(payload, `${f.name}Min`) || `${f.name}Min`;
        const maxKey = findKeyCi(payload, `${f.name}Max`) || `${f.name}Max`;
        if (payload[minKey] !== undefined && payload[minKey] !== null && payload[minKey] !== '') {
          payload[minKey] = Number(payload[minKey]);
        }
        if (payload[maxKey] !== undefined && payload[maxKey] !== null && payload[maxKey] !== '') {
          payload[maxKey] = Number(payload[maxKey]);
        }
        delete payload[scalarKey];
      } else if (ct === 'timeduration') {
        if (rawVal === '' || rawVal === undefined) {
          payload[scalarKey] = null;
        } else if (typeof rawVal === 'string' && /^\d{2}:\d{2}$/.test(rawVal.trim())) {
          payload[scalarKey] = `${rawVal.trim()}:00`;
        }
      } else if (
        ['date', 'datetime', 'int', 'bigint', 'smallint', 'tinyint', 'decimal', 'float', 'money', 'numeric', 'dropdown', 'select', 'slider', 'rating'].includes(
          ct
        )
      ) {
        if (rawVal === '') {
          payload[scalarKey] = null;
        } else if (ct === 'dropdown' || ct === 'select') {
          if (typeof rawVal === 'string' && /^\d+$/.test(rawVal.trim())) {
            payload[scalarKey] = Number(rawVal.trim());
          }
        }
      }
    });
  });

  return payload;
}
