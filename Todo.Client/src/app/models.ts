export interface User {
  id: number;
  name: string;
  email: string;
  createdAt: string;
}

export interface Category {
  id: number;
  name: string;
}

export type Priority = 'Low' | 'Medium' | 'High';

export interface TodoItem {
  id: number;
  title: string;
  description?: string;
  isCompleted: boolean;
  priority: Priority;
  dueDate?: string;
  createdAt: string;
  userId: number;
  userName: string;
  categoryId: number;
  categoryName: string;
}
