import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../api.service';
import { Category } from '../../models';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './categories.component.html',
  styleUrl: './categories.component.css'
})
export class CategoriesComponent implements OnInit {
  categories: Category[] = [];
  name = '';

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.categories().subscribe(categories => this.categories = categories);
  }

  create(): void {
    if (!this.name.trim()) return;
    this.api.createCategory({ name: this.name.trim() }).subscribe({
      next: () => {
        this.name = '';
        this.load();
      }
    });
  }

  remove(id: number): void {
    if (confirm('Delete this category?')) {
      this.api.deleteCategory(id).subscribe(() => this.load());
    }
  }
}
