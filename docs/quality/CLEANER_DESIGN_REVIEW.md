# Cleaner design review — first technical pass

> Review date: 2026-12-20  
> Reviewed branch: `feat/cleaner-safety-specification`  
> PR: [#3](https://github.com/hayferdahmer/Eclipse-SC/pull/3)  
> Result: **Technical changes incorporated; design and implementation approvals remain open.**  
> Product decision: **CAND-01 Deferred; no Cleaner deletion feature in 1.0.0.**  
> Scope: documentation and API-contract review only. No Cleaner implementation or test harness code.

## 1. Executive result

The three design documents establish the correct high-level posture: least privilege, read-only discovery, explicit exclusions, fail-closed behavior, no traversal through reparse points, synthetic test data and no privileged fallback.

However, safety claims still require stronger engineering definitions before any test code is written:
1. Temp root is not trusted by API resolution alone.
2. “Not in use” cannot be proven by a simple lock/share probe.
3. Path revalidation does not close TOCTOU.
4. Harness teardown is itself security-sensitive and must not recursively follow links.

The user's product decision resolves only the 1.0.0 scope question. It does **not** approve the threat model, harness design, a future category, or implementation.

## 2. Findings

### F-01 — Temp-path resolution is not an ownership guarantee

**Severity:** High  
**Affected:** CAND-01, TM-08, H-27

Microsoft documents that `GetTempPath2` selects `TMP`, `TEMP`, `USERPROFILE`, or the Windows directory for non-SYSTEM processes. It does not check existence or access rights and preserves symbolic links. .NET uses this API where exposed.

**Required decision:** Define exact accepted root, verify owner/ACL, local volume and all path-component reparse behavior; reject ambiguous roots and never silently substitute a guessed path.

**Current disposition:** CAND-01 Deferred and excluded from 1.0.0.

### F-02 — Age threshold is not a disposal guarantee

**Severity:** High  
Microsoft's Disk Cleanup one-week description is not a universal contract for arbitrary temp files. Keep it as research only.

### F-03 — “Not in use” is not a binary filesystem fact

**Severity:** High  
Treat sharing violations/access conflicts as Skip. A successful open does not prove semantic non-use. If residual risk cannot be accepted, defer/reject the category.

### F-04 — Same-object mutation must be specified

**Severity:** Critical  
A later path-based delete after closing a verification handle leaves a race window. Any future implementation must prove same-handle mutation on supported filesystems or skip.

### F-05 — Harness teardown is part of the attack surface

**Severity:** High  
Use a fixture-owned manifest; inspect without following reparse points; remove only verified fixture-owned entries; retain ACL recovery rights; leave the sandbox intact if identity cannot be proven.

### F-06 — Hosted CI is not the final safety environment

**Severity:** Medium  
Require disposable Windows 11 VM evidence before any future Cleaner implementation proposal.

## 3. Category disposition

| Category | Disposition | Reason |
|---|---|---|
| CAND-01 — current user's temp directory | **Deferred; excluded from 1.0.0** | Root discovery, ownership/ACL, redirection, logical-use risk and same-handle mutation unresolved. |
| CAND-02 — Eclipse SC-owned transient workspace | **Deferred / future-only** | No such data exists yet; do not create a cache solely to enable cleanup. |
| CAND-03 — third-party application temp data | **Rejected for 1.0.0** | No reliable universal ownership/retention contract. |

No category is approved for deletion.

## 4. Harness additions required

The harness specification tracks H-25 (teardown with injected reparse point), H-26 (teardown after sandbox parent replacement), H-27 (adversarial TMP/TEMP resolution), ACL fixture recovery rights and manifest-based teardown. These are specifications only; they are not implemented or passed.

## 5. Approval gates remaining

- [x] User confirms CAND-01 remains Deferred and all file cleanup/deletion is excluded from 1.0.0.
- [ ] User reviews and accepts the threat model, including limits of file-use detection and TOCTOU mitigation.
- [ ] User reviews and accepts the harness specification, especially fixture teardown.
- [ ] Exact temp-root policy is decided before any future category approval.
- [ ] Same-handle mutation design is prototyped only inside an approved isolated harness and independently reviewed.
- [ ] Disposable Windows 11 VM evidence is published.
- [ ] Only after these gates: a separate harness implementation proposal; no Cleaner production code until separately authorized.

## 6. Scope confirmation

This review adds documentation only. It does not add a test project, fixture code, Cleaner service, delete API, broker, SQLite provider, package or filesystem mutation. PR #3 remains Draft and must not be merged as product approval.
