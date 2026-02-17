import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../service/auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TokenTimerService } from '../service/token-timer.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
   loginForm: FormGroup;
   errorMessage: string = '';

  constructor(private fb: FormBuilder,
    private authService: AuthService,
    private tokenTimerService: TokenTimerService, 
    private router: Router)
    {
    this.loginForm = this.fb.group({
      usernameOrEmail: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

onSubmit() {
  if (this.loginForm.valid) {
    this.authService.login(this.loginForm.value).subscribe({
      next: (res) => {
        this.authService.saveToken(res.token);
        this.authService.saveUser(res.userDetails);
        this.tokenTimerService.startTokenTimer(); 

        const role = this.authService.getUserRole();

       if (role === 'Admin') {
  this.router.navigate(['/admin/categories']);
} else if (role === 'User') {
  this.router.navigate(['/user/categories']);
} else if (role === 'Visitor') {
  this.router.navigate(['/home']); 
} else {
  this.router.navigate(['/unauthorized']);
}

      },
      error: (err) => {
        console.error('Login failed', err);
      }
    });
  }
}


}
