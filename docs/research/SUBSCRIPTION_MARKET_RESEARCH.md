# Eclipse SC — Subscription Market Research

> Research snapshot: 2026-12-20. Public competitor prices are localized, promotional, and may change. This is directional product research, not a statistically representative willingness-to-pay study or a final pricing decision.

## 1. Research question

Assess whether the proposed Privilege, Owner, and Corporate subscriptions are understandable and commercially plausible for a Windows diagnostics/performance product, and identify gaps before implementation.

## 2. Competitor snapshot

The following prices were visible on official product pages at the time of research. They are intentionally shown in their source currencies and markets; they must not be treated as directly comparable without normalizing tax, renewal price, platform coverage, device count, and promotional period.

| Product | Publicly displayed offer | Device allowance / model | Relevant positioning |
|---|---|---|---|
| Advanced SystemCare Pro | $14.77 promotional price; page describes a 1-year subscription / 1 PC | 1 PC | One-click cleaning/optimization, AI mode, monitoring, startup and privacy features |
| CCleaner | German/Polish localized pages show annual plans and promotions; one Polish page showed 99 zł Pro, 149 zł Pro Plus up to 3 devices, 169 zł bundle up to 5 devices | 1 / 3 / 5 devices depending on plan | Free-to-paid feature ladder plus device-count bundles |
| AVG TuneUp | EU store showed 59.99 € first year and 79.99 € renewal reference for 10 devices | Up to 10 devices | Multi-device annual subscription, first-year promotion and explicit renewal reference |
| Norton Utilities Ultimate | German page showed 69.99 € per year for up to 10 devices | Up to 10 devices | Subscription, multi-device support, automatic cleaning and maintenance |
| Ashampoo WinOptimizer Pro 29 | German page showed a price from 14 €; US page showed from $14 | License choices; separate business volume licensing | Competes through low-cost product/version licenses and tailored business volume offers |
| Wise Care 365 | Official manual documents 1-PC and 3-PC annual or lifetime keys | 1 PC / 3 PCs | Demonstrates that one-time/lifetime and multi-PC license models remain part of the market |

### Official sources

- IObit Advanced SystemCare comparison: https://www.iobit.com/en/compare/asc/
- CCleaner plans: https://www.ccleaner.com/ccleaner/plans
- CCleaner localized download/pricing page: https://www.ccleaner.com/de-de/ccleaner/download
- AVG EU store: https://www.avg.com/en-eu/store
- Norton Germany: https://de.norton.com/products/norton-utilities-ultimate
- Ashampoo WinOptimizer Pro 29 (Germany): https://www.ashampoo.com/de-de/winoptimizer
- Ashampoo volume licensing: https://www.ashampoo.com/en-us/winoptimizer-27/multilicenses
- Wise Care 365 activation manual: https://www.wisecleaner.com/help/wisecare365/advanced/register.html

## 3. Market observations

### 3.1 Free-to-paid is established

Competitors commonly provide a free entry product and reserve convenience, automation, deeper optimization, monitoring, or bundled utilities for paid plans. Eclipse SC should not differentiate merely by adding a one-click button: the market already uses one-click and automated care as familiar selling points.

The stronger differentiator should be trust:
- Explain what was checked.
- Distinguish observed facts from estimates.
- Show the reason behind each recommendation.
- Preview changes and provide rollback where mutation exists.
- Never fabricate a performance score or promise arbitrary speed gains.

### 3.2 Device bundles are common

Public offers include 1-, 3-, 5-, and 10-device plans. This makes the proposed 1-device Privilege and 3-device Owner easy to understand. Corporate's 20-device pool is a plausible small-team package, but it is not equivalent to a full enterprise endpoint-management platform.

### 3.3 Annual discounts and introductory pricing are common

Competitors advertise first-year discounts and may display a higher renewal price. Eclipse SC should make the initial total and any later renewal price explicit. The initial proposed model is simpler if it uses prepaid terms and manual renewal rather than automatic billing.

### 3.4 Perpetual licenses still compete

