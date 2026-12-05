export interface Customer {
  id: number;
  name: string;
  customerCode: string;
  enabled: boolean;
  updated: string;
  updatedBy: string;
}

export interface CustomerRequest {
  name: string;
  customerCode: string;
}
