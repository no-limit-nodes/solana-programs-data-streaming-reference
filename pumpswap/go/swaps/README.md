# PumpSwap Swaps — Go

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Go-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpswap` — every decoded swap on the PumpSwap AMM program, where PumpFun tokens trade after graduation. Volume runs ~5-10 swaps/s at peak.

**Sample event:**
```json
{"signature":"...","slot":"413095415","tx_index":720,"dex":"pumpswap","trader":"AWaD63Jg8...","pool":"FxyiyAxFf...","input_amount":"7591754643","output_amount":"5874421992039","direction":true,"input_mint":"So11...112","output_mint":"DgCbAU5J...","input_amount_decimal":"7.591754643","output_amount_decimal":"5874421.992039","input_decimals":9,"output_decimals":6,"net_sol":-7.591764643}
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

Stubs under `pb/` are pre-generated and checked in; regenerate with `go generate ./...` after editing `stream_service.proto`.

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134745  dex=pumpswap  trader=D6ypJPbH..  in=1.459291662     out=1510467.323170  net_sol=-1.459301662
slot=413134745  dex=pumpswap  trader=4L5zPGko..  in=1246297.524018  out=1.197224055     net_sol=1.197224055
slot=413134745  dex=pumpswap  trader=BRGtGjD5..  in=5.102461664     out=11458195.257688 net_sol=-5.102471664
slot=413134745  dex=pumpswap  trader=2TzhMLF2..  in=11471628.340866 out=5.078053545     net_sol=5.078053545
slot=413134745  dex=pumpswap  trader=2aQKpEcs..  in=24271.164809    out=0.066630509     net_sol=0.064415236
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443` with `credentials.NewTLS` + a `tls.Config` pinned to TLS 1.2+.
- Attaches the API key via `metadata.AppendToOutgoingContext(ctx, "x-api-key", apiKey)`.
- Calls `client.Subscribe(ctx, ...)` and loops on `stream.Recv()`.
- Each `msg.Payload` is `[]byte` of UTF-8 JSON — `json.Unmarshal` into a typed `swap` struct.
- A signal handler cancels the context on `SIGINT` / `SIGTERM`, which closes the server stream cleanly; the loop exits when `ctx.Err() != nil` or `err == io.EOF`.

See [`main.go`](./main.go) for the source.

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more:
  ```go
  if s.NetSol <= -10 {
      handle(s)
  }
  ```
- **Track a specific pool** — add `Pool string \`json:"pool"\`` to the struct, compare against a constant.
- **Compare against other DEXes** — pair with `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — wrap the `Subscribe` + recv loop in an outer `for` with exponential backoff on `codes.Unavailable`, cap at ~30s.

## Production considerations

- **Backpressure.** `stream.Recv()` blocks. For PumpSwap's ~5-10/s volume, fan out to workers via a buffered `chan swap` — one goroutine per Recv loop, a pool of goroutines consuming the channel. Cancel the shared `context.CancelFunc` to bring everything down together.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent. Declare them as pointers (`*bool`, `*float64`) in the struct so you can distinguish "missing" from "zero".
- **TLS.** `credentials.NewTLS(&tls.Config{MinVersion: tls.VersionTLS12})` uses the system trust store. Pin `MinVersion` to keep TLS 1.0/1.1 off the table.
- **Error handling.** Inspect `status.Code(err)` for `codes.Unauthenticated` (bad key), `codes.Unavailable` (transient), `codes.Canceled` (clean shutdown). `io.EOF` signals a normal stream end.
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps/) | [JS](../../javascript/swaps/) | [TS](../../typescript/swaps/) | [Rust](../../rust/swaps/) | Go | [C#](../../csharp/swaps/) | [Java](../../java/swaps/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | ✓ (you are here) | View → | View → |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/go/trade/)
- [PumpFun graduations](../../../pumpfun/go/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/go/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/go/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/go/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/go/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
