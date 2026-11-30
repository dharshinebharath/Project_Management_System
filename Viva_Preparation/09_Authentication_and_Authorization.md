# Authentication and authorization

| Step | Actual implementation |
|---|---|
| Enter credentials | LoginScreen in App.jsx stores email and password in controlled inputs. submit prevents browser navigation and calls api('/auth/login'). |
| Receive and validate | POST /api/auth/login binds LoginDto. AuthController.Login finds the active account by email and uses BCrypt.Verify against PasswordHash. An invalid or inactive account gets 401. |
| Issue JWT | JwtService.Create signs with HMAC SHA-256 using configured Jwt:Key. Claims identify ID, name, email and role. Issuer/audience come from configuration and expiration is eight hours from UTC issue time. |
| Return and store | LoginResult contains token, ID, full name, email and string role. App saves the session in localStorage; readSession restores it and migrates the former storage key. |
| Send subsequent requests | api.js and downloadFile send Authorization: Bearer <token> when provided a token. |
| Verify | Program registers JwtBearer. The handler checks issuer, audience, signature and lifetime. OnTokenValidated parses identity claims and queries Users for the active account and matching current role. |
| Enforce role | Authorize on an endpoint requires a valid identity. Roles lists permitted roles. A valid Employee token still gets 403 for the review action. |
| Enforce resource scope | VisibleTo constrains project and file queries. Task review checks same-team Lead and disallows Lead self-review. Scoped lookups commonly return 404. |
| Return data | Controller projects matching data into DTOs and returns 200 or another endpoint-specific result. |
| Logout | App clears browser session and resets workspace state. |

Authentication answers “who are you?” Authorization answers “may you perform this action on this row?” BCrypt hashes passwords for verification, using a salt and a deliberately expensive algorithm. JWT header identifies format/algorithm, payload carries claims, and the signature enables verification. The token is signed and readable. Bearer means possession is sufficient to present it. A stolen unexpired token carries the holder's role while the account remains active and its role matches. Logout and password changes do not revoke existing tokens by themselves.

CORS controls which origins can read cross-origin responses in browsers. Vite's /api proxy typically keeps browser requests same-origin during local development. Program configures explicit origins. Postman is an HTTP client outside browser CORS enforcement. React's login gate and hidden buttons improve navigation. Authorization lives on the server.

Current security trade-offs include localStorage exposure to script running on the same origin, account lookups on protected calls, an eight-hour token without a refresh flow, and no observed login rate limiter. For discussion, consider shorter-lived sessions with revocation, login throttling and stronger upload policy. Inspect [Program.cs](../backend.Api/Program.cs), [JwtService.cs](../backend.Api/Services/JwtService.cs), [AuthController.cs](../backend.Api/Controllers/AuthController.cs), [UserExtensions.cs](../backend.Api/Helpers/UserExtensions.cs) and [api.js](../frontend/src/api.js).
