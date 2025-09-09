import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  template: `<h1>Bienvenido {{username}}</h1><button (click)='logout()'>Logout</button>`
})
export class DashboardComponent {
  username = '';

  constructor(private auth: AuthService, private router: Router) {
    this.auth.me().subscribe(res => this.username = res.username);
  }

  logout() {
    this.auth.logout().subscribe(() => this.router.navigate(['/login']));
  }
}