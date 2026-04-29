import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  template: `
    <section class="panel stack">
      <h1>Protected dashboard</h1>
      <p>You are authenticated through the central Auth Server session.</p>
      <div class="toolbar">
        <a class="button" routerLink="/profile">View profile claims</a>
        <a class="button secondary" routerLink="/api-test">Call protected API</a>
      </div>
    </section>
  `,
})
export class dashboardComponent {}
