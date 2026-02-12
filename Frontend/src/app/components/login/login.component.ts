import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ApiService } from '../../services/api.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule,
    ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  isSignUpMode = false;

  loginForm = this.fb.group({
    Username: ['', Validators.required],
    Password: ['', Validators.required],
  });

  signupForm = this.fb.group({
    Username: ['', Validators.required],
    Password: ['', [Validators.required, Validators.minLength(6)]],
  });

  constructor(
    private apiService: ApiService,
    private router: Router,
    private fb: FormBuilder
  ) {}

  toggleSignUpMode() {
    this.isSignUpMode = !this.isSignUpMode;

    
    this.loginForm.reset();
    this.signupForm.reset();
  }

  onLogin() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    const payload = this.loginForm.getRawValue();

    this.apiService.post<any>('Auth/login', payload).subscribe((response: any) => {
      if (response.success) {
        localStorage.setItem('username', payload.Username ?? '');
        localStorage.setItem('AscleonToken', response.data);
        this.router.navigateByUrl('patients');
      } else {
        alert('Login fail: ' + response.message);
      }
    });
  }

  onSignup() {
    if (this.signupForm.invalid) {
      this.signupForm.markAllAsTouched();
      return;
    }

    const payload = this.signupForm.getRawValue();

    this.apiService.post<any>('Auth/register', payload).subscribe((response: any) => {
      if (response.success) {
        alert(response.message);
        this.isSignUpMode = false;

        this.signupForm.reset();
        this.loginForm.reset();
      } else {
        alert('Sign Up Fail: ' + response.message);
      }
    });
  }

  get l() { return this.loginForm.controls; }
  get s() { return this.signupForm.controls; }
}
