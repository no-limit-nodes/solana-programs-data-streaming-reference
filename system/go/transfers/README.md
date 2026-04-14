# Transfers — Go

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.transfers` — every SOL and SPL token transfer network-wide. Volume is high: thousands of events per second at peak.

**Sample event:**
```json
{
  "signature": "5X1kRWv...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQc...",
  "to_wallet": "862wYuE...",
  "amount": "247727",
  "token_address": "So11111...1112",
  "instruction_index": 15
}
```

Full schema reference: [`docs/schemas.md#transferentry`](../../../docs/schemas.md#transferentry)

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
→ subscribing to prod.rpc.solana.system.transfers
slot=412837419  from=91yxXBrB..  to=D95hqxuP..  amount=253421410  mint=Dv3C2dxq..
slot=412837419  from=5jFQZMKR..  to=D95hqxuP..  amount=223629258  mint=Dv3C2dxq..
slot=412837419  from=AZ62Wm5b..  to=FsvkkTWJ..  amount=8248351  mint=solana..
slot=412837419  from=H1M9nKXU..  to=FsvkkTWJ..  amount=7958912  mint=solana..
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Uses checked-in generated stubs under `pb/` from `stream_service.proto`.
- Dials `stream-1.nln.clr3.org:443` with `grpc.WithTransportCredentials(credentials.NewTLS(...))`.
- Attaches the API key via `metadata.AppendToOutgoingContext(ctx, "x-api-key", key)`.
- Calls `client.Subscribe(ctx, &pb.SubscribeRequest{Topic: topic, Format: pb.OutputFormat_JSON})`.
- Loops `stream.Recv()` and `json.Unmarshal(msg.Payload, &t)` into a typed `TransferEntry` struct.

See [`main.go`](./main.go) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch a set of wallets, or ignore dust:
  ```go
  watch := map[string]struct{}{"H8wcjKfQc...": {}, "862wYuE...": {}}
  if _, ok := watch[t.FromWallet]; ok {
      handle(t)
  }
  ```
- **Reconnect on disconnect** — wrap `Subscribe` + `Recv` in a `for {}` with exponential backoff (`time.Sleep`) on non-`io.EOF` errors. `status.Code(err)`: `codes.Unauthenticated` is terminal, `codes.Unavailable` is retryable.
- **Multiple topics** — reuse the `*grpc.ClientConn` and run one goroutine per topic with its own `context.WithCancel`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — transfers is **high-volume** (thousands/s). `stream.Recv()` blocks. Use a buffered channel between the receive loop and your workers; drop on full-channel if lossy is acceptable, or size the buffer for peak bursts.
- **TLS / certs** — `credentials.NewTLS(&tls.Config{})` uses the system cert pool by default.
- **Error handling** — clean close returns `io.EOF`. Other errors surface as `*status.Status` — switch on `status.Code(err)` for `Canceled`, `Unauthenticated`, `Unavailable`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/transfers/) | [JS](../../javascript/transfers/) | [TS](../../typescript/transfers/) | [Rust](../../rust/transfers/) | Go | [C#](../../csharp/transfers/) | [Java](../../java/transfers/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | ✓ (you are here) | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
