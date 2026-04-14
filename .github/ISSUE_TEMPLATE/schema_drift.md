---
name: Schema drift
about: A live payload doesn't match what docs/schemas.md says
title: "[schema] <topic>: <field> is <observed> (docs say <expected>)"
labels: schema-drift, needs-verification
---

**Topic**

`prod.rpc.solana.<topic>`

**Sample payload (live)**

Redact wallets or sigs if you want.

```json
<paste fresh sample>
```

**Docs anchor**

Link to the offending row in [`docs/schemas.md`](../blob/main/docs/schemas.md).

**Observed vs documented**

| Field | Docs say | Wire says |
|---|---|---|
| `<field>` | `<type>` | `<actual type>` |

**When you captured this**

UTC timestamp of the capture. The streaming service changes occasionally — timestamps help us decide if this is a new change or historical drift.
