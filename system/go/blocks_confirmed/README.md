# Confirmed Blocks — Go

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.blocks-confirmed` — one message per confirmed Solana slot, ~2-3 per second.

**Sample event:**
```json
{"slot": "413130534", "tx_count": "1101"}
```

Full schema reference: [`docs/schemas.md#block`](../../../docs/schemas.md#block)

## Quickstart

```bash
# 1. Install dependencies
go mod tidy

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
go run .
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Uses checked-in generated stubs under `pb/` from `stream_service.proto`.
- Dials `stream-1.nln.clr3.org:443` with `grpc.WithTransportCredentials(credentials.NewTLS(...))`.
- Attaches the API key via `metadata.AppendToOutgoingContext(ctx, "x-api-key", key)`.
- Calls `client.Subscribe(ctx, &pb.SubscribeRequest{Topic: topic, Format: pb.OutputFormat_JSON})`.
- Loops `stream.Recv()` and `json.Unmarshal(msg.Payload, &block)` into a typed struct.

See [`main.go`](./main.go) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```go
  if n, _ := strconv.Atoi(block.TxCount); n >= 2000 {
      handle(block)
  }
  ```
- **Reconnect on disconnect** — wrap the `Subscribe` + `Recv` loop in a `for {}` with exponential backoff (`time.Sleep`) on non-`io.EOF` errors. Use `status.Code(err)` to distinguish `codes.Unauthenticated` (terminal) from `codes.Unavailable` (retryable).
- **Multiple topics** — reuse the `*grpc.ClientConn` and run one goroutine per topic, each with its own `context.WithCancel`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — `stream.Recv()` blocks; push slow work onto a buffered channel + worker goroutines, or drop on full-channel if lossy is acceptable.
- **TLS / certs** — `credentials.NewTLS(&tls.Config{})` uses the system cert pool by default. No bundle needed on standard Linux / macOS / Windows.
- **Error handling** — clean close returns `io.EOF` from `Recv`. Other errors surface as `*status.Status` — switch on `status.Code(err)` for `Canceled`, `Unauthenticated`, `Unavailable`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/blocks_confirmed/) | [JS](../../javascript/blocks_confirmed/) | [TS](../../typescript/blocks_confirmed/) | [Rust](../../rust/blocks_confirmed/) | Go | [C#](../../csharp/blocks_confirmed/) | [Java](../../java/blocks_confirmed/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | ✓ (you are here) | View → | View → |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
