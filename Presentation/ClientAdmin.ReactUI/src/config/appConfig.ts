export interface AppConfig {
  apiBaseUrl: string;
  projectName: string;
  projectLogo: string;
  alignmentType: number;
  twoFactorType: number;
  isMultilingual: boolean;
  databaseName: string;
}

const defaultConfig: AppConfig = {
  apiBaseUrl: (import.meta as any).env?.VITE_API_BASE_URL || 'https://localhost:7292',
  projectName: (import.meta as any).env?.VITE_PROJECT_NAME || 'Application',
  projectLogo: (import.meta as any).env?.VITE_PROJECT_LOGO || 'default.png',
  alignmentType: Number((import.meta as any).env?.VITE_ALIGNMENT_TYPE || 1),
  twoFactorType: Number((import.meta as any).env?.VITE_TWO_FACTOR_TYPE || 2),
  isMultilingual: String((import.meta as any).env?.VITE_IS_MULTILINGUAL || 'false') === 'true',
  databaseName: ''
};

let currentConfig: AppConfig = { ...defaultConfig };

export async function loadAppConfig(): Promise<AppConfig> {
  const envApiUrl = String((import.meta as any).env?.VITE_API_BASE_URL || '').trim().replace(/\/+$/, '');
  const isProd = !Boolean((import.meta as any).env?.DEV);
  try {
    const res = await fetch('/app-config.json?t=' + Date.now(), { cache: 'no-store' });
    if (res.ok) {
      const json = await res.json();
      const fileApiUrl = String(json.apiBaseUrl || '').trim().replace(/\/+$/, '');
      const chosenApiUrl =
        isProd && envApiUrl && !envApiUrl.includes('localhost')
          ? envApiUrl
          : fileApiUrl && !(isProd && fileApiUrl.includes('localhost') && envApiUrl)
          ? fileApiUrl
          : defaultConfig.apiBaseUrl.replace(/\/+$/, '');
      currentConfig = {
        ...defaultConfig,
        ...json,
        apiBaseUrl: chosenApiUrl
      };
    }
  } catch {
    // Keep env defaults if app-config.json is unreachable
  }
  return currentConfig;
}

export function getAppConfig(): AppConfig {
  return currentConfig;
}
