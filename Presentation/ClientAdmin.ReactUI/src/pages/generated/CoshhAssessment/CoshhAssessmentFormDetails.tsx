import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { http } from '../../../api/httpClient';
import { FormShell, FormSectionConfig } from '../../../components/form/FormShell';
import { useToast } from '../../../contexts/ToastContext';
import { applyFormulas, FormulaRule } from '../../../engines/formulaEngine';
import { hydrateFormValues, prepareFormPayload } from '../../../utils/formPayload';

const SECTIONS: FormSectionConfig[] = [
  {
    "id": "sec_0_substanceexposure",
    "title": "Substance & Exposure",
    "fields": [
      {
        "name": "coshhCode",
        "label": "COSHH Code",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 30,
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
        "name": "substanceName",
        "label": "Hazardous Substance Name",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 150,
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
        "name": "plantId",
        "label": "Business Unit",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": "/businessunits",
        "lookupValueField": "id",
        "lookupTextField": "buName",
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
        "name": "workLocationId",
        "label": "Usage Location",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": "/worklocations",
        "lookupValueField": "id",
        "lookupTextField": "locationName",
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
        "name": "activityProcess",
        "label": "Work Process / Activity",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 500,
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
        "name": "twa8HrLimit",
        "label": "8-Hr TWA Limit (ppm)",
        "controlType": "Decimal",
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
        "name": "stel15MinLimit",
        "label": "15-Min STEL Limit (ppm)",
        "controlType": "Decimal",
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
      }
    ]
  },
  {
    "id": "sec_1_emergencycontrols",
    "title": "Emergency & Controls",
    "fields": [
      {
        "name": "healthSurveillanceReq",
        "label": "Health Surveillance Required",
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
      },
      {
        "name": "firstAidProtocol",
        "label": "First Aid (Inhalation/Skin/Eyes)",
        "controlType": "Richtexteditor",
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
      },
      {
        "name": "spillageDisposal",
        "label": "Spillage, Fire & Disposal Controls",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 800,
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
        "name": "riskBandId",
        "label": "Residual Risk Band",
        "controlType": "DropDown",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 1,
        "lookupEndpoint": "/riskmatrixbands",
        "lookupValueField": "id",
        "lookupTextField": "bandName",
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
        "name": "assessorEmpId",
        "label": "Assessed By",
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
        "name": "reviewDate",
        "label": "Review Date",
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
        "name": "coshhStatus",
        "label": "Status",
        "controlType": "Nvarchar",
        "dataType": null,
        "required": true,
        "readOnly": false,
        "maxLength": 40,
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
  "twa8HrLimit": "25",
  "stel15MinLimit": "100",
  "healthSurveillanceReq": "1",
  "coshhStatus": "Draft"
};

export const CoshhAssessmentFormDetails: React.FC = () => {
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
      .get<any>(`/coshhassessments/${id}`)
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
        savedRes = await http.put('/forms/coshhassessmentform', payload);
      } else {
        savedRes = await http.post('/forms/coshhassessmentform', payload);
      }
      showToast('CoshhAssessment saved successfully.', 'success');
      const returnedId = savedRes?.data ?? savedRes?.id ?? id;
      if (mode === 'reuse') {
        setValues(hydrateFormValues(SECTIONS, DEFAULTS, DEFAULTS, FORMULAS));
        navigate('/CoshhAssessment/CoshhAssessmentFormDetails');
      } else if (mode === 'continue' && returnedId) {
        navigate(`/CoshhAssessment/CoshhAssessmentFormDetails/${returnedId}`);
      } else {
        navigate('/CoshhAssessment/CoshhAssessmentFormList');
      }
    } catch (err: any) {
      showToast(err?.message || 'Error saving CoshhAssessment.', 'error');
    } finally {
      setSaving(false);
    }
  };

  return (
    <FormShell
      title="CoshhAssessment"
      tableName="CoshhAssessment"
      formId={1029}
      recordId={id}
      sections={SECTIONS}
      values={values}
      errors={errors}
      alignmentType={1}
      saving={saving}
      isDocumentEnabled={ true }
      onChange={handleFieldChange}
      onSave={handleSave}
      onCancel={() => navigate('/CoshhAssessment/CoshhAssessmentFormList')}
    />
  );
};

export default CoshhAssessmentFormDetails;
