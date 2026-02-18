import { Component, HostListener, OnInit } from '@angular/core';
import { Elements, SaveCoordinateRequest } from '../../models/models';
import { DraggableElementService } from '../../services/draggable-element.service';

@Component({
  selector: 'app-draggable-element',
  templateUrl: './draggable-element.component.html',
  styleUrls: ['./draggable-element.component.css'],
})

export class DraggableElementComponent implements OnInit {

  private isDragging = false;
  private draggedElement: HTMLElement | null = null;
  public loading = true;

  public elements: Elements[] = [];

  constructor(private draggableElementService: DraggableElementService) { }

  ngOnInit(): void {
    this.getElements();
  }

  @HostListener('document:mousemove', ['$event'])
  onDrag(event: MouseEvent): void {
    if (this.isDragging && this.draggedElement) {
      this.draggedElement.style.top = event.clientY + 'px';
      this.draggedElement.style.left = event.clientX + 'px';
    }
  }

  @HostListener('document:mouseup', ['$event'])
  onDragEnd(_event?: MouseEvent): void {
    if (this.isDragging && this.draggedElement) {
      this.isDragging = false;

      const topValue = this.draggedElement.style.top;
      const leftValue = this.draggedElement.style.left;

      const topNumeric = parseInt(topValue, 10);
      const leftNumeric = parseInt(leftValue, 10);

      const coordinates: SaveCoordinateRequest = {
        elementId: Number(this.draggedElement.id),
        name: this.draggedElement.getAttribute('name'),
        x: leftNumeric,
        y: topNumeric,
      };

      this.saveCoordinates(coordinates);

      this.draggedElement = null;
    }
  }

  onDragStart(event: MouseEvent): void {
    this.isDragging = true;
    this.draggedElement = event.target as HTMLElement;
  }

  private saveCoordinates(coordinates: SaveCoordinateRequest): void {
    this.draggableElementService.saveCoordinates(coordinates)
      .subscribe({
        error: (error) => {
          console.log('Errore saveCoordinates:', error);
        }
      });
  }

  private getCoordinatesById(elementId: number): void {
    this.draggableElementService.getCoordinatesById(elementId)
      .subscribe({
        next: (element) => {
          if (element) {
            const elementToPosition = document.getElementById(element.elementId.toString()) as HTMLElement;

            if (elementToPosition) {
              elementToPosition.style.top = `${element.y}px`;
              elementToPosition.style.left = `${element.x}px`;
            }
          }
        },
        error: (error) => {
          console.log('Errore getCoordinatesByName:', error);
        }
      });
  }

  private getElements(): void {
    this.draggableElementService.getElements()
      .subscribe({
        next: (elements) => {
          this.elements = elements;

          elements.forEach((element: Elements) => {
            this.getCoordinatesById(element.id);
          });

          this.loading = false;
        },
        error: (error) => {
          console.log('Errore getElements:', error);
        }
      });
  }
}
