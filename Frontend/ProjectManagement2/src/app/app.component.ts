import { Component } from '@angular/core';
import { BoardsComponent } from './components/boards/boards.component';

@Component({
  selector: 'app-root',
  imports: [BoardsComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class App {}
