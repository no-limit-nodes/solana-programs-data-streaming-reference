# Meteora DLMM Swaps — Go

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_dlmm` — every swap on Meteora's Dynamic Liquidity Market Maker, the flagship high-volume DEX.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135049",
  "tx_index": 3,
  "dex": "meteora_dlmm",
  "trader": "HQE876dG...",
  "pool": "...",
  "input_amount": "49400000",
  "output_amount": "9527",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.049400",
  "output_amount_decimal": "0.000009527",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -5.001e-06
}
```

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

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=<nil>
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `google.golang.org/grpc` with `credentials.NewTLS(&tls.Config{})` for TLS to `stream-1.nln.clr3.org:443`.
- `x-api-key` attached via `metadata.NewOutgoingContext`.
- Generated stubs live under [`pb/`](./pb/); regenerate with `protoc --go_out=pb --go-grpc_out=pb stream_service.proto`.
- Reads the stream with `stream.Recv()` in a loop. A `context.CancelFunc` tied to `signal.Notify` terminates the RPC on `SIGINT`.
- Decodes each `payload` (UTF-8 JSON) into a typed `SwapEvent` struct via `encoding/json`.

See [`main.go`](./main.go) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if swap.NetSol != nil && *swap.NetSol < -10 { ... }`
- **Track a single pool:** `if swap.Pool == "<pool address>" { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/go/clmm_swaps/), [`orca/`](../../../orca/go/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/go/swaps/).
- **Reconnect:** on `io.EOF` or non-`Canceled` `status.Code`, reconnect with exponential backoff.

## Production considerations

- **Backpressure:** `stream.Recv()` blocks — forward into a buffered channel with a fixed capacity and measure `len(ch)`.
- **Optional fields:** `direction`, `net_sol`, `is_atomic` are `*T` in the struct — check for `nil`.
- **TLS:** a zero-value `tls.Config` uses the system trust store.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/dlmm_swaps/) | [✓ JS](../../javascript/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/go/swaps/) · [raydium clmm](../../../raydium/go/clmm_swaps/) · [orca whirlpool](../../../orca/go/whirlpool_swaps/) · [cross-DEX firehose](../../../system/go/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
