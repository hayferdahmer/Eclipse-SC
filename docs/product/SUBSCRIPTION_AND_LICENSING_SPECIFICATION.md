# Eclipse SC — Subscription & Licensing Specification

> Status: Proposed product specification, reviewed on 2026-12-20. This document defines a candidate commercial model and target architecture. It does not authorize implementation, payment collection, account services, overclocking, or a change to the 1.0.0 release scope. Commercial decisions marked **Decision required** must be approved before implementation.

## 1. Purpose and governing principles

Eclipse SC will have a permanent FREE edition and three paid plans: Privilege, Owner, and Corporate. The paid plans differentiate capabilities, device allowance, and organizational controls.

The licensing system must follow these principles:

1. FREE remains useful and does not become a crippled demo.
2. A subscription belongs to an account (or organization); a device is a separately registered activation.
3. A redemption code is a one-time voucher, not a reusable per-device password.
4. Exceeding a device limit blocks the new activation; it does not automatically revoke unrelated valid devices.
5. Subscription expiry removes paid entitlements, not user data or basic FREE functionality.
6. No silent payment, surprise renewal, deceptive discount, or hidden device limit.
7. The desktop client is untrusted. The server is authoritative for account, payment, subscription, and activation state.
8. Device identity must not rely on IP address, hostname, MAC address, or a brittle hardware fingerprint.
9. No paid tier may bypass safety controls. Overclocking is available only on explicitly supported hardware.
10. Licensing and account services are outside the 1.0.0 scope.

## 2. Scope boundary

### 2.1 Release 1.0.0

The 1.0.0 product remains a local-first Windows application. It has no mandatory account, subscription, payment, license server, trial, cloud profile, or online entitlement dependency. FREE does not require network access for its core functionality.

The 1.0.0 scope remains governed by [RELEASE_1.0.0_SCOPE.md](RELEASE_1.0.0_SCOPE.md). Cleaner/file deletion remains excluded.

### 2.2 Later commercial platform

The licensing platform is a later release capability. It requires a separate implementation plan, security review, privacy review, payment-provider review, operational readiness, and explicit release approval.

## 3. Product editions

### 3.1 Eclipse SC FREE

Audience: everyday Windows users.

Candidate capabilities:
- Basic system overview and diagnostics.
- One-button system check with transparent findings.
- Basic startup inventory and supported safe controls.
- Basic recommendations and recent local activity.
- No arbitrary system modifications or silent cleanup.
- No forced account for basic local use, unless a later cloud-only capability requires one.

FREE must not fabricate warnings, invent performance scores, or withhold essential safety information to force an upgrade.

### 3.2 Eclipse SC Privilege

Audience: one individual who wants deeper diagnostics and monitoring.

- One personal account.
- One active device slot.
- All FREE capabilities.
- Expanded Windows diagnostics.
- Extended CPU/GPU/RAM/storage monitoring where hardware data is available.
- Temperature/sensor visibility only when a reliable sensor source is supported.
- Workload and startup impact analysis where evidence is available.
- Extended reports, comparisons, and bounded metric history.
- Advanced but safety-reviewed performance profiles.

Privilege does not include manual CPU/GPU overclocking, voltage control, BIOS modification, or unsupported hardware writes.

### 3.3 Eclipse SC Owner

Audience: an enthusiast or individual managing up to three personal computers.

- One personal account.
- Up to three active device slots.
- All Privilege capabilities.
- Hardware Tuning for explicitly supported models and vendor interfaces.
- CPU/GPU overclocking only for approved hardware/firmware combinations.
- Hardware compatibility preflight and capability detection.
- Temperature, power, voltage, and frequency monitoring where supported.
- Stress/stability validation with conservative limits and clear stop conditions.
- Profiles, profile history, and recovery/rollback workflows.
- Advanced hardware diagnostics.

Owner is not a promise of universal overclocking. Unsupported, locked, OEM-restricted, virtualized, or otherwise unsafe configurations must show the feature as unavailable, not offer a generic override.

