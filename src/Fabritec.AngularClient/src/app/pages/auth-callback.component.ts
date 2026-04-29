import { Component, OnInit, inject } from '@angular/core';
import { Router } from '@angular/router';
import { OidcSecurityService } from 'angular-auth-oidc-client';

@Component({
  selector: 'app-auth-callback',
  template: `
    <section class="panel stack">
      <h1>Completing login</h1>
      <p>Processing the authorization code and PKCE response.</p>
    </section>
  `,
})
export class authCallbackComponent implements OnInit {
  private readonly oidcSecurityService = inject(OidcSecurityService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    this.oidcSecurityService.checkAuth().subscribe(({ isAuthenticated }) => {
      void this.router.navigateByUrl(isAuthenticated ? '/dashboard' : '/');
    });
  }
}