Ashampoo and Wise Care illustrate that not every competitor is subscription-only. Eclipse SC should be prepared to explain why an ongoing subscription is justified: continuously maintained diagnostics, new hardware support, evolving compatibility data, ongoing reports, and account/device services. If the product is only a static collection of local tools, a subscription may be harder to justify.

### 3.5 Hardware tuning is a separate value proposition

Overclocking is not a generic Windows optimization checkbox. Hardware support depends on CPU SKU, motherboard chipset, BIOS/firmware, OEM restrictions, driver state, and available telemetry. Intel's own XTU documentation requires supported unlocked processors and compatible platform capabilities, and notes that available controls vary.

Official reference: https://www.intel.com/content/www/us/en/support/articles/000006636/processors.html

Owner can command a premium only when a meaningful compatibility matrix and safe tuning workflow actually exist. A subscription must not imply universal overclocking.

## 4. Price model analysis

### 4.1 Proposed monthly list prices

- Privilege: 390 ₽ / 30 days.
- Owner: 1,190 ₽ / 30 days.
- Corporate: 6,990 ₽ / 30 days.

### 4.2 Calculated prepaid prices

| Plan | 30 days | 180 days (10% off 6 months) | 365 days (30% off 12 months) |
|---|---:|---:|---:|
| Privilege | 390 ₽ | 2,106 ₽ | 3,276 ₽ |
| Owner | 1,190 ₽ | 6,426 ₽ | 9,996 ₽ |
| Corporate | 6,990 ₽ | 37,746 ₽ | 58,716 ₽ |

Formula:
- 180 days = monthly price × 6 × 0.90.
- 365 days = monthly price × 12 × 0.70.

### 4.3 Effective annual cost per device

Assuming the full device allowance is used:

| Plan | Annual price | Device limit | Annual price per device | Monthly equivalent per device |
|---|---:|---:|---:|---:|
| Privilege | 3,276 ₽ | 1 | 3,276 ₽ | 273 ₽ |
| Owner | 9,996 ₽ | 3 | 3,332 ₽ | 277.67 ₽ |
| Corporate | 58,716 ₽ | 20 | 2,935.80 ₽ | 244.65 ₽ |

Observations:
- Owner costs almost the same per device as Privilege at full utilization. The premium is therefore justified by Owner-only features, not merely by the additional two PCs.
- Corporate is cheaper per endpoint, which is a reasonable volume discount.
- Corporate's price per endpoint is only modestly lower than individual plans; this leaves room to fund administration, support, and invoicing, but the value must be proven.
- If Owner overclocking is delayed or limited to very few devices, the Owner price may be difficult to defend.

## 5. Pricing risks and recommendations

1. **Do not finalize prices before the feature set exists.** The current amounts are testable hypotheses, not proven optimal prices.
2. **Do not compare RUB prices directly with localized EUR/USD promotions.** Compare like-for-like annual total, number of devices, renewal price, taxes, included features, and purchase market.
3. **Show full prepaid total prominently.** Monthly equivalent is secondary information.
4. **Clarify annual duration.** The 365-day price is calculated as 12 monthly units with 30% discount; explicitly disclose 365 days of access.
5. **Apply the approved promotion and loyalty rules consistently.** Standard 180-day and 365-day terms retain 10% and 30% discounts. The 14-day post-Trial offer applies an additional 50% to the already-discounted annual Privilege price (3,276 ₽ → 1,638 ₽) and an additional 25% to the already-discounted annual Owner price (9,996 ₽ → 7,497 ₽). These correspond to effective total reductions of 65% and 47.5% against undiscounted annual list prices. The offer is standalone: no Streak, bonus redemption, or other event discount can be applied. Cashback still accrues under the normal status-based rule on externally paid value; a user returning to FREE after Trial normally earns 5%. Other approved loyalty/event discounts combine additively against list price, but total ordinary savings—including redeemed bonus balance—must not exceed 40%.
6. **Keep the free tier credible.** Do not remove essential safety, diagnostic truth, or access to local history to force an upgrade.
7. **Consider business volume pricing only after validating support costs.** Corporate includes user management and fleet-level reporting; it should not be priced as 20 copies of a consumer utility without accounting for admin/support obligations.
8. **Consider regional pricing.** RUB, EUR, and other markets need separate price catalogs, tax treatment, payment availability, and refund terms.

