# El Modkhom — Feature status at handoff

| Feature | Status in supplied ZIP | Evidence / note |
|---|---|---|
| Storefront and catalogue grid | Implemented | `HomeController`, `Views/Home/Index.cshtml` |
| Text search | Basic implementation | Search against product translation name/description |
| Product details | Implemented | `ProductsController`, `Views/Products/Details.cshtml` |
| EN/FR sample translations | Implemented for demo content | `DemoDataSeeder`; language cookie/UI EN/FR |
| Arabic and RTL | Not implemented | `SetLanguage` accepts `ar`, but UI does not expose it and current rendering falls back to English |
| Identity registration/sign-in | Implemented via ASP.NET Core Identity | Identity UI and `Program.cs` |
| Authenticated account cart | Basic implementation | Add/remove and stock check in `CartController` |
| Checkout | Not implemented | Cart page explicitly says checkout is not included |
| Simulated payment | Not implemented | Payment entity only; no payment workflow |
| Smart Ceramic Finder | Not implemented | FinderSession/entity foundation only |
| Smart Gift Mode | Not implemented | Roadmap concept only |
| Build Your Own Ceramic Set | Not implemented | CartSet/CartSetItem/OrderSet entity foundation only |
| Gift message and packaging | Not implemented | Discussed requirement only |
| Artisan provenance/profile experience | Partial foundation | Artisan entities/translations exist; no full profile workflow |
| Verified-purchase reviews | Not implemented | Review entity only |
| Customer order timeline | Not implemented | OrderTimelineEvent entity only |
| Advanced synonym/attribute search | Not implemented | SearchSynonym and product attribute entities exist; basic text search only |
| Related / customers-also-bought recommendations | Not implemented | Roadmap requirement only |
| Admin management and analytics | Not implemented | No admin dashboard workflow in supplied views/controllers |

## Important
“Entity exists” means the database/domain layer has a model for the concept. It does not mean the feature is usable by a customer or administrator.

## v2 / Phase 0 update (uncompiled)
Cart sign-in flow, header links, language-switch query string, roles (Admin/Customer) and credential handling were changed. Feature statuses above are otherwise unchanged. See CHANGELOG.md.


## v4 status (honest summary)
IMPLEMENTED (code written, compiled in a sandbox, not yet run on MySQL): catalogue + filters + synonyms search, product pages, cart, checkout, orders with tracking, simulated payment, admin dashboard/orders/products, stock reservation, view/search tracking, hardened auth/cookies/headers, /health.
PARTIAL: language (EN/FR only, no Arabic UI/RTL); order timeline text in English only; reviews/wishlist/Finder/sets/gift mode have tables but no UI (gift message and packaging ARE captured at checkout).
NOT DONE: real payment gateway, e-mail (confirmation, reset, order mails), audit-log table, stock movement table, artisan pages, reviews, Finder, Build-your-own-set, Arabic/RTL, external login (Google), 2FA, CAPTCHA, automated tests.


## v5 status
IMPLEMENTED (compiled in a sandbox, not run on MySQL): everything listed in CHANGELOG v5.
STILL MISSING: real payment gateway, e-mails (confirmation, reset, order), 2FA/CAPTCHA, database AuditLog and StockMovement tables (need a migration), Google login, automated tests, Manage-account pages in Arabic/French (default English Identity pages), order-timeline notes written by the admin are shown in the language they were typed.
