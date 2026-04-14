# PumpSwap Swaps — TypeScript

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
npm start
```

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134742  dex=pumpswap  trader=yyYx8k8a..  in=4.738186        out=0.000077350   net_sol=0.00007735
slot=413134742  dex=pumpswap  trader=HZu9uLwf..  in=925649.634432   out=0.053324632   net_sol=0.053319632
slot=413134742  dex=pumpswap  trader=2ZD1Mgkf..  in=259837.072185   out=0.698137318   net_sol=0.693702657
slot=413134742  dex=pumpswap  trader=MRiYA4oN..  in=0.690541364     out=254198.594820 net_sol=-0.001714697
slot=413134742  dex=pumpswap  trader=FAmiCFPT..  in=153375.999456   out=0.303832316   net_sol=0.305891396
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443` via `@grpc/grpc-js`.
- Loads the `StreamService` proto with `@grpc/proto-loader` (`longs: String` so `slot` and `offset` keep int64 precision).
- Typed `SwapPayload` interface documents every field at the type level — including the optional `direction`, `net_sol`, and `is_atomic`.
- Attaches the API key via `grpc.Metadata`'s `x-api-key` header.
- Subscribes with `{ topic, format: 'JSON' }` and parses each `msg.payload` (a `Buffer`) as `SwapPayload`.

See [`swaps.ts`](./swaps.ts) for the source (~130 lines).

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more:
  ```ts
  stream.on('data', (msg: SubscribeResponse) => {
    const swap = JSON.parse(msg.payload.toString('utf8')) as SwapPayload;
    if (swap.net_sol !== undefined && swap.net_sol <= -10) handle(swap);
  });
  ```
- **Track a specific pool** — `if (swap.pool === 'FxyiyAxFf...') { ... }`
- **Compare against other DEXes** — pair with `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — re-open the stream inside a `setTimeout` loop with exponential backoff on `error`, cap at ~30s.

## Production considerations

- **Backpressure.** `@grpc/grpc-js` exposes the subscribe result as a Node `Readable`. For very high-volume downstreams, pipe through a transform, or call `stream.pause()` when your write buffer fills and `stream.resume()` when it drains. Never block the event loop in `.on('data')`.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` are `?:` in the `SwapPayload` interface — the compiler forces you to guard before arithmetic.
- **TLS.** `grpc.credentials.createSsl()` with no args uses Node's system trust store.
- **Error handling.** Listen on `'error'`; check `err.code` for `UNAUTHENTICATED` (16), `UNAVAILABLE` (14), `CANCELLED` (1).
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps/) | [JS](../../javascript/swaps/) | TypeScript | [Rust](../../rust/swaps/) | [Go](../../go/swaps/) | [C#](../../csharp/swaps/) | [Java](../../java/swaps/) |
|---|---|---|---|---|---|---|
| View → | View → | ✓ (you are here) | View → | View → | View → | View → |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/typescript/trade/)
- [PumpFun graduations](../../../pumpfun/typescript/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/typescript/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/typescript/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/typescript/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/typescript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
