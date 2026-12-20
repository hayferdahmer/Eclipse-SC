# ADR-0002: On-demand privileged broker

- Status: Proposed
- Date: 2026-12-20

## Context
Some future system operations may require elevation. Running the whole UI elevated unnecessarily exposes every UI/parser path to admin privileges.

## Decision proposal
Desktop runs unelevated. For a specific operation requiring elevation, launch a minimal broker through UAC. Communicate over local named pipe with restrictive ACL and a versioned typed allowlist. Broker performs one bounded operation and exits. No permanent Windows service in 1.0.0.

## Alternatives
Always-elevated UI rejected. Permanent service deferred. Arbitrary PowerShell/cmd invocation prohibited. If no v1 feature requires elevation, do not ship the broker executable yet.

## Consequences
Each privileged handler needs validation, authorization, negative tests and rollback evidence. IPC failures fail closed.
