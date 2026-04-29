# Fabritec SSO Trial

Proof-of-concept OpenID Connect SSO solution for Fabritec using ASP.NET Core Identity, OpenIddict, one MVC client, one Angular client, and one protected API.

## Architecture

```text
Browser/User
  |
  | login/register/logout
  v
Fabritec.AuthServer  https://localhost:7000
  ASP.NET Core MVC
  ASP.NET Core Identity
  OpenIddict Authorization Server
  Identity + OpenIddict database
  /.well-known/openid-configuration
  /connect/authorize
  /connect/token
  /connect/userinfo
  /connect/logout
  |
  | issues ID/access/refresh tokens
  v
+------------------------+--------------------------+----------------------+
| Fabritec.MvcClient     | Fabritec.AngularClient   | Fabritec.Api         |
| https://localhost:7001 | http://localhost:4200    | https://localhost:7002 |
| confidential client    | public SPA client        | resource server      |
| code + PKCE + cookie   | code + PKCE              | validates tokens     |
+------------------------+--------------------------+----------------------+
```

## Projects

```text
src/Fabritec.AuthServer      Central Identity Provider / Authorization Server
src/Fabritec.MvcClient       Confidential ASP.NET Core MVC OIDC client
src/Fabritec.AngularClient   Public Angular OIDC client
src/Fabritec.Api             Protected API resource server
```

## Test User

```text
Email:    admin@fabritec.local
Password: P@ssw0rd123!
Name:     Mahmoud Hanafy
Role:     Admin
```

## Database

The Auth Server uses EF Core with a provider switch in `src/Fabritec.AuthServer/appsettings.json`.

```json
{
  "DatabaseProvider": "SqlServer"
}
```

Supported values:

```text
SqlServer
PostgreSql
```

Default SQL Server connection:

```text
Server=(localdb)\MSSQLLocalDB;Database=FabritecSsoTrial;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

PostgreSQL connection:

```text
Host=localhost;Port=5432;Database=fabritec_sso_trial;Username=postgres;Password=postgres
```

For this trial, startup creates the schema with `EnsureCreatedAsync` when no migrations exist. Add real EF migrations before production.

## OIDC Clients

### MVC

```text
client_id: fabritec-mvc-client
type: confidential
secret: local-dev-secret
redirect_uri: https://localhost:7001/signin-oidc
post_logout_redirect_uri: https://localhost:7001/signout-callback-oidc
scopes: openid profile email offline_access fabritec_api
```

### Angular

```text
client_id: fabritec-angular-client
type: public
redirect_uri: http://localhost:4200/auth/callback
post_logout_redirect_uri: http://localhost:4200/
silent_refresh_redirect_uri: http://localhost:4200/silent-refresh.html
scopes: openid profile email fabritec_api
```

### Swagger

```text
client_id: fabritec-swagger
type: public
redirect_uri: https://localhost:7002/swagger/oauth2-redirect.html
scopes: openid profile email fabritec_api
```

## Run

Trust the ASP.NET Core development certificate if needed:

```powershell
dotnet dev-certs https --trust
```

Restore/build:

```powershell
dotnet restore --configfile NuGet.Config
dotnet build Fabritec.SsoTrial.sln -m:1
```

Install Angular packages:

```powershell
cd src/Fabritec.AngularClient
npm install
```

Start each app in a separate terminal:

```powershell
dotnet run --project src/Fabritec.AuthServer --launch-profile https
dotnet run --project src/Fabritec.MvcClient --launch-profile https
dotnet run --project src/Fabritec.Api --launch-profile https
```

```powershell
cd src/Fabritec.AngularClient
npm start
```

Open:

```text
Auth Server:    https://localhost:7000
MVC Client:     https://localhost:7001
API Swagger:    https://localhost:7002/swagger
Angular Client: http://localhost:4200
Discovery:      https://localhost:7000/.well-known/openid-configuration
```

## SSO Test

1. Start Auth Server, MVC Client, API, and Angular Client.
2. Open `https://localhost:7001/Home/Secure`.
3. MVC redirects to `https://localhost:7000`.
4. Login with the seeded user.
5. MVC returns authenticated.
6. Open `http://localhost:4200/dashboard`.
7. Angular redirects to the Auth Server.
8. Because the Auth Server session cookie exists, Angular returns authenticated without another password prompt.
9. Open `http://localhost:4200/profile` to inspect claims.
10. Open `http://localhost:4200/api-test` and call `/api/me`.

