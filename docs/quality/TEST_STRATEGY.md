# Test strategy and quality gates

## Слои
- Domain unit tests: policy и предметные правила без Windows зависимостей.
- Application unit tests: orchestration через fake ports, cancellation, exclusions, partial failures.
- Windows integration tests: изолированные временные каталоги и synthetic startup entries на поддерживаемых Windows runners/VM.
- Persistence tests: SQLite schema, migrations, rollback, corruption и retention.
- Architecture tests: dependency direction между проектами.
- Security tests: traversal, junction/symlink/reparse points, long/Unicode paths, locked files, access denied, scan/delete race, malformed IPC, wrong user/session, oversized payload, unsupported protocol и broker allowlist.
- UI/E2E: navigation, scan/cancel, preview, confirmation, partial failure, keyboard navigation и DPI.

## Cleaner matrix
Empty/single/nested folders; Unicode/spaces/long paths; locked files; access denied; reparse points escaping root; candidate replaced after scan; exclusions changed; cancellation; partial failure; repeated cleanup idempotence; accurate freed-space report.

## Startup matrix
Each supported source/type; missing/malformed target; already enabled/disabled; cancel; backup before mutation; restore original value; write/verification failure; unknown/system/security entry remains untouched.

## CI gates
Restore; format check only (CI не переписывает source); Debug/Release build; analyzers and dependency vulnerability review; unit + architecture tests; Windows integration/security tests; installer validation when available; publish test results and artifact provenance.

## Правила
Destructive tests никогда не используют реальные системные каталоги или реальную автозагрузку host machine. Flaky tests не засчитываются. Retry только для известных transient infrastructure failures с сохранением первого результата. Skipped test не pass. Critical/High security и data-loss defects блокируют release.

## Release evidence
Commit SHA/tag; supported OS matrix; SDK/runtime; workflow links; test counts/skips; security review; installer/signature verification; known limitations.
