# Meteora DAMM Swaps — Go

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_damm` — every swap on Meteora's Dynamic AMM program (the newer DAMM).

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135059",
  "tx_index": 1,
  "dex": "meteora_damm",
  "trader": "HSoF9swX...",
  "pool": "...",
  "input_amount": "409286905",
  "output_amount": "78759145335",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.409286905",
  "output_amount_decimal": "78759.145335",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.409292905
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
→ subscribing to prod.mat.solana.program.swaps.meteora_damm
slot=413135059  dex=meteora_damm  trader=HSoF9swX..  in=0.409286905  out=78759.145335  net_sol=-0.409292905
slot=413135059  dex=meteora_damm  trader=4zBew2bz..  in=98.385218  out=0.000099900  net_sol=9.449e-05
slot=413135059  dex=meteora_damm  trader=DgVycycX..  in=8414.683250  out=0.006995835  net_sol=0.006990425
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

| [✓ Python](../../python/damm_swaps/) | [✓ JS](../../javascript/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Rust](../../rust/damm_swaps/) | [✓ C#](../../csharp/damm_swaps/) | [✓ Java](../../java/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/go/swaps/) · [raydium clmm](../../../raydium/go/clmm_swaps/) · [orca whirlpool](../../../orca/go/whirlpool_swaps/) · [cross-DEX firehose](../../../system/go/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
