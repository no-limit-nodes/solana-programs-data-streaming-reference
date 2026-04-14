# PumpFun Graduate — Go

> Stream PumpFun graduations (bonding curve -> AMM pool migrations) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.graduate` — one `GraduateEvent` each time a token fills its bonding curve and migrates liquidity to an AMM pool. Low volume (~1-5/min).

**Sample event:**
```json
{
  "signature": "2KC4WvYu...",
  "slot": "413125125",
  "tx_index": 563,
  "user": "9C4nRvh...",
  "mint": "8NU1NGvb...pump",
  "mint_amount": "206900000000000",
  "sol_amount": "84990359081",
  "pool_migration_fee": "15000001",
  "bonding_curve": "8W7Dc26w...",
  "timestamp": "1776154480",
  "pool": "rEkeVSg4s..."
}
```

Full schema: [`docs/schemas.md#graduateevent`](../../../docs/schemas.md#graduateevent)

## Quickstart

```bash
# 1. Install
go mod tidy

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
go run .
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.graduate
slot=413128440  mint=8NU1NGvb..  pool=rEkeVSg4..  sol=84990359081
slot=413129117  mint=7kFmQxRu..  pool=5aZt1KkT..  sol=85001238410
```

<!-- no live sample captured this run; values from schema reference -->

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Generated stubs in `pb/` (regenerate via `go generate ./...`).
- TLS via `credentials.NewTLS`; `x-api-key` attached with `metadata.AppendToOutgoingContext`.
- `graduateEvent` struct decoded via `encoding/json`.
- Graceful shutdown with `context.CancelFunc` + `signal.Notify`.

See [`main.go`](main.go) for the full source.

## Adapting this example

- **Filter on graduation size.**
  ```go
  n, _ := strconv.ParseUint(ev.SolAmount, 10, 64)
  if n < 90_000_000_000 { continue }
  ```
- **Fire a webhook.** At 1-5/min, a direct `http.Post(...)` in the loop is fine.
- **Chain with AMM swaps.** Use `ev.Pool` to open a post-graduation subscription on PumpSwap / Raydium.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** Volume is tiny; inline processing is fine. Still, keep blocking work out of the `Recv` loop if you add anything heavier.
- **Optional fields.** Core fields usually present; use `omitempty` on optional string fields.
- **Error handling.** `io.EOF` for clean close; `ctx.Err() != nil` means your own cancel. Match `codes.Unavailable` for retry.
- **Rate limits.** Free tier is plenty. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/graduate/) | [View](../../javascript/graduate/) | [View](../../typescript/graduate/) | [View](../../rust/graduate/) | you are here | [View](../../csharp/graduate/) | [View](../../java/graduate/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
