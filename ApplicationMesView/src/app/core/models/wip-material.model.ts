import { UnitOfMeasure } from './enums';

export interface WipMaterial {
  id: number;
  wipId: number;
  rawMaterialId: number;
  partNumber: string;
  description: string;
  quantityUsed: number;
  unitOfMeasure: UnitOfMeasure;
  onHandQty: number;
}

export interface AssignMaterialRequest {
  rawMaterialId: number;
  quantityUsed: number;
}
