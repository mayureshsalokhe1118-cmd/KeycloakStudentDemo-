# Keycloak Student Portal Demo (.NET 10)

A small ASP.NET Core Razor Pages app demonstrating Keycloak OpenID Connect sign-in, sign-out, a protected student dashboard, and the claims available to the signed-in user.

## Prerequisites

- .NET 10 SDK
- A running Keycloak server reachable at `http://localhost:8080` (or update `Keycloak:Authority`)
- A Keycloak realm and confidential OIDC client configured as below

## Keycloak setup

In the Keycloak Admin Console:

1. Create a realm named `CentralizedIdentity`.
2. In that realm, create a client with client ID `KeycloakDemo` and client type **OpenID Connect**.
3. Enable **Client authentication** (the client must be confidential) and leave Standard flow enabled. Save.
4. In the client settings, set:
   - **Valid redirect URIs:** `http://localhost:5198/signin-oidc`
   - **Valid post logout redirect URIs:** `http://localhost:5198/signout-callback-oidc`
   - **Web origins:** `http://localhost:5198`
5. Open the client **Credentials** tab and generate/rotate its secret. Copy the new secret for the local setup below.
6. In **Users**, create a test user, set a password under **Credentials**, and turn off **Temporary** to avoid a password update prompt.

If your Keycloak version uses different client settings labels, the essential callback paths are `/signin-oidc` and `/signout-callback-oidc`.

> **Secret incident:** A previous screenshot exposed the old client secret. Treat it as compromised and rotate it in Keycloak. Do not use or paste that old value into this demo.

## Set the secret safely

From this project directory, store the replacement secret with .NET User Secrets (kept outside the project files):

```powershell
dotnet user-secrets init
dotnet user-secrets set "Keycloak:ClientSecret" "PASTE_THE_NEW_KEYCLOAK_SECRET_HERE"
```

Alternatively, set an environment variable for the current PowerShell window:

```powershell
$env:Keycloak__ClientSecret = "PASTE_THE_NEW_KEYCLOAK_SECRET_HERE"
```

Never commit the real secret to `appsettings.json` or source control. The app intentionally stops at startup if no secret is configured.

## Run the demo

Open PowerShell in the directory containing `KeycloakStudentDemo.csproj`, then run:

```powershell
dotnet restore
dotnet run
```

Open <http://localhost:5198>. Choose **Continue with Keycloak**, sign in with the test user, and you will return to `/Student`. The dashboard shows the profile fields and claim/value pairs provided by Keycloak. Use **Sign out** to clear the app cookie and end the Keycloak session.

## Configuration

The starter defaults are in `appsettings.json`:

```json
{
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/CentralizedIdentity",
    "ClientId": "KeycloakDemo"
  }
}
```

`Authority` must be the realm issuer URL, not the admin console URL. For a different Keycloak host, use the exact externally reachable issuer URL. The callback URL comes from the local app address configured in `Properties/launchSettings.json`.

For deployment, use HTTPS for the app and Keycloak, configure exact HTTPS callback URLs, and supply secrets through your hosting platform's secret store. This demo's HTTP URLs and relaxed metadata setting apply only to local development.

## What is included

- Cookie session plus OIDC authorization-code flow with PKCE
- `/login` and POST `/logout` endpoints
- Protected Razor Page at `/Student`
- Display of name, email, username, subject, and all user claims
- Local launch profile at `http://localhost:5198`
