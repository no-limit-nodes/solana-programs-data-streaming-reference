# PumpFun Create — Go

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "symbol": "CAT",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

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
-> subscribing to prod.rpc.solana.pumpfun.create
slot=413130253  name=WE ALL EAT       symbol=LASTSUPPER  mint=gD3yeiki..  creator=AUZdBz58..
slot=413130261  name=UnstoppableLeak  symbol=unstopleak  mint=EBiPM8E6..  creator=9m8UjuXJ..
slot=413130266  name=crypto x         symbol= b          mint=6w8depGV..  creator=Fun8omY5..
slot=413130276  name=PATCHED METHOD   symbol=METHOD      mint=cfBE9Z5D..  creator=5ZDoj84t..
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Generated stubs live in the `pb/` folder (via `//go:generate protoc ...` — run `go generate ./...` if you regen).
- `google.golang.org/grpc` client, TLS via `credentials.NewTLS`.
- `x-api-key` attached with `metadata.AppendToOutgoingContext`.
- JSON decoded into a small `createEvent` struct; `encoding/json` handles the rest.
- Graceful shutdown: `signal.Notify` on SIGINT/SIGTERM, `context.CancelFunc` cancels the stream.

See [`main.go`](main.go) for the full source.

## Adapting this example

- **Widen the struct.** Add fields you need (`URI`, `BondingCurve`, reserves) and tag with `` `json:"..."` ``.
- **Filter client-side.**
  ```go
  if ev.Symbol == "" || ev.Name == "" { continue }
  ```
- **Save to Kafka / DB.** Send events into a buffered channel; consume from a worker goroutine. `chan createEvent` with `make(..., N)` gives you backpressure.
- **Reconnect on disconnect.** Wrap the `Subscribe` call in a loop with exponential backoff; the service always resumes from current.
- **Concurrent topics.** One `grpc.ClientConn`, many `Subscribe` calls across goroutines. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `stream.Recv()` blocks. If you process inline in the loop, your `Recv` doesn't get called until you're done. Push to a buffered channel and consume from goroutines.
- **Optional fields.** `token_program` and `is_mayhem_mode` may be absent — either add `omitempty` or use `json.RawMessage` for a looser parse.
- **Error handling.** `io.EOF` means clean close. Check `ctx.Err() != nil` after `Recv` to distinguish cancel vs real error. Retry on `codes.Unavailable`.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | [View](../../javascript/create/) | [View](../../typescript/create/) | [View](../../rust/create/) | you are here | [View](../../csharp/create/) | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
