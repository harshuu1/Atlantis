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
        "name": "designationCode",
        "label": "Designation Code",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 20,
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
        "name": "designationTitle",
        "label": "Designation Title",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 100,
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
        "name": "description",
        "label": "Description",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": 250,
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
        "name": "isActive",
        "label": "Is Active",
        "controlType": "Bit",
        "dataType": null,
        "required": false,
        "readOnly": false,
        "maxLength": null,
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
const DEFAULTS: Record<string, any> = {};

export const DesignationMasterFormDetails: React.FC = () => {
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
      .get<any>(`/designations/${id}`)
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
        savedRes = await http.put('/forms/designationmasterform', payload);
      } else {
        savedRes = await http.post('/forms/designationmasterform', payload);
      }
      showToast('Designation Master Form saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues(hydrateFormValues(SECTIONS, DEFAULTS, DEFAULTS, FORMULAS));
        navigate('/Designation/DesignationMasterFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/Designation/DesignationMasterFormDetails/${returnedId}`);
      } else {
        navigate('/Designation/DesignationMasterFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving Designation Master Form.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="Designation Master Form"
      tableName="Designation"
      formId={2}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ false }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/Designation/DesignationMasterFormList')}
    />
  );
};

export default DesignationMasterFormDetails;
