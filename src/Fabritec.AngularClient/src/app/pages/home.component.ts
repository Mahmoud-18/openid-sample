import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { OidcSecurityService } from 'angular-auth-oidc-client';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  template: `
    <section class="panel stack">
      <h1>Fabritec Angular Client</h1>
      <p>Public browser client using Authorization Code + PKCE against the central Fabritec Auth Server.</p>
      <div class="toolbar">
        <button type="button" (click)="login()">Login with Fabritec Auth</button>
        <a class="button secondary" routerLink="/dashboard">Open protected route</a>
      </div>
    </section>
  `,
})
export class homeComponent {
  private readonly oidcSecurityService = inject(OidcSecurityService);

  login(): void {
    this.oidcSecurityService.authorize();
  }
}