### 3.4 Eclipse SC Corporate

Audience: a small organization managing up to 20 Windows computers.

- One organization.
- One organization owner/administrator account.
- Up to 19 named member accounts.
- Up to 20 managed device slots for the organization.
- One device per member as the default seat mapping; the administrator may also use one of the 20 device slots.
- Privilege-level diagnostics across assigned devices.
- Central subscription and seat administration.
- Invite, suspend, remove, and reassign members.
- Device inventory and last-seen/activation status.
- Organization-level reports and auditable administrative actions.
- Central policy templates only for controls that are implemented and safe.

The administrator account is separate from the 19 member accounts. The 20-device limit is a shared organization pool, not 20 devices per member. If the administrator installs the desktop client on a computer, that computer consumes one of the 20 device slots.

Corporate does not automatically include Owner overclocking. Overclocking is disabled by default for corporate fleets; any future enterprise hardware-tuning add-on requires a separate safety, support, and liability review. Corporate is not an MDM, RMM, antivirus, or remote-control product unless those capabilities are separately designed and approved.

## 4. Subscription terms and prices

### 4.1 Proposed base prices

Currency: RUB. These are launch-price hypotheses for a Russian-language/RUB price list, not globally fixed prices. Regional price lists, taxes, payment fees, and legal requirements must be resolved before sale.

| Plan | 30 days | 180 days | 365 days |
|---|---:|---:|---:|
| Privilege | 390 ₽ | 2,106 ₽ | 3,276 ₽ |
| Owner | 1,190 ₽ | 6,426 ₽ | 9,996 ₽ |
| Corporate | 6,990 ₽ | 37,746 ₽ | 58,716 ₽ |

Calculation:
- 30 days: monthly list price.
- 180 days: monthly list price × 6 × 0.90 (10% discount).
- 365 days: monthly list price × 12 × 0.70 (30% discount).

The 365-day price intentionally uses twelve monthly billing units even though the access term is 365 days. The checkout must state the full term and total charge, not only an equivalent monthly amount.

| Plan | 30-day equivalent/month | 180-day equivalent/month | 365-day equivalent/month |
|---|---:|---:|---:|
| Privilege | 390 ₽ | 351 ₽ | 273 ₽ |
| Owner | 1,190 ₽ | 1,071 ₽ | 833 ₽ |
| Corporate | 6,990 ₽ | 6,291 ₽ | 4,893 ₽ |

### 4.2 Price display rules

Before payment, show:
- Plan name and feature summary.
- Number of devices and user accounts included.
- Exact duration in days.
- Total payable amount and currency.
- Discount percentage and undiscounted reference amount.
- Taxes and whether they are included.
- Whether the purchase is prepaid or recurring.
- Renewal/expiry date and cancellation/refund terms.

Never display a monthly equivalent as the primary price while hiding the full upfront charge.

### 4.3 No automatic renewal in the initial commercial release

Recommended initial model: prepaid fixed-term subscriptions, renewed only by an explicit new purchase. Do not collect or store a payment method merely to start a free trial. Do not automatically charge at trial end.

This avoids surprise billing and reduces legal/payment complexity. Automatic renewal may be considered later only after a jurisdiction-specific legal review, payment-provider review, explicit informed consent, and a simple in-product cancellation/refusal mechanism.

### 4.4 Trial

Recommended trial policy:
- One 30-day Privilege trial per verified account.
- One device slot during the trial.
- Trial begins when the user completes account verification and activates the first device, rather than merely opening a registration form. The UI must explain the start event.
- No payment method required.
- No automatic conversion or charge at trial end.
- Trial cannot be transferred to another account. If the user's computer is replaced or reinstalled, the same account may use the standard device-transfer/recovery process; only one trial device slot may be active at a time.
- Repeat-trial abuse may be investigated using proportionate server-side risk signals; do not use invasive fingerprinting or collect unrelated hardware data.
- Trial grants Privilege only, not Owner or Corporate.

