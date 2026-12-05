import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './auth.component.html',
  styleUrl: './auth.component.css'
})
export class AuthComponent implements OnInit {
  isRegister = false;
  name = '';
  email = '';
  password = '';
  errorMessage = '';
  submitting = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private auth: AuthService
  ) {}

  ngOnInit(): void {
    this.isRegister = this.route.snapshot.data['register'] === true;
  }

  submit(): void {
    if (this.submitting) return;
    this.submitting = true;
    this.errorMessage = '';

    const request = this.isRegister
      ? this.auth.register(this.name.trim(), this.email.trim(), this.password)
      : this.auth.login(this.email.trim(), this.password);

    request.subscribe({
      next: () => void this.router.navigate(['/todos']),
      error: error => {
        this.errorMessage = error.error || 'Unable to authenticate. Please try again.';
        this.submitting = false;
      },
      complete: () => this.submitting = false
    });
  }
}
