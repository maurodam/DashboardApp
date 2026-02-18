import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { Elements, ElementCoordinate, SaveCoordinateRequest } from '../models/models';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DraggableElementService {

  private apiUrl = environment.baseApiUrl;

  constructor(private http: HttpClient) { }

  saveCoordinates(coordinates: SaveCoordinateRequest): Observable<ElementCoordinate> {
    return this.http.post<ElementCoordinate>(`${this.apiUrl}/api/SaveCoordinate`, coordinates)
      .pipe(
        map((response: ElementCoordinate) => response),
        catchError(error => {
          console.error('Errore durante il salvataggio delle coordinate:', error);
          throw error;
        })
      );
  }

  getCoordinatesById(elementId: number): Observable<ElementCoordinate> {
    return this.http.get<ElementCoordinate>(`${this.apiUrl}/api/GetCoordinate?elementId=${elementId}`)
      .pipe(
        map((response: ElementCoordinate) => response),
        catchError(error => {
          console.error('Errore durante il recupero delle coordinate:', error);
          throw error;
        })
      );
  }

  getElements(): Observable<Elements[]> {
    return this.http.get<Elements[]>(`${this.apiUrl}/api/GetElements`)
      .pipe(
        map((response: Elements[]) => response),
        catchError(error => {
          console.error('Errore durante il recupero degli elementi:', error);
          throw error;
        })
      );
  }
}
