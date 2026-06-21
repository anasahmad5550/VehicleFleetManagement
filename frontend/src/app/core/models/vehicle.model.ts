import { FuelType, VehicleStatus, VehicleType } from './enums';

export interface Vehicle {
  id: string;
  make: string;
  model: string;
  year: number;
  vehicleType: VehicleType;
  color: string;
  vin: string;
  mileage: number;
  fuelType: FuelType;
  status: VehicleStatus;
  price: number;
}

export type VehiclePayload = Omit<Vehicle, 'id'>;

export interface VehicleQuery {
  search?: string;
  sortBy?: string;
  sortDir?: 'asc' | 'desc';
  page: number;
  pageSize: number;
}