The user originally proposed granting the trial at registration. Starting it on first device activation is recommended so a person does not lose trial days before actually using the product. **Decision required:** approve this start rule or explicitly choose account-creation time.

### 4.5 Trial-end offer and discount conflict

The proposed public 365-day tariff already has a 30% discount against twelve monthly payments. Therefore, a post-trial offer of “30% off for one year” is mathematically identical to the ordinary 365-day price; it is not an additional exclusive discount.

Recommended rule:
- Present the annual 30%-discounted Privilege and Owner prices after the trial.
- Do not stack another 30% on top.
- Do not describe the offer as an additional or exclusive saving.
- If a genuinely exclusive retention offer is desired, define a separate campaign price and reference price, its eligibility window, and whether it can combine with other promotions before implementation.

Current post-trial prices under the existing tariff:
- Privilege 365 days: 3,276 ₽ (instead of 4,680 ₽).
- Owner 365 days: 9,996 ₽ (instead of 14,280 ₽).
- Corporate is not a personal trial-conversion offer.

Recommended offer window: 14 calendar days after trial expiry, with a clear end date and no artificial countdown. **Decision required:** approve the 14-day window or choose another duration.

## 5. Accounts, organizations, and entitlements

### 5.1 Account

An account represents an individual identity. It owns personal subscriptions, trial eligibility, recovery methods, and personal device registrations.

FREE local use should remain available without signing in. Sign-in is required for trial, purchases, device synchronization, and paid entitlement checks.

### 5.2 Organization

Corporate is owned by an organization record, not by a shared password. The organization has:
- One owner/admin identity.
- Up to 19 separately authenticated member identities.
- One shared pool of up to 20 device slots.
- One subscription and billing relationship.
- An auditable member/device assignment history.

Shared accounts and shared credentials are prohibited. The organization administrator must use MFA. Member invitations should be revocable and expire if not accepted.

### 5.3 Entitlement

The server derives effective entitlements from:
- Account or organization status.
- Active subscription and paid-through timestamp.
- Plan and feature catalog version.
- Device slot status.
- Organization membership and role.
- Refund, chargeback, fraud, or suspension state.

The client must not infer entitlement from a local plan name, editable registry value, or locally stored key.

## 6. Redemption codes and purchases

A code is a single-use redemption voucher:
- Generated with cryptographically secure randomness and sufficient entropy.
- Stored server-side only as a verifier/hash; never store the plaintext code after issuance.
- Redeemed atomically once to one account.
- Bound to the plan, term, currency/market, and order.
- Invalidated after successful redemption, refund, or administrative cancellation as applicable.
- Not a reusable activation secret for every PC.

A normal online purchase should attach the entitlement directly to the authenticated account after verified payment. A code is for gift cards, retail distribution, partner sales, or support-issued compensation.

A 30-day Privilege voucher can be redeemed only once. The resulting Privilege entitlement permits one device slot. Logging in on another computer does not move the entitlement automatically: the new computer must be separately activated and the existing device slot must be released or transferred under the transfer policy.

## 7. Device activation, limits, and transfer

### 7.1 Device identity

On first activation, the client generates a device-specific asymmetric key pair. The private key is protected by Windows DPAPI and, when available and appropriate, TPM-backed key storage. The server stores the public key and a server-issued device identifier.

Do not use IP address, hostname, MAC address, Windows installation ID, or a broad hardware fingerprint as the sole device identity. A small amount of hardware model information may be used for compatibility and support, with separate privacy disclosure and retention limits.

A Windows reinstall may destroy the local private key. The recovery flow must allow the owner to release the lost registration and activate the replacement without treating every hardware change as fraud.

### 7.2 Activation rules

- Privilege: one active device.
- Owner: up to three active devices.
- Corporate: up to 20 active devices in one organization-wide pool.
- The user may authenticate on another PC, but paid features remain unavailable there until a device slot is successfully assigned.
- The server checks the limit transactionally to prevent two simultaneous activations from both claiming the last slot.
- A rejected activation does not deactivate existing valid devices.
- No over-limit activation is allowed.

