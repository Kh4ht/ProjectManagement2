import { Component, signal } from '@angular/core';

@Component({
    selector: 'app-root',
    imports: [],
    templateUrl: './app.component.html',
    styleUrl: './app.component.css'
})
export class App {
    title: string = 'ProjectManagement2';

    students = [
        { id: 1, name: 'Khaled', mark: 97 },
        { id: 2, name: 'Ahmad', mark: 41 },
        { id: 3, name: 'Mohammad', mark: 63 },
        { id: 4, name: 'Salem', mark: 32 },
        { id: 5, name: 'Hassan', mark: 55 },
    ];
}
