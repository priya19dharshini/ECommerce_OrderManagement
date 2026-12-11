
import { Component, Output, EventEmitter, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TokenService } from '../../../services/token.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {

  @Output() menuSelected = new EventEmitter<string>();

  private tokenService = inject(TokenService);
  private router = inject(Router);

  isAdmin = this.tokenService.isAdmin();
  isCustomer = this.tokenService.isCustomer();

  selectMenu(menu: string): void {
    this.menuSelected.emit(menu);
  }

  logout(): void {
    this.tokenService.removeToken();
    this.router.navigate(['/login']);
  }
}
