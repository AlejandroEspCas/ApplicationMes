import { Operation, WipStatus } from './enums';

export interface Wip {
  id: number;
  serialNumber: string;
  workOrder: string;
  customerId: number;
  customerName: string;
  partNumber: string;
  operation: Operation;
  status: WipStatus;
  enabled: boolean;
  updated: string;
  updatedBy: string;
}

export interface WipRequest {
  serialNumber: string;
  workOrder: string;
  customerId: number;
  partNumber: string;
  operation: Operation;
  status: WipStatus;
}
