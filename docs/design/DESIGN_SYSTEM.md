# Eclipse SC — design system

## Goal

A polished, calm Windows desktop interface for system diagnostics. The UI should feel intentional and premium without visual noise: strong hierarchy, excellent readability, clear system status and predictable interactions.

## Visual direction

- Dark graphite / near-black foundation.
- Restrained burgundy accent; use sparingly for identity and selected emphasis.
- Neutral elevated surfaces with subtle borders and depth.
- Elegant, highly legible typography; avoid overly decorative display fonts.
- Consistent Lucide iconography.
- Subtle transitions only; respect reduced-motion preferences.

This is the approved direction, not a finished visual design or generated mockup. Final tokens and screen compositions are established during the visual prototype phase.

## UI technology

- React + TypeScript.
- CSS custom properties as the canonical design tokens.
- Tailwind CSS for layout and utility styling.
- shadcn/ui selectively, with components adapted to the Eclipse visual language.
- Lucide icons.
- Recharts only for meaningful telemetry charts.

Do not mix multiple icon families or introduce a component library without license and dependency review.

## Design tokens

Centralize color, typography, spacing, radius, elevation, focus, motion and chart semantics. Status must never be conveyed by color alone: include text and/or iconography. Define accessible light/dark themes; dark is the initial visual direction.

## Core shell and components

- Sidebar/navigation, page header and responsive content area.
- Metric cards, status badges, charts and data tables.
- Buttons, toggles, dialogs, tooltips and settings controls.
- Loading skeletons, empty states, unavailable states and recoverable errors.
- Keyboard-visible focus, semantic labels and accessible names.

## 1.0.0 screens

Dashboard, System, Startup (read-only), Settings and About. Cleaner progress, deletion review and destructive confirmation screens are excluded.

## Asset policy

Use only assets with confirmed redistribution rights. A free download is not proof of a free license. Verify each font, icon, illustration and template individually; record source, author, version, license, URL, date, attribution, local path and modifications in [ASSET_REGISTER.md](ASSET_REGISTER.md). Existing policy: [ASSET_POLICY.md](ASSET_POLICY.md).

## Process

1. Create a moodboard and compare a small number of visual directions.
2. Select licensed typography and icon assets.
3. Design all five 1.0.0 screens and their loading/empty/error states.
4. Review accessibility, DPI scaling and keyboard navigation.
5. Implement reusable tokens/components in React.
6. Compare implementation against approved screen designs and update documentation.
