export interface FormulaRule {
  targetField: string;
  expression: string;
}

const MATH_HELPERS = {
  ROUND: (val: number, digits = 0) => {
    const f = Math.pow(10, Number(digits) || 0);
    return Math.round((Number(val) + Number.EPSILON) * f) / f;
  },
  ABS: Math.abs,
  FLOOR: Math.floor,
  CEIL: Math.ceil,
  CEILING: Math.ceil,
  MIN: Math.min,
  MAX: Math.max,
  SQRT: Math.sqrt,
  POW: Math.pow,
  POWER: Math.pow
};

/**
 * Evaluates arithmetic & math-function formulas referencing fields in `values`.
 * Supports `[FieldName]`, bare `FieldName` tokens, and `ROUND`, `ABS`, `MIN`, `MAX`, `FLOOR`, `CEIL`, `SQRT`, `POW`.
 */
export function evaluateFormulaExpression(expression: string, values: Record<string, any>): any {
  if (!expression) return '';
  try {
    let expr = expression.trim();
    const resolveNum = (rawKey: string) => {
      const k = Object.keys(values).find((vk) => vk.toLowerCase() === rawKey.trim().toLowerCase());
      const v = k ? values[k] : 0;
      if (v === null || v === undefined || v === '') return 0;
      const num = Number(v);
      return Number.isFinite(num) ? num : 0;
    };

    // Replace [FieldName] tokens first
    expr = expr.replace(/\[([^\]]+)\]/g, (_, key: string) => String(resolveNum(key)));

    // Normalize SQL/Excel function names -> SAFE helper keys and keep track of function identifiers
    const reserved = new Set(Object.keys(MATH_HELPERS).map((k) => k.toUpperCase()));

    // Replace bare identifier tokens not followed by '('
    expr = expr.replace(/\b([A-Za-z_][A-Za-z0-9_]*)\b(?!\s*\()/g, (ident) => {
      if (reserved.has(ident.toUpperCase())) return ident.toUpperCase();
      return String(resolveNum(ident));
    });

    // Uppercase supported function calls so ROUND / round both resolve
    expr = expr.replace(/\b([A-Za-z_][A-Za-z0-9_]*)\s*\(/g, (full, fnName: string) => {
      const up = fnName.toUpperCase();
      return reserved.has(up) ? `${up}(` : full;
    });

    // After substituting all identifiers, allow only digits, math operators, parens, commas, dots, spaces, and known helper names
    const stripped = expr.replace(/\b(ROUND|ABS|FLOOR|CEILING|CEIL|MIN|MAX|SQRT|POWER|POW)\b/g, '');
    if (/^[0-9+\-*/().,\s]+$/.test(stripped)) {
      const argNames = Object.keys(MATH_HELPERS);
      const argVals = Object.values(MATH_HELPERS);
      const fn = new Function(...argNames, `return (${expr});`);
      const res = fn(...argVals);
      return typeof res === 'number' && Number.isFinite(res) ? Number(res.toFixed(4)) : 0;
    }
    return '';
  } catch {
    return '';
  }
}

export function applyFormulas(rules: FormulaRule[], values: Record<string, any>): Record<string, any> {
  if (!rules || !rules.length) return values;
  const next = { ...values };
  for (const rule of rules) {
    next[rule.targetField] = evaluateFormulaExpression(rule.expression, next);
  }
  return next;
}
