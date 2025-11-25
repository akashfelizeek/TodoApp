import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Todo } from '../models/todo.model';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class TodoService {

    private baseUrl = 'https://localhost:7049/api/todo'; // <-- Change according to your backend

    constructor(private http: HttpClient) { }

    // ---------- CRUD METHODS USING BACKEND ----------

    getTodos(): Observable<Todo[]> {
        return this.http.get<Todo[]>(this.baseUrl);
    }

    getTodo(id: number): Observable<Todo> {
        return this.http.get<Todo>(`${this.baseUrl}/${id}`);
    }

    addTodo(payload: Partial<Todo>): Observable<Todo> {
        return this.http.post<Todo>(this.baseUrl, payload);
    }

    updateTodo(id: number, payload: Partial<Todo>): Observable<Todo> {
        return this.http.put<Todo>(`${this.baseUrl}/${id}`, payload);
    }

    deleteTodo(id: number): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}
