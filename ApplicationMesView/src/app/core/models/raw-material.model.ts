import { UnitOfMeasure } from './enums';

export interface RawMaterial {
  id: number;
  partNumber: string;
  description: string;
  onHandQty: number;
  unitOfMeasure: UnitOfMeasure;
  enabled: boolean;
  updated: string;
  updatedBy: string;
}

export interface RawMaterialRequest {
  partNumber: string;
  description: string;
  onHandQty: number;
  unitOfMeasure: UnitOfMeasure;
}
