// Enum string values mirror the backend (serialized as strings).

export const VEHICLE_TYPES = ['Sedan', 'SUV', 'Truck', 'Coupe', 'Van'] as const;
export type VehicleType = (typeof VEHICLE_TYPES)[number];

export const FUEL_TYPES = ['Petrol', 'Diesel', 'Electric', 'Hybrid'] as const;
export type FuelType = (typeof FUEL_TYPES)[number];

export const VEHICLE_STATUSES = ['Available', 'Sold', 'Maintenance'] as const;
export type VehicleStatus = (typeof VEHICLE_STATUSES)[number];

export function statusClass(status: VehicleStatus): string {
  switch (status) {
    case 'Available': return 'status-available';
    case 'Sold': return 'status-sold';
    case 'Maintenance': return 'status-maintenance';
  }
}
