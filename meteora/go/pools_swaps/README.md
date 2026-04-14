# Meteora Pools Swaps — Go

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_pools` — every swap on Meteora's classic constant-product Pools program (low-volume legacy).

**Sample event:**

<!-- pools_swaps is sparse; live sample not captured -->

```json
{
  "signature": "...",
  "slot": "...",
  "tx_index": 0,
  "dex": "meteora_pools",
  "trader": "...",
  "pool": "...",
  "input_amount": "...",
  "output_amount": "...",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "...",
  "output_amount_decimal": "...",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.3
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
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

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

| [✓ Python](../../python/pools_swaps/) | [✓ JS](../../javascript/pools_swaps/) | [✓ TS](../../typescript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ C#](../../csharp/pools_swaps/) | [✓ Java](../../java/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/go/swaps/) · [raydium clmm](../../../raydium/go/clmm_swaps/) · [orca whirlpool](../../../orca/go/whirlpool_swaps/) · [cross-DEX firehose](../../../system/go/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
