# PumpFun Transaction — Go

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.transaction` — one `PumpfunTransaction` per on-chain tx touching the PumpFun program. Volume is 100+ events/second. **Every field is optional** — pair with your own instruction decoder.

**Sample event:**
```json
{
  "signature": "2yB1YyV2...",
  "slot": "412221650",
  "tx_index": 1135,
  "first_signer": "DwQB2B5x...",
  "num_signers": 1,
  "compute_unit_limit": "300000",
  "compute_unit_price": "0",
  "priority_fee": "0",
  "is_inner_instruction": true,
  "ix_count": 3,
  "iix_count": 10,
  "unique_programs": "..."
}
```

Full schema: [`docs/schemas.md#pumpfuntransaction`](../../../docs/schemas.md#pumpfuntransaction)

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
-> subscribing to prod.rpc.solana.pumpfun.transaction
slot=413130695  sig=4hDaqLqXcXZY..  signer=C7HxZfXE..  ixs=5/3   cu_limit=78000
slot=413130695  sig=2jP6RfmbtuTP..  signer=s7epdqiF..  ixs=4/6   cu_limit=120000
slot=413130695  sig=4XRDZHhypdX8..  signer=BASiC2AX..  ixs=6/4   cu_limit=240000
slot=413130696  sig=4TPQ4rfDmtb2..  signer=6D2YZukV..  ixs=5/14  cu_limit=150000
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Generated stubs in `pb/` (regenerate via `go generate ./...`).
- TLS via `credentials.NewTLS`; `x-api-key` attached with `metadata.AppendToOutgoingContext`.
- Every field on the `txEvent` struct uses pointer types (e.g. `*string`) so absence vs. zero is distinguishable.
- Helpers render `nil` fields as `-` in the log line.
- Graceful shutdown with `context.CancelFunc` + `signal.Notify`.

See [`main.go`](main.go) for the full source.

## Adapting this example

- **Cheap filter before decode.** Skip txs with small CU limits or the wrong signer before you pay for a `getTransaction` + Anchor decode.
- **Fee analytics.** Histogram `priority_fee` / `compute_unit_price` — parse with `strconv.ParseUint`, aggregate with `math/big.Int` if you roll up.
- **Save to Kafka / DB.** Buffered channel + worker pool; measure p99 ingestion latency.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. `stream.Recv()` blocks — push into a buffered channel and consume from goroutines. The channel capacity *is* your backpressure.
- **Optional fields.** **All fields are optional.** Pointer-typed struct fields (`*string`, `*int64`) make absence explicit. Never blindly deref without a nil check.
- **Error handling.** `io.EOF` for clean close; `ctx.Err() != nil` for your own cancel. Match `codes.Unavailable` for retry.
- **Rate limits.** Highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/transaction/) | [View](../../javascript/transaction/) | [View](../../typescript/transaction/) | [View](../../rust/transaction/) | you are here | [View](../../csharp/transaction/) | [View](../../java/transaction/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
