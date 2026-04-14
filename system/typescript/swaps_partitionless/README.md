# Swaps (partitionless firehose) — TypeScript

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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

Optional fields (may be absent on some DEXs): `direction?: boolean`, `net_sol?: number`, `is_atomic?: boolean`.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install dependencies
npm install

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
npm start
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Loads the `StreamService` proto with `@grpc/proto-loader` at startup.
- Creates a `grpc.credentials.createSsl()` channel to `stream-1.nln.clr3.org:443`.
- Attaches the API key as `x-api-key` metadata on the `Subscribe` call.
- Listens for `'data'` events on the returned stream.
- Parses each `payload` Buffer with `JSON.parse` into a typed `Swap` interface. Optional fields are declared `?` in the interface.

See [`swaps_partitionless.ts`](./swaps_partitionless.ts) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```typescript
  interface Swap {
    dex: string; trader: string; pool: string;
    input_amount_decimal: string; output_amount_decimal: string;
    direction?: boolean; net_sol?: number; is_atomic?: boolean;
  }
  if (s.net_sol != null && s.net_sol < -10) handle(s);
  ```
  Or filter by DEX: `if (s.dex === "raydium_clmm") ...`
- **Reconnect on disconnect** — wrap subscribe in an `async function run()` that re-invokes itself on `'error'` / `'end'` with exponential backoff (100ms → 30s).
- **Multiple topics** — reuse the same `client` and call `client.Subscribe(...)` once per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — 10+ events/s is comfortable for a single Node event loop. If you're aggregating across this + transfers, use `stream.pause()` / `stream.resume()` around a bounded downstream queue.
- **Optional fields** — declare `direction`, `net_sol`, `is_atomic` as optional in your interface and check with `!= null` (or `?? fallback`).
- **TLS / certs** — `grpc.credentials.createSsl()` uses the trust roots bundled with `@grpc/grpc-js`.
- **Error handling** — listen for `'error'` on the stream; `err.code` is a `grpc.status` enum. `UNAUTHENTICATED` (16) is terminal, `UNAVAILABLE` (14) is retryable.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps_partitionless/) | [JS](../../javascript/swaps_partitionless/) | TypeScript | [Rust](../../rust/swaps_partitionless/) | [Go](../../go/swaps_partitionless/) | [C#](../../csharp/swaps_partitionless/) | [Java](../../java/swaps_partitionless/) |
|---|---|---|---|---|---|---|
| View → | View → | ✓ (you are here) | View → | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
