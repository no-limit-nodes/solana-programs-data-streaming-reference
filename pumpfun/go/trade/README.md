# PumpFun Trade — Go

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second.

**Sample event:**
```json
{
  "signature": "CmJ9asPr...",
  "mint": "HEXKjnmY...pump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pj...",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "fee": "3705070",
  "ix_name": "sell",
  "slot": "413125099"
}
```

`ix_name` may be absent on older events.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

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
-> subscribing to prod.rpc.solana.pumpfun.trade
slot=413130454  mint=Ein9bEvM..  user=55xhd5R2..  sol=462892715   tok=3290807482611    side=buy_exact_sol_in
slot=413130454  mint=HpcqkM5p..  user=HK3J9zTF..  sol=1145203228  tok=17021307054487   side=sell
slot=413130455  mint=2Usa8igY..  user=BwWK17cb..  sol=648654900   tok=15643387923546   side=buy
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Generated stubs in `pb/` (regenerate via `go generate ./...`).
- TLS via `credentials.NewTLS`; `x-api-key` attached with `metadata.AppendToOutgoingContext`.
- `tradeEvent` struct with string-typed number fields + an `IxName` tag.
- Graceful shutdown with `context.CancelFunc` + `signal.Notify`.

See [`main.go`](main.go) for the full source.

## Adapting this example

- **Parse amounts.** SOL amounts fit in `uint64`; parse with `strconv.ParseUint(ev.SolAmount, 10, 64)`. Watch reserves — they can be larger; use `math/big.Int` for aggregation.
- **Watchlist filter.**
  ```go
  watch := map[string]struct{}{"GgGz...": {}, "HK3J...": {}}
  if _, ok := watch[ev.User]; !ok { continue }
  ```
- **Save to Kafka / DB.** Push events into a buffered channel; a goroutine pool drains and batches writes.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.
- **Concurrent topics.** One `grpc.ClientConn`, many `Subscribe` calls across goroutines. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `stream.Recv()` blocks. Never process inline — push to a `chan event` (buffered) and consume from N workers. That gives you explicit backpressure.
- **Optional fields.** `ix_name` may be absent — `omitempty` and a fallback value in your render path handle this.
- **Error handling.** `io.EOF` for clean close; `ctx.Err() != nil` means your own cancel. Use `status.Code(err)` to match `codes.Unavailable` / `codes.Cancelled`.
- **Rate limits.** High-volume. Heavy workloads typically need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/trade/) | [View](../../javascript/trade/) | [View](../../typescript/trade/) | [View](../../rust/trade/) | you are here | [View](../../csharp/trade/) | [View](../../java/trade/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