### 7.3 Transfer policy

Recommended default:
- User can deactivate an old device and activate a replacement.
- Self-service transfer is limited to one completed transfer per rolling 30 days.
- No permanent annual transfer cap at launch; suspicious patterns are rate-limited and reviewed.
- Support may grant an audited exception for hardware failure, theft, repair, or reinstall.
- Deactivation blocks new license refreshes immediately. A device that is offline may retain a previously issued short-lived lease until that lease expires.
- The UI must show the device name/model, activation date, last validation, and a clear deactivate action.

**Decision required:** approve the 30-day transfer cooldown. This is a recommended anti-abuse balance, not a fact from the original proposal.

### 7.4 Over-limit behavior

If a user reaches the device limit:
1. Reject the new activation with a clear explanation.
2. Show the current device list and available recovery/transfer action.
3. Do not revoke all devices or disable the account automatically.
4. If server-side evidence suggests abuse, suspend only the affected activation or entitlement after risk review, preserve audit records, and provide an appeal/support route.

The original idea that a key should be deactivated when the limit is exceeded is corrected: the key is redeemed once, and the subscription remains valid. The excess activation is denied. A valid key must not be destroyed merely because a user attempted to sign in on a second PC.

## 8. Subscription lifecycle

States:
- TrialActive
- Active
- PastDue (only if recurring billing is added later)
- Expired
- CancelledAtPeriodEnd (only if recurring billing is added later)
- Refunded
- Chargeback
- Suspended
- Revoked

For the initial prepaid model:
- Purchase starts the paid term after confirmed payment.
- Renewal purchased before expiry extends from the existing paid-through timestamp; it does not shorten the current term.
- Renewal purchased after expiry starts from payment confirmation.
- Upgrades may take effect immediately with a server-calculated prorated price/credit, or be scheduled for the next term. This behavior must be fixed in checkout before launch.
- Downgrades take effect at the next renewal/term boundary; do not remove paid features in the middle of a prepaid term unless required by refund, chargeback, or abuse handling.
- Expiry returns the user to FREE. Local history, settings, and reports remain available.
- Refunds and chargebacks revoke the corresponding paid entitlement according to the published policy and applicable law.

## 9. Corporate administration

Roles:
- OrganizationOwner: owns the organization, billing, plan changes, admin recovery, and organization deletion request.
- OrganizationAdmin: initially the same single account as the owner/admin role described in the commercial offer. A separate second admin role is deferred.
- Member: uses assigned device(s) and sees only their own allowed data.
- SupportOperator: internal support role with no default access to diagnostic contents; elevated actions require a reason and audit record.

Corporate must not expose one member's private local file paths, process command lines, or detailed diagnostics to the organization by default. Organization reports should use an explicit data policy and disclose exactly what is collected and visible to the administrator.

Initial Corporate constraints:
- One admin identity and up to 19 member identities.
- Up to 20 devices total.
- No SSO, Active Directory/Entra ID integration, remote command execution, remote control, fleet patching, or MDM in the initial Corporate scope.
- Organization deletion and billing ownership transfer require explicit confirmation and recovery safeguards.

## 10. Target server architecture

Recommended initial backend shape: ASP.NET Core on .NET 10 as a modular monolith, PostgreSQL as the transactional source of truth, and a hosted payment provider. Do not introduce microservices or Redis until measured scale or operational needs justify them.

Logical modules:
1. Identity & Authentication — account, email verification, MFA, recovery, sessions.
2. Product Catalog — plan definitions, feature entitlements, regional price lists.
3. Trial Service — eligibility and one-time trial grants.
4. Billing Adapter — hosted checkout, signed webhooks, invoices/receipts, refunds.
5. Subscription Service — terms, status, paid-through dates, renewals, upgrades.
6. Organization & Seats — Corporate membership, invitations, seat allocation, roles.
7. Device Registry — device public keys, activation slots, transfer and revocation.
8. Entitlement Issuer — signed device-bound entitlement leases.
9. Notifications — trial reminders, expiry, payment status, security alerts.
10. Audit & Support — immutable security/billing/admin event history.

