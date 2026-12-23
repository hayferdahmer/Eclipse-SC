export interface AppInfo {
  productName: string;
  version: string;
}

export function connectionLabel(connected: boolean): string {
  return connected ? "Native core connected" : "Preview mode";
}
