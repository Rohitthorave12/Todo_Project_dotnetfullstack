import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../api.service';
import { Category, Priority, TodoItem } from '../../models';

@Component({
  selector: 'app-todos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './todos.component.html',
  styleUrl: './todos.component.css'
})
export class TodosComponent implements OnInit {
  todos: TodoItem[] = [];
  categories: Category[] = [];
  title = '';
  description = '';
  priority: Priority = 'Medium';
  dueDate = '';
  categoryId: number | null = null;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.todos().subscribe(todos => this.todos = todos);
    this.api.categories().subscribe(categories => this.categories = categories);
  }

  create(): void {
    if (!this.title.trim() || this.categoryId === null) return;
    this.api.createTodo({
      title: this.title.trim(),
      description: this.description.trim() || undefined,
      priority: this.priority,
      dueDate: this.dueDate || undefined,
      categoryId: this.categoryId
    }).subscribe({
      next: () => {
        this.title = '';
        this.description = '';
        this.priority = 'Medium';
        this.dueDate = '';
        this.load();
      }
    });
  }

  toggle(todo: TodoItem): void {
    this.api.updateTodo(todo.id, {
      title: todo.title,
      description: todo.description,
      isCompleted: !todo.isCompleted,
      priority: todo.priority,
      dueDate: todo.dueDate,
      categoryId: todo.categoryId
    }).subscribe(() => this.load());
  }

  remove(id: number): void {
    if (confirm('Delete this task?')) {
      this.api.deleteTodo(id).subscribe(() => this.load());
    }
  }
}