PostgreSQL is authoritative for subscription and activation state. Use database transactions and uniqueness constraints for one-time code redemption, trial grants, and device-slot allocation. Billing webhooks must be signature-verified, idempotent, replay-safe, and processed through a transactional inbox/outbox pattern.

Payment card data must be handled by the payment provider. Eclipse SC stores provider customer/payment references only where needed; it must not store PAN or CVV.

### 10.1 Example API boundaries

These are conceptual operations, not frozen contracts:
- POST /v1/trials/claim
- POST /v1/checkout/sessions
- POST /v1/billing/webhooks/{provider}
- POST /v1/redemptions
- POST /v1/devices/activate
- POST /v1/devices/{deviceId}/deactivate
- POST /v1/devices/{deviceId}/transfer
- GET /v1/me/entitlements
- GET /v1/me/devices
- GET /v1/organizations/{organizationId}/seats

All authenticated operations require authorization checks on the server. Client-supplied account IDs, plan names, device limits, prices, and feature flags are never trusted.

## 11. Signed entitlement leases and offline behavior

- The server issues a signed entitlement lease containing account/organization reference, device ID, plan, feature claims, issued-at, not-before, expiry, and schema/version.
- The signing private key stays server-side in a managed secret store/KMS/HSM. The desktop embeds only the public verification key.
- Do not use a shared HMAC secret embedded in the desktop client.
- Tokens are bound to the registered device key and are not portable to another PC. The client must prove possession of the device private key when refreshing or using an online entitlement; a copied lease file alone must not be sufficient for a new activation.
- Online validation is required at first activation and periodically thereafter.
- Recommended initial refresh interval: at application startup when online and at least once every 24 hours while the app is in use.
- Recommended offline grace: up to 72 hours after the last successful server validation. After grace expires, paid-only features become unavailable; FREE remains usable.
- Server revocation takes effect on the next successful validation; the maximum offline grace must be disclosed.
- Token format and cryptographic algorithm must be selected through a security review and use a maintained standard library.

The 72-hour grace is a proposed balance between availability and subscription control. **Decision required:** approve or adjust it before implementation.

## 12. Security and abuse controls

Required:
- MFA for Corporate administrator; offer MFA/passkeys to all accounts.
- Password hashing using a maintained password-hashing scheme if passwords are used.
- Email verification and account recovery with abuse throttling.
- Rate limits for login, trial claim, redemption, activation, transfer, and recovery.
- Single-use redemption enforced transactionally.
- Unique active device slot constraints enforced in the database.
- Signed, idempotent payment webhooks.
- Signed entitlement leases with key rotation and key identifiers.
- Server-side plan/feature authorization on every privileged operation.
- Audit events for payment, trial, activation, deactivation, transfer, admin role, seat changes, refund, suspension, and support override.
- Alerts for unusual activation churn, concurrent slot races, repeated failed redemptions, and chargebacks.
- No client-side secret or private signing key.
- No silent remote execution or remote control of user computers.

Anti-tamper measures may raise the cost of casual abuse but cannot make a Windows client impossible to patch. The security boundary is server-side entitlement issuance and device-bound leases, not claims of perfect client-side DRM.

## 13. Privacy and data retention

Collect only what is needed to operate the account, payment, subscription, organization, and device entitlement:
- Account identifier and verified contact method.
- Payment provider references and transaction metadata, not card numbers.
- Plan, subscription dates, and entitlement state.
- Device public key, server device ID, coarse device metadata, activation and last-seen timestamps.
- Security and billing audit events with a defined retention schedule.

Do not upload local file contents, full process command lines, browsing history, or detailed system telemetry merely for licensing. Diagnostic sharing must be separate, optional, and previewable.

