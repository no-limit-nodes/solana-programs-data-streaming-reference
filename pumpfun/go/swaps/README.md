# PumpFun Swaps (normalized) — Go

> Stream PumpFun curve trades as unified `Swap` events — same shape as Raydium, Orca, Meteora, and PumpSwap. One normalizer for all DEXes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpfun` — PumpFun curve trades reshaped into the standard `Swap` envelope used across this repo. High volume.

**Sample event:**
```json
{
  "signature": "5nYZg...",
  "slot": "413134509",
  "tx_index": 88,
  "dex": "pumpfun",
  "trader": "8gQGv878...",
  "pool": "8J5Yt9Qy5...",
  "input_mint": "HEXKjnmY...pump",
  "output_mint": "So11111111111111111111111111111111111111112",
  "input_amount_decimal": "2035882.648929",
  "output_amount_decimal": "0.098643439",
  "input_decimals": 6,
  "output_decimals": 9,
  "direction": "sell",
  "net_sol": 0.097305395
}
```

`direction`, `net_sol`, and `is_atomic` are optional.

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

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
-> subscribing to prod.mat.solana.program.swaps.pumpfun
slot=413134509  dex=pumpfun  trader=8gQGv878..  in=2035882.648929   out=0.098643439  net_sol=0.097305395
slot=413134509  dex=pumpfun  trader=BwWK17cb..  in=1412843.623124   out=0.012974320  net_sol=0.01297432
slot=413134510  dex=pumpfun  trader=6aXFYXbF..  in=14567675.419377  out=0.458464592  net_sol=0.444644139
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Generated stubs in `pb/` (regenerate via `go generate ./...`).
- TLS via `credentials.NewTLS`; `x-api-key` attached with `metadata.AppendToOutgoingContext`.
- `swapEvent` struct uses `omitempty` + pointer types on the three optional fields.
- Graceful shutdown with `context.CancelFunc` + `signal.Notify`.

See [`main.go`](main.go) for the full source.

## Adapting this example

- **Unify all DEXes.** Open one `grpc.ClientConn`, fan out to many `Subscribe(...)` goroutines — every swap topic emits the same shape. One decoder, one writer.
- **Filter by mint.**
  ```go
  if ev.InputMint != target && ev.OutputMint != target { continue }
  ```
- **Leaderboards.** Aggregate `net_sol` by `trader` in a `map[string]float64`. `net_sol` is already in SOL.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. Push events into a buffered channel, consume from N workers. The buffer capacity *is* your backpressure.
- **Optional fields.** `direction`, `net_sol`, `is_atomic` are optional — use pointer types or `json.Number` and check for nil before use.
- **Error handling.** `io.EOF` for clean close; `status.Code(err) == codes.Unavailable` for retry. `codes.Cancelled` is expected on shutdown.
- **Rate limits.** High-volume. Production aggregators usually need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/swaps/) | [View](../../javascript/swaps/) | [View](../../typescript/swaps/) | [View](../../rust/swaps/) | you are here | [View](../../csharp/swaps/) | [View](../../java/swaps/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells (raw)
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
