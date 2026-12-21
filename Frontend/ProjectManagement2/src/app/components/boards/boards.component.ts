import { Component } from '@angular/core';

@Component({
  selector: 'app-boards',
  imports: [],
  templateUrl: './boards.component.html',
  styleUrl: './boards.component.css',
})
export class BoardsComponent {
  boards: Board[] = [
    { id: 1, name: 'Board 1', description: 'Description for Board 1', createdAt: new Date() },
    { id: 2, name: 'Board 2', description: null, createdAt: new Date() },
    { id: 3, name: 'Board 3', description: 'Description for Board 3', createdAt: new Date() },
    { id: 4, name: 'Board 4', description: 'Description for Board 4', createdAt: new Date() },
    { id: 5, name: 'Board 5', description: 'Description for Board 5', createdAt: new Date() },
    { id: 6, name: 'Board 6', description: 'Description for Board 6', createdAt: new Date() },
    { id: 7, name: 'Board 7', description: 'Description for Board 7', createdAt: new Date() },
    { id: 8, name: 'Board 8', description: 'Description for Board 8', createdAt: new Date() },
    { id: 9, name: 'Board 9', description: 'Description for Board 9', createdAt: new Date() },
    { id: 10, name: 'Board 10', description: 'Description for Board 10', createdAt: new Date() },
  ];
}

interface Board {
  id: number;
  name: string;
  description?: string | null;
  createdAt: Date;
}
