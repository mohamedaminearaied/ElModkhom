# El Modkhom - security notes

## Implemented (in the code)
| Area | Measure |
|---|---|
| Passwords | ASP.NET Core Identity, salted one-way hashes (PBKDF2). Policy: 8+ characters, upper + lower case + digit. Strength meter on the sign-up page. |
| Brute force | Account lockout after 5 wrong passwords (10 minutes). Rate limiting: 10 POSTs/minute/IP on the account pages and the public tracking page, 300 requests/minute/IP elsewhere. Generic "invalid e-mail or password" message (no account enumeration). |
| Sessions | Auth cookie `.ElModkhom.Auth`: HttpOnly, SameSite=Lax, Secure in production, sliding 14 days. Account re-validated (security stamp) every 5 minutes, so a password or role change takes effect quickly. Sign-out is a POST. |
| CSRF | Anti-forgery token required on every POST (global filter); anti-forgery cookie SameSite=Strict. |
| Authorization | `[Authorize]` on cart/checkout/orders; `[Authorize(Roles="Admin")]` on the whole back office. Every order query is filtered by the signed-in user (no access to other people's orders). |
| Public tracking | Order number + phone (last 8 digits) must both match; same answer when either is wrong; only progress is shown (no address, no prices). |
| Uploads | Admin photo upload: 4 MB max, extension allow-list, real file signature check (JPG/PNG/WEBP), random file name. |
| Headers | `X-Content-Type-Options`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`; in production also a strict `Content-Security-Policy` (no inline scripts), HSTS and HTTPS redirect. `Cache-Control: no-store` on account, cart, order and admin pages. |
| Data | EF Core parameterised queries (no string-built SQL); the two raw SQL stock updates use interpolated parameters. Atomic stock reservation inside a transaction. Honeypot field on the sign-up form. |
| Privacy | Cookie banner: the anonymous analytics cookie is only created after "Accept". Payment is simulated: no card data is requested, stored or logged. |
| Logging | Sign-in success/failure/lockout, account creation, admin edits and order changes are written to the application log with the user id and IP (no passwords). |

## Not done yet (be honest in a presentation)
- No e-mail: no e-mail confirmation, no password reset by e-mail, no order e-mails.
- No two-factor authentication, no CAPTCHA, no "forgot password" page of our own (the default Identity pages exist but are English and need an e-mail sender).
- Payment gateway is a simulation; a real one (Konnect, Flouci, Paymee...) needs its own security review and server-to-server callbacks.
- Audit trail is in the log file only; a database `AuditLog` table needs a migration.
- Secrets: the MySQL password lives in user-secrets (development). In production use environment variables or a secret store, and a dedicated MySQL user with minimal rights.
- No automated security tests, no WAF, no backups configured.
- No default administrator credentials are included. Configure a development administrator through User Secrets when needed.

## Quick things to demonstrate
1. Wrong password 5 times -> "Account locked".
2. Open `/Admin` while signed in as a customer -> "Access denied".
3. Open another customer's order URL -> 404.
4. `http://localhost:5085/health` -> database status.
5. Refuse the cookie banner -> no `em_vid` cookie is created.
