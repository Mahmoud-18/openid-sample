import { AsyncPipe, JsonPipe } from '@angular/common';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { OidcSecurityService } from 'angular-auth-oidc-client';
import { Observable, catchError, of, switchMap } from 'rxjs';

@Component({
  selector: 'app-api-test',
  imports: [AsyncPipe, JsonPipe],
  template: `
    <section class="panel stack">
      <h1>Protected API test</h1>
      <p>Calls <code>GET https://localhost:7002/api/me</code> with the Angular access token.</p>
      <button type="button" (click)="callApi()">Call /api/me</button>
      <pre>{{ result$ | async | json }}</pre>
    </section>
  `,
})
export class apiTestComponent {
  private readonly http = inject(HttpClient);
  private readonly oidcSecurityService = inject(OidcSecurityService);

  result$: Observable<unknown> = of({ status: 'Not called yet' });

  callApi(): void {
    this.result$ = this.oidcSecurityService.getAccessToken().pipe(
      switchMap((token) =>
        this.http.get('https://localhost:7002/api/me', {
          headers: new HttpHeaders({
            Authorization: `Bearer ${token}`,
          }),
        }),
      ),
      catchError((error) => of({
        status: 'API call failed',
        message: error.message,
        detail: error.error,
      })),
    );
  }
}
