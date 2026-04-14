# Transfers — TypeScript

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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
npm install

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
npm start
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

- Loads the `StreamService` proto with `@grpc/proto-loader` at startup.
- Opens a `grpc.credentials.createSsl()` channel to `stream-1.nln.clr3.org:443`.
- Attaches the API key as `x-api-key` metadata on the `Subscribe` call.
- Listens for `'data'` events on the returned stream.
- Parses each `payload` Buffer with `JSON.parse` into a typed `TransferEntry` interface.

See [`transfers.ts`](./transfers.ts) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch a set of wallets, or ignore dust:
  ```typescript
  interface TransferEntry {
    signature: string;
    slot: string;
    from_wallet: string;
    to_wallet: string;
    amount: string;
    token_address: string;
  }
  const WATCH = new Set(["H8wcjKfQc...", "862wYuE..."]);
  if (WATCH.has(t.from_wallet) || WATCH.has(t.to_wallet)) handle(t);
  ```
- **Reconnect on disconnect** — wrap subscribe in an `async function run()` that re-invokes itself on `'error'` / `'end'` with exponential backoff (100ms → 30s). `grpc-js` does not auto-reconnect server streams.
- **Multiple topics** — reuse the same `client` and call `client.Subscribe(...)` once per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — transfers is **high-volume** (thousands/s). `stream.on('data', ...)` does **not** pause when the listener is slow. Call `stream.pause()` when a bounded downstream queue fills and `stream.resume()` when it drains.
- **TLS / certs** — `grpc.credentials.createSsl()` uses the trust roots bundled with `@grpc/grpc-js`.
- **Error handling** — listen for `'error'` on the stream; `err.code` is a `grpc.status` enum. `UNAUTHENTICATED` (16) is terminal, `UNAVAILABLE` (14) is retryable.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/transfers/) | [JS](../../javascript/transfers/) | TypeScript | [Rust](../../rust/transfers/) | [Go](../../go/transfers/) | [C#](../../csharp/transfers/) | [Java](../../java/transfers/) |
|---|---|---|---|---|---|---|
| View → | View → | ✓ (you are here) | View → | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