## Logout Modes

### Mode A: Local Logout

Use MVC `Local logout`. This clears only the MVC cookie. The Auth Server session remains, so opening Angular or logging into MVC again can complete without a password prompt.

### Mode B: Federated Logout

Use MVC `Federated logout` or Angular `Logout`. The client redirects to `/connect/logout`, the Auth Server clears its Identity cookie, then performs trial front-channel logout:

```text
MVC local cookie is cleared by https://localhost:7001/Auth/FrontChannelLogout in an iframe.
Angular local OIDC storage is cleared by http://localhost:4200/front-channel-logout.html as the final top-level redirect.
```

After this, both clients should require login again.

## Security Notes Included in the Trial

```text
PKCE required for interactive clients
Exact redirect URIs
Secure HttpOnly cookies for ASP.NET Core apps
SameSite=Lax cookies
15 minute access tokens
7 day refresh tokens for MVC
Account lockout enabled
CORS restricted to http://localhost:4200
OpenIddict claim destinations explicitly configured
Development signing/encryption certificates only
Access token encryption disabled so the separate API can validate JWTs from discovery
MVC SaveTokens enabled only for inspection
```

## Simplified for the Trial

```text
No tenant logic
No external login
No Azure Entra
No Keycloak
No MFA
No production key/certificate rotation
No distributed session/cache
No BFF pattern yet
Forgot password is stubbed
Startup schema creation is used when migrations are absent
```

## Production Changes

Before using this pattern for real Fabritec production:

```text
Use real signing/encryption certificates or managed keys
Keep access token encryption enabled or deliberately choose JWT validation architecture
Store secrets in Key Vault or another secret manager
Use HTTPS everywhere; remove HTTP redirect URIs
Move browser-heavy apps toward BFF where possible
Enable MFA and email confirmation
Implement real password reset email
Add tenants, subscriptions, tenant membership, and authorization policies
Add refresh token rotation/revocation cleanup
Add audit logging, monitoring, and alerting
Harden CORS, CSP, reverse proxy headers, cookie domains, and rate limits
Create real EF migrations and a deployment pipeline
```

## Troubleshooting

### invalid_redirect_uri

The redirect must exactly match a seeded URI. Check the client id and redirect URI:

```text
MVC:     https://localhost:7001/signin-oidc
Angular: http://localhost:4200/auth/callback
Swagger: https://localhost:7002/swagger/oauth2-redirect.html
```

If you change ports, update both the app configuration and `OpenIddictSeeder`.

### HTTPS certificate issues

Run:

```powershell
dotnet dev-certs https --trust
```

Restart browsers after trusting the certificate.

### SQL Server LocalDB startup fails

The default provider is SQL Server LocalDB. Install SQL Server Express LocalDB or switch to PostgreSQL:

```json
{
  "DatabaseProvider": "PostgreSql"
}
```

Then update `DefaultConnectionPostgreSql` for your local PostgreSQL instance.

### CORS issue from Angular

Make sure the API and Auth Server allow `http://localhost:4200`, and that Angular is actually running on port `4200`.

### User logs in but claims are missing

Check `AuthorizationController.GetDestinations`. OpenIddict only emits claims that are assigned token destinations.

### Angular callback not working

Confirm the route exists:

```text
http://localhost:4200/auth/callback
```

Confirm the seeded redirect URI has the same scheme, host, port, and path.

### Token validation fails in API

Make sure the Auth Server is running at `https://localhost:7000`, discovery works, and the access token contains audience/resource `fabritec_api`.

### Logout does not clear SSO session

Local MVC logout clears only the MVC cookie. Use federated logout to clear the Auth Server cookie.

### Correlation failed in MVC client

This usually means callback cookies were blocked or the app URL changed mid-flow. Use HTTPS for MVC, keep the exact `https://localhost:7001/signin-oidc` callback, and clear browser cookies for localhost before retrying.
