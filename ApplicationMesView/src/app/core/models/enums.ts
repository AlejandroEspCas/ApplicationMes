export const UNIT_OF_MEASURE_OPTIONS = ['EA', 'KG', 'M'] as const;
export type UnitOfMeasure = (typeof UNIT_OF_MEASURE_OPTIONS)[number];

export const OPERATION_OPTIONS = ['Assembly', 'Test', 'Packing'] as const;
export type Operation = (typeof OPERATION_OPTIONS)[number];

export const WIP_STATUS_OPTIONS = ['In Process', 'On Hold', 'Completed'] as const;
export type WipStatus = (typeof WIP_STATUS_OPTIONS)[number];
