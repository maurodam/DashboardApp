export interface Elements {
  id: number;
  name: string;
}

export interface ElementCoordinate {
  id: number;
  name: string;
  elementId: number;
  x: number;
  y: number;
}

export interface SaveCoordinateRequest {
  elementId: number;
  name: string | null;
  x: number;
  y: number;
}
