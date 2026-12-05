import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../api.service';
import { User } from '../../models';

@Component({
  selector: 'app-users',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './users.component.html',
  styleUrl: './users.component.css'
})
export class UsersComponent implements OnInit {
  user: User | null = null;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.currentUser().subscribe(user => this.user = user);
  }
}