Define deletion/export workflows, legal retention exceptions, data residency, subprocessors, breach response, and retention periods before launch. Apply GDPR data minimisation where relevant and assess Russian personal-data localization obligations if processing Russian citizens' personal data.

## 14. Overclocking-specific gate for Owner

Owner entitlement only unlocks the feature surface. It does not override hardware capability or safety checks.

Before any hardware write:
- Detect exact CPU, GPU, motherboard, BIOS/firmware, driver, and OEM restrictions.
- Verify support against a maintained compatibility matrix.
- Prefer official vendor APIs and supported tools.
- Keep conservative limits and explicit user confirmation.
- Monitor available temperature/power/voltage signals.
- Provide a recovery/rollback path and safe startup behavior.
- Do not attempt undocumented register writes or generic voltage offsets.
- If support or sensor data is uncertain, provide read-only diagnostics and disable tuning.

Intel XTU, for example, requires supported unlocked processors and suitable motherboard/chipset capabilities; supported controls vary by platform and OEM restrictions. Therefore Owner must not promise universal CPU/GPU overclocking.

## 15. Legal, tax, and payment readiness

Before sales, obtain jurisdiction-specific legal/accounting review for:
- Consumer terms, digital-content/service rights, refunds, cancellation, and renewal disclosures.
- Russian consumer law and payment-data refusal handling if selling to Russian consumers.
- EU consumer rights, VAT place-of-supply, invoicing, and digital-service rules if selling in the EU.
- GDPR controller/processor roles, data minimisation, retention, international transfers, and data subject requests.
- Corporate invoicing, VAT IDs, purchase orders, and business customer verification.
- Sanctions, payment-provider availability, currency settlement, and supported territories.

Do not assume one RUB price list or one payment provider is valid worldwide. Separate catalog prices from localized tax calculation and payment availability.

## 16. Metrics and launch gates

Measure without collecting unnecessary personal data:
- Trial claim and activation rates.
- Trial-to-paid conversion by plan.
- Refund, chargeback, and failed-payment rates.
- Renewal/re-purchase rates.
- Support contacts per 1,000 subscriptions.
- Device transfer and activation-denial rates.
- Corporate seat utilization.
- Paid feature usage and hardware compatibility coverage.

Launch gates:
- Legal and tax review complete for each target market.
- Payment provider and refund process tested end-to-end.
- Trial, redemption, payment webhook, refund, expiry, and transfer tests pass.
- Concurrent activation and race-condition tests pass.
- Account recovery and Corporate admin recovery tested.
- Signed lease validation, expiry, revocation, key rotation, and offline grace tested.
- Privacy notice, terms, price disclosure, and support process published.
- No impact on FREE operation when the licensing service is unavailable.
- No implementation before explicit product approval.

## 17. Decisions to approve before implementation

| ID | Decision | Recommended default |
|---|---|---|
| LIC-01 | FREE sign-in requirement | No sign-in for local FREE; account only for trial/purchase |
| LIC-02 | Trial start | First device activation after verified registration |
| LIC-03 | Trial payment method | No card required; no automatic charge |
| LIC-04 | Trial offer window | 14 days after expiry |
| LIC-05 | Annual promo stacking | No stacking; the 30% annual price is the displayed offer |
| LIC-06 | Billing model | Prepaid fixed term; manual renewal |
| LIC-07 | Device transfer | One self-service transfer per rolling 30 days; support exception |
| LIC-08 | Offline grace | Maximum 72 hours after last online validation |
| LIC-09 | Corporate seats | One admin + 19 members; 20 shared device slots |
| LIC-10 | Corporate overclocking | Disabled by default; separate future approval |
| LIC-11 | Regional price list | RUB as initial hypothesis; separate EUR/other markets after tax/payment review |
| LIC-12 | Final prices | Validate with customer research and product economics before launch |

No item in this table is approved merely by appearing here. Record user approval and update this specification before implementation.
