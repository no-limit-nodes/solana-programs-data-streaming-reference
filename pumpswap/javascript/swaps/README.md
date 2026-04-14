# PumpSwap Swaps — JavaScript

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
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
node swaps.js
```

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134736  dex=pumpswap  trader=4NaVsspc..  in=7.064634508     out=2394445.971750  net_sol=-7.064644508
slot=413134736  dex=pumpswap  trader=AVJAYWAD..  in=4155613.946350  out=12.157306392    net_sol=12.157306392
slot=413134736  dex=pumpswap  trader=DmcxZpgb..  in=6.820895341     out=4745913.734838  net_sol=-6.820905341
slot=413134736  dex=pumpswap  trader=63e27wac..  in=4800378.269361  out=6.857529587     net_sol=6.857529587
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443` via `@grpc/grpc-js`.
- Loads the `StreamService` proto at startup with `@grpc/proto-loader` (`longs: String` so `slot` and `offset` keep int64 precision).
- Attaches the API key via `grpc.Metadata`'s `x-api-key` header.
- Subscribes with `{ topic, format: 'JSON' }` and receives a Node `Readable` stream of `SubscribeResponse` messages.
- Each `msg.payload` is a Node `Buffer` of UTF-8 JSON — `JSON.parse` it and go.

See [`swaps.js`](./swaps.js) for the source (~100 lines).

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more:
  ```js
  stream.on('data', (msg) => {
    const swap = JSON.parse(msg.payload.toString('utf8'));
    if (typeof swap.net_sol === 'number' && swap.net_sol <= -10) handle(swap);
  });
  ```
- **Track a specific pool** — `if (swap.pool === 'FxyiyAxFf...') { ... }`
- **Compare against other DEXes** — pair with `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — re-open the stream inside a `setTimeout` loop with exponential backoff on `error`, cap at ~30s.

## Production considerations

- **Backpressure.** `@grpc/grpc-js` exposes the subscribe result as a Node `Readable`. For very high-volume downstreams, pipe through a transform, or call `stream.pause()` when your write buffer fills and `stream.resume()` when it drains. Avoid blocking the event loop in `.on('data')`.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent — guard with `typeof swap.net_sol === 'number'` before arithmetic.
- **TLS.** `grpc.credentials.createSsl()` with no args uses Node's system trust store.
- **Error handling.** Listen on `'error'`; check `err.code` for `UNAUTHENTICATED` (16), `UNAVAILABLE` (14), `CANCELLED` (1).
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps/) | JavaScript | [TS](../../typescript/swaps/) | [Rust](../../rust/swaps/) | [Go](../../go/swaps/) | [C#](../../csharp/swaps/) | [Java](../../java/swaps/) |
|---|---|---|---|---|---|---|
| View → | ✓ (you are here) | View → | View → | View → | View → | View → |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/javascript/trade/)
- [PumpFun graduations](../../../pumpfun/javascript/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/javascript/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/javascript/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/javascript/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/javascript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
