# El Modkhom - demo script (10 minutes)

Accounts: create a customer account through the Sign-up page. Configure an optional development administrator through User Secrets as described in README.md.

1. **Home** - language switch EN / FR / عربي (right-to-left layout), categories, the four signature features.
2. **Shop** - filters (collapsible, scrollable), chips, search with synonyms: type `tasse`, `mug` or `كوب`.
3. **Finder** - answer the 4 questions; each result shows a match % and why.
4. **Gift mode** - parent + housewarming; add the suggested gift set (set discount) to the cart.
5. **Build a set** - tick 3+ pieces, watch the discount update live.
6. **Piece passport** - open a product -> Passport; show the QR code and print view.
7. **Checkout** - delivery details; the **confirmation page** with the QR tracking code and the stamp trail.
8. **Admin** (second browser/window) - dashboard queue "orders waiting for a shipping quote" -> open the order -> send the shipping quote.
9. **Customer** - confirm the total, pay (card simulation, also try "declined payment"), see the **receipt**.
10. **Admin** - mark shipped, then delivered. **Customer** - watch the stamps appear; public **Track** page with order number + phone.
11. **Review** - after delivery write a review; admin approves it in Reviews.
12. **Security + availability** - /health, lockout after 5 wrong passwords, /Admin as customer.

Talking points: quote-before-pay model (fair shipping), atomic stock reservation, anonymous analytics only with consent, everything works without changing the database schema.
