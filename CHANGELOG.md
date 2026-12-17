# Changelog

## v5 - Arabic, signature features, admin and tracking (no schema change, no migration)
- Arabic + RTL: language cookie en/fr/ar, Arabic fonts, mirrored layout, Arabic product/category/artisan/collection texts (seeded), ~400 translated UI texts, localised order timeline (events are stored language-neutral).
- Filters: scrollable and collapsible panel, removable filter chips, collection filter.
- Signature features: Finder (scored matches with reasons), Gift mode (ready-made gift set), Build-your-own-set (live discount 10/12/15 %, stored in CartSets/OrderSets), Piece Passport with QR code (printable), artisan pages, favourites (wishlist), verified reviews with moderation.
- Orders: confirmation page with QR and next steps, printable receipt, stamp trail + delivery journey, public tracking (order number + phone).
- Admin: sidebar back office, KPI cards, work queue, SVG charts (14-day revenue and orders, status donut), live activity, customers, review moderation, analytics (including searches with no result).
- Security: custom sign-in/sign-up pages (localised, lockout, honeypot, audit log lines, no account enumeration), cookie consent banner (anonymous analytics only after Accept), no-store caching on private pages, rate limit on the tracking page. See SECURITY.md.
- Compiled (C# + Razor) against stub EF Core types in a sandbox; never run against real MySQL.

## v4 - Backend release (no schema change, no migration added)
- Catalogue: 12 pieces with your photos (wwwroot/images/products), 3 demo artisans, 4 categories, materials, colours, styles, uses, 3 collections, EN/FR/AR search synonyms. Idempotent seeder; the first 6 demo products are upgraded in place.
- Shop: /Products with search (synonyms), category, material, colour, style, use, price range, in-stock, sort, paging, live counts. Related products on the product page.
- Cart quantity update + cart badge. Checkout (delivery, gift message, packaging). Atomic stock reservation (SQL UPDATE ... WHERE StockQuantity >= qty inside a transaction), restock on cancel.
- Order flow: placed -> shipping quote (admin) -> customer confirms total -> simulated payment (card simulation / cash on delivery) -> preparing -> shipped -> delivered; cancel. Every step writes a timeline event shown in "My orders" tracking with a progress stepper.
- Admin (role Admin): dashboard (database status, pending migrations, revenue, stock alerts, top searches/views), orders, shipping quote, status changes, notes, products (price, stock, visibility, EN/FR texts, photo upload with signature check).
- Tracking: ProductViews and SearchLogs recorded with the account id or an anonymous HttpOnly cookie id (em_vid).
- Security: password policy (8, upper, lower, digit), lockout after 5 attempts, unique e-mail, hardened auth cookie (HttpOnly, SameSite Lax, Secure in production, sliding 14 days), anti-forgery on every POST, rate limiting, security headers + CSP (production), HSTS/HTTPS redirect (production), security stamp re-validation every 5 minutes, secure language cookie, safe return URLs.
- Availability: /health endpoint, clearer startup errors, admin database status.
- Look: logo integrated (transparent PNG), palette aligned to the logo, EN/FR texts on all new screens (order timeline descriptions are English only for now).
- Compiled against stub EF Core types and Razor-compiled in a sandbox; NOT run against real MySQL.

## v3.1 - Stop script
- Added STOP-ELMODKHOM.bat (PowerShell used only to stop). RUN/BUILD call it first. csproj: UseAppHost=false so no ElModkhom.Web.exe is created or locked.

## v3 - Paper & craft redesign (UI only, still uncompiled)
- New visual identity: kraft-paper desk, hand-cut paper sheets (SVG displacement filter), taped photo prints, hang-tag prices, Tunisian triangle-motif dividers, rubber-stamp brand, wax-seal mark, ruled ledger cart.
- Fonts (Google Fonts): Young Serif, Newsreader, Caveat. Palette: kraft, paper, ink, Nabeul cobalt, madder red, ochre.
- Layout, Home, Product details, Cart, login partial and Identity/Privacy/Error pages restyled; EN/FR text added to nav, footer, product page and cart.
- Removed numbered "01/02/03" strip, all-caps labels and the old terracotta/serif look. No controller, entity, DbContext or migration change.

## v2 - Phase 0 (foundation fixes) - NOT YET COMPILED/TESTED
- Config: removed `CHANGE_ME` password from tracked appsettings; password now via user-secrets (`RUN-ELMODKHOM.bat`).
- Program.cs: startup guard for the standalone demo database; migrations and sample-data seeding in Development; HTTPS redirect outside Development; Admin and Customer roles seeded; optional administrator configuration through local User Secrets.
- Cart: guests adding to cart are sent to sign in and returned to the product page (previously a POST-only action was hit with GET after login). Cart shows product name in the current language.
- Layout: Create account / Sign in hidden when signed in; language switch keeps the query string (e.g. search).
- `LanguageHelper` centralises language selection (Arabic still falls back to English).
- Queries use `AsSplitQuery()`.
- Seeder: artisan region corrected to Bizerte for Sejnane; existing dev rows with Nabeul/Sejnane are fixed on startup.
- No entity, DbContext mapping or migration was changed.
