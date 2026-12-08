import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { FormShell, FormSectionConfig } from '../../../components/form/FormShell';
import { useToast } from '../../../contexts/ToastContext';
import { applyFormulas, FormulaRule } from '../../../engines/formulaEngine';
import { hydrateFormValues, prepareFormPayload } from '../../../utils/formPayload';

const SECTIONS: FormSectionConfig[] = [
  {
    "id": "sec_0_summary",
    "title": "Summary",
    "fields": [
      {
        "name": "itemOrder",
        "label": "Agenda No",
        "controlType": "Int",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "discussionTopic",
        "label": "Agenda / Discussion Point",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 180,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "decisionSummary",
        "label": "Decision / Resolution",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 600,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "ownerEmpId",
        "label": "Action Owner",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": "/employees",
        "lookupValueField": "id",
        "lookupTextField": "firstName",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "targetDate",
        "label": "Target Date",
        "controlType": "Date",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      },
      {
        "name": "actionCreated",
        "label": "CAPA Logged",
        "controlType": "Switches",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": null,
        "lookupValueField": "id",
        "lookupTextField": "name",
        "parentField": null,
        "cascadeEndpoint": null,
        "idsField": null,
        "barcodeType": null,
        "min": null,
        "max": null,
        "step": null,
        "colSpan": 6
      }
    ]
  }
];
const FORMULAS: FormulaRule[] = [];
const DEFAULTS: Record<string, any> = {
  "itemOrder": "1",
  "actionCreated": "1"
};

export const MeetingMinuteItemFormDetails: React.FC = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { showToast } = useToast();

  const [values, setValues] = useState<Record<string, any>>(() => hydrateFormValues(SECTIONS, DEFAULTS, DEFAULTS, FORMULAS));
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    if (!id) {
      setValues(hydrateFormValues(SECTIONS, DEFAULTS, DEFAULTS, FORMULAS));
      return;
    }
    http
      .get<any>(`/meetingminuteitems/${id}`)
      .then((res) => {
        if (res && typeof res === 'object') {
          setValues(hydrateFormValues(SECTIONS, res, DEFAULTS, FORMULAS));
        }
      })
      .catch((err: any) => showToast(err?.message || 'Could not load record.', 'error'));
  }, [id, showToast]);

  const handleFieldChange = (name: string, value: any) => {
    setValues((prev) => applyFormulas(FORMULAS, { ...prev, [name]: value }));
    if (errors[name]) {
      setErrors((prev) => {
        const next = { ...prev };
        delete next[name];
        return next;
      });
    }
  };

  const validate = () => {
    const nextErr: Record<string, string> = {};
    const vKeys = Object.keys(values);
    SECTIONS.forEach((s) => {
      s.fields.forEach((f) => {
        if (f.required) {
          const ci = values[f.name] === undefined ? vKeys.find((k) => k.toLowerCase() === f.name.toLowerCase()) : undefined;
          const v = values[f.name] !== undefined ? values[f.name] : ci ? values[ci] : undefined;
          if (v === undefined || v === null || v === '') {
            nextErr[f.name] = `${f.label} is required`;
          }
        }
      });
    });
    setErrors(nextErr);
    return Object.keys(nextErr).length === 0;
  };

  const handleSave = async (mode: 'save' | 'continue' | 'reuse') => {
    if (!validate()) return;
    setSaving(true);
    try {
      const payload = prepareFormPayload(SECTIONS, values);
      let savedRes: any;
      if (id) {
        payload.id = Number(id) || id;
        savedRes = await http.put('/forms/meetingminuteitemform', payload);
      } else {
        savedRes = await http.post('/forms/meetingminuteitemform', payload);
      }
      showToast('MeetingMinuteItem saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues(hydrateFormValues(SECTIONS, DEFAULTS, DEFAULTS, FORMULAS));
        navigate('/MeetingMinuteItem/MeetingMinuteItemFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/MeetingMinuteItem/MeetingMinuteItemFormDetails/${returnedId}`);
      } else {
        navigate('/MeetingMinuteItem/MeetingMinuteItemFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving MeetingMinuteItem.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="MeetingMinuteItem"
      tableName="MeetingMinuteItem"
      formId={1052}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ false }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/MeetingMinuteItem/MeetingMinuteItemFormList')}
    />
  );
};

export default MeetingMinuteItemFormDetails;
