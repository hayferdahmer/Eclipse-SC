# Engineering research policy

## Purpose

Eclipse SC changes Windows user data and system configuration. Development must be based on documented platform behavior and reproducible evidence, not guesses, copied snippets or unverified AI output.

## Evidence required before implementation

For each feature that interacts with Windows, the feature specification records:

- Exact Windows versions/builds and .NET runtime versions in scope.
- Official API/documentation links and date checked.
- Operation privileges, affected paths/keys, data ownership and side effects.
- Failure modes, error handling, cancellation and recovery.
- Known issues or relevant runtime/source discussions.
- Tests proving intended changes and safety invariants.
- Explicit unsupported cases and skip behavior.

## Source evaluation

- Microsoft Learn, Windows SDK/API contracts, official .NET documentation and official support policy are primary.
- Official runtime/source repositories and issue trackers are strong implementation evidence, but must be checked against the exact version used.
- Books are for conceptual understanding; edition and covered OS generation must be stated.
- Articles, conference talks, forums and social posts are leads. Verify material claims with primary sources and tests.
- Product marketing, benchmark claims and AI-generated text are not technical evidence.

## No invented behavior

If documentation is ambiguous, conflicting or incomplete, do not guess. Build a minimal isolated experiment, record OS/runtime/build details and observed results, and request review if behavior affects data safety or security. If safe behavior cannot be established, skip the case or keep the feature out of scope.

## Destructive-operation gate

No destructive filesystem or configuration operation may be implemented until:
1. Its allowed target set is explicit and allowlisted.
2. Threat analysis covers traversal, links/reparse points, race conditions, permissions and concurrent changes.
3. Read-only discovery and preview are implemented and tested independently.
4. Execution revalidates the target immediately before mutation.
5. Failure and recovery semantics are specified.
6. Windows integration tests cover negative cases in isolated fixtures.

## Documentation discipline

Record research in docs/research/ENGINEERING_REFERENCES.md; binding architectural decisions in ADRs; feature-specific behavior in feature specs; actual verification results in quality reports. Update the roadmap only when work is genuinely completed. A link in the reference library does not mean a feature is implemented or verified.