## 6. Legal and operational considerations

### Russia

Rospotrebnadzor's 2026 guidance describes amendments effective 1 March 2026 to Article 16.1 of the Russian Consumer Protection Law. A service must not continue using payment details for recurring charges after the consumer has refused their use; the service must provide a way to receive that refusal, including electronically.

Sources:
- https://zpp.rospotrebnadzor.ru/news/federal/571840
- https://zpp.rospotrebnadzor.ru/news/federal/571859

The initial prepaid/manual-renewal model avoids automatic charge at the end of a trial. If recurring billing is introduced, Russian legal review is mandatory; the in-product refusal and payment-method handling must be designed from the beginning.

### European Union

EU VAT treatment depends on the nature of the supply and whether the customer is a business or consumer. The European Commission describes different place-of-taxation rules for B2B and B2C services and relevant exceptions. Do not assume one VAT rate or one gross price for every EU customer.

Source: https://taxation-customs.ec.europa.eu/taxation-customs/vat/vat-directive/place-taxation_en

GDPR data minimisation requires collecting only data that is adequate, relevant, and necessary. Device binding should therefore use a device credential and limited metadata rather than broad, opaque hardware fingerprinting.

Source: https://commission.europa.eu/law/law-topic/data-protection/information-business-and-organisations/principles-gdpr_en

These sources are engineering/product risk flags, not legal advice. Obtain qualified advice for every sales jurisdiction before launch.

## 7. Research limitations

- Public list prices and promotions can change without notice.
- Price pages may be personalized by geography, cookies, campaign, tax, or currency.
- The reviewed products are not identical in scope; some bundle privacy, antivirus, driver updates, cloud services, or support.
- Competitor price pages do not establish customer willingness to pay for Eclipse SC.
- No Russian market survey, conversion test, cohort analysis, or cost-of-support data was available in this research snapshot.

## 8. Approved promotion policy and remaining validation

The product owner has approved the following policy for specification purposes:
- Cashback bonus credit: FREE 5%, Privilege 15%, Owner 20%.
- Streak: +2 percentage points for each successful renewal toward the next renewal, capped at 25%.
- Standard term discounts: 180 days 10%; 365 days 30%.
- Ordinary compatible discounts and redeemed bonus balance share a 40% maximum total reduction from undiscounted list price.
- The 14-day post-Trial conversion offer applies an additional 50% to the already-discounted annual Privilege price (3,276 ₽ → 1,638 ₽) and an additional 25% to the already-discounted annual Owner price (9,996 ₽ → 7,497 ₽). Effective reductions against undiscounted annual list prices are 65% and 47.5%. The offer cannot combine with Streak, bonus redemption, birthday/anniversary offers, and earns no cashback.
- Additional approved events: one-year cumulative paid Privilege/Owner usage (15% Privilege / 10% Owner), birthday (15% / 10%, DOB entered once and locked; minimum one-month eligibility delay), and five-year cumulative paid usage (35% / 20%). Anniversary and birthday offers cannot be combined in one transaction.

These are product-policy decisions, not market-validated price conclusions. The cashback funding cost, expected redemption liability, promotion abuse, tax/accounting treatment of promotional credits, customer conversion, and support economics still require validation. The cashback base is specified as the externally paid amount after discounts and bonus redemption (with tax treatment to be confirmed); no cashback is earned on bonus-funded value or the exclusive post-Trial offer. Refund/chargeback reversals must be proportional and ledger-based. Bonus expiry, streak reset rules, tax treatment, and final accounting treatment must be validated before implementation.

## 9. Recommended commercial conclusion

Keep the proposed RUB price ladder as a launch hypothesis while the product is being built. Do not treat it as final. Privilege must justify its price with accurate diagnostics and useful monitoring; Owner must justify its premium with proven supported hardware tuning; Corporate must justify its price with reliable seat administration and organizational reporting.

Before final price approval, run customer interviews or a small price-page experiment, estimate payment/support/refund costs, validate the actual feature matrix, and define localized tax-inclusive or tax-exclusive price presentation.
