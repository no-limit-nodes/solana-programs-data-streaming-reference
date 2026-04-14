# Orca Whirlpool Swaps — Go

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413134988",
  "tx_index": 12,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "26640392",
  "output_amount": "2952167604",
  "input_amount_decimal": "26.640392",
  "output_amount_decimal": "2952.167604",
  "input_decimals": 6,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -6.12e-06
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
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413134988  dex=orca_whirlpool  trader=2Z5h1o9y..  in=26.640392  out=2952.167604  net_sol=-6.12e-06
slot=413134988  dex=orca_whirlpool  trader=HyKbc1vU..  in=0.009191218  out=0.792697  net_sol=0
slot=413134989  dex=orca_whirlpool  trader=FkaLnX17..  in=1579.508509  out=3.849020385  net_sol=-1.0397e-05
slot=413134990  dex=orca_whirlpool  trader=DJNtGuBG..  in=261.209020  out=0.636488767  net_sol=0
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `stream_service.proto` lives alongside `main.go`; the `//go:generate` line
  regenerates the `pb/` package from it via `protoc-gen-go` and
  `protoc-gen-go-grpc`. The committed `pb/` directory means `go run .` works
  without any `protoc` toolchain installed.
- Opens a TLS channel with `credentials.NewTLS(&tls.Config{MinVersion: TLS12})`
  to `stream-1.nln.clr3.org:443`.
- Attaches `NLN_API_KEY` as `x-api-key` metadata on the outbound context via
  `metadata.AppendToOutgoingContext`; cancelling the context closes the stream.
- Requests `OutputFormat_JSON`; each `SubscribeResponse.Payload` is UTF-8 JSON
  bytes that `json.Unmarshal` decodes into the local `swap` struct.
- A goroutine listens for `SIGINT` / `SIGTERM` and cancels the context so
  `stream.Recv()` returns cleanly.

See [`main.go`](main.go) for the source.

## Adapting this example

- **Filter whales:** `strconv.ParseFloat(s.InputAmountDecimal, 64)` then compare.
- **Track a pool:** add `Pool string \`json:"pool"\`` to `swap` and compare.
- **Cross-DEX arb:** pair with [`raydium/go/clmm_swaps`](../../../raydium/go/clmm_swaps/)
  and [`meteora/go/dlmm_swaps`](../../../meteora/go/dlmm_swaps/) for
  CLMM-to-CLMM opportunities.
- **Reconnect:** wrap the subscribe loop in a `for` with exponential backoff on
  `stream.Recv()` errors other than `context.Canceled`.

## Production considerations

- **Backpressure:** `stream.Recv()` is a pull model — throttle naturally by
  handing decoded events to a buffered channel (`make(chan swap, N)`) consumed
  by workers. If the channel fills, `Recv` stalls and the server stops sending.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` are absent on
  some events; the local `swap` struct types `NetSol` as `float64` so missing
  values decode to zero (the example prints that as `net_sol=0`). Use
  `*float64` if you need to distinguish absent from zero.
- **TLS:** the default `tls.Config{}` uses the system trust store; pin
  `MinVersion: tls.VersionTLS12` as shown.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [JavaScript](../../javascript/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/go/clmm_swaps/)
- [Meteora DLMM](../../../meteora/go/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/go/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
