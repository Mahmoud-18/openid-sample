import { AsyncPipe, JsonPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { OidcSecurityService } from 'angular-auth-oidc-client';

@Component({
  selector: 'app-profile',
  imports: [AsyncPipe, JsonPipe],
  template: `
    <section class="panel stack">
      <h1>Profile and claims</h1>
      <p>These values come from the ID token/UserInfo flow handled by the Angular OIDC library.</p>
      <pre>{{ userData$ | async | json }}</pre>
    </section>
  `,
})
export class profileComponent {
  private readonly oidcSecurityService = inject(OidcSecurityService);
  readonly userData$ = this.oidcSecurityService.userData$;
}
