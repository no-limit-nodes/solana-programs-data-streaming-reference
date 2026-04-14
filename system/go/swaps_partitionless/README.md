# Swaps (partitionless firehose) — Go

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.program.swaps-partitionless` — every DEX trade across all supported programs, normalized into a single `Swap` schema. Volume is 10+ events per second.

**Sample event:**
```json
{
  "signature": "Weggd...",
  "slot": "413125145",
  "tx_index": 869,
  "dex": "pumpswap",
  "trader": "FUFNBqwY...",
  "pool": "ANXLno...",
  "input_amount_decimal": "0.006754698",
  "output_amount_decimal": "7857.936215",
  "input_mint": "So111...112",
  "output_mint": "2kVteX5...pump",
  "net_sol": -0.008924836
}
```

Optional fields (may be absent on some DEXs): `direction`, `net_sol`, `is_atomic`. Model them as `*bool` / `*float64` or check `json.Unmarshal` → zero value carefully.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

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
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Uses checked-in generated stubs under `pb/` from `stream_service.proto`.
- Dials `stream-1.nln.clr3.org:443` with `grpc.WithTransportCredentials(credentials.NewTLS(...))`.
- Attaches the API key via `metadata.AppendToOutgoingContext(ctx, "x-api-key", key)`.
- Calls `client.Subscribe(ctx, &pb.SubscribeRequest{Topic: topic, Format: pb.OutputFormat_JSON})`.
- Loops `stream.Recv()` and `json.Unmarshal(msg.Payload, &s)` into a typed `Swap` struct with pointer fields for optionals.

See [`main.go`](./main.go) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```go
  if s.NetSol != nil && *s.NetSol < -10 {
      handle(s)
  }
  ```
  Or filter by DEX: `if s.Dex == "raydium_clmm" { ... }`
- **Reconnect on disconnect** — wrap `Subscribe` + `Recv` in a `for {}` with exponential backoff on non-`io.EOF` errors. `status.Code(err)`: `codes.Unauthenticated` terminal, `codes.Unavailable` retryable.
- **Multiple topics** — reuse the `*grpc.ClientConn` and run one goroutine per topic with its own `context.WithCancel`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — 10+/s fits a single goroutine. For complex handlers, forward parsed swaps onto a buffered channel and run worker goroutines.
- **Optional fields** — use pointer types (`*bool`, `*float64`) for `direction`, `net_sol`, `is_atomic`. They'll be `nil` when the field is absent in the JSON.
- **TLS / certs** — `credentials.NewTLS(&tls.Config{})` uses the system cert pool by default.
- **Error handling** — clean close returns `io.EOF`. Other errors surface as `*status.Status` — switch on `status.Code(err)`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps_partitionless/) | [JS](../../javascript/swaps_partitionless/) | [TS](../../typescript/swaps_partitionless/) | [Rust](../../rust/swaps_partitionless/) | Go | [C#](../../csharp/swaps_partitionless/) | [Java](../../java/swaps_partitionless/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | ✓ (you are here) | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
