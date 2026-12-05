import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Category, TodoItem, User } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly baseUrl = 'http://localhost:5062/api';

  constructor(private http: HttpClient) {}

  currentUser(): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/users`);
  }

  deleteUser(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/users/${id}`);
  }

  categories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.baseUrl}/categories`);
  }

  createCategory(body: { name: string }): Observable<Category> {
    return this.http.post<Category>(`${this.baseUrl}/categories`, body);
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/categories/${id}`);
  }

  todos(): Observable<TodoItem[]> {
    return this.http.get<TodoItem[]>(`${this.baseUrl}/todo-items`);
  }

  createTodo(body: {
    title: string;
    description?: string;
    priority: string;
    dueDate?: string;
    categoryId: number;
  }): Observable<TodoItem> {
    return this.http.post<TodoItem>(`${this.baseUrl}/todo-items`, body);
  }

  updateTodo(id: number, body: {
    title: string;
    description?: string;
    isCompleted: boolean;
    priority: string;
    dueDate?: string;
    categoryId: number;
  }): Observable<TodoItem> {
    return this.http.put<TodoItem>(`${this.baseUrl}/todo-items/${id}`, body);
  }

  deleteTodo(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/todo-items/${id}`);
  }
}
