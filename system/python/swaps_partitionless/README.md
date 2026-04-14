# Swaps (partitionless firehose) — Python

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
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
  "input_amount": "6754698",
  "output_amount": "7857936215",
  "direction": true,
  "input_mint": "So111...112",
  "output_mint": "2kVteX5...pump",
  "input_amount_decimal": "0.006754698",
  "output_amount_decimal": "7857.936215",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.008924836
}
```

Optional fields (may be absent on some DEXs): `direction`, `net_sol`, `is_atomic`. This example handles them as nullable.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install dependencies
pip install grpcio grpcio-tools

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 swaps_partitionless.py
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles a minimal `StreamService` proto at startup (no checked-in stubs).
- Calls `Subscribe(topic=...)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — `json.loads` into a dict. `.get("net_sol")` to read the optional field safely.

See [`swaps_partitionless.py`](./swaps_partitionless.py) for the full source (~100 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```python
  net_sol = s.get("net_sol")
  if net_sol is not None and net_sol < -10:   # sold >10 SOL worth
      handle(s)
  ```
  Or filter by DEX: `if s["dex"] == "raydium_clmm": ...`
- **Reconnect on disconnect** — wrap the `for msg in stub.Subscribe(...)` loop in a `while True` with `time.sleep(backoff)` on `grpc.RpcError`. Double the backoff on each failure, cap at ~30s.
- **Multiple topics** — keep one `secure_channel`, call `stub.Subscribe(...)` once per topic, fan the iterators out onto threads or asyncio tasks. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — 10+ events/s with variable-sized Swap payloads. The inline `for` loop is usually fast enough, but push DB writes or HTTP calls onto `concurrent.futures.ThreadPoolExecutor` to keep the receive loop responsive. For even higher throughput, use `grpc.aio`.
- **Optional fields** — `direction`, `net_sol`, and `is_atomic` are absent on some DEXs. Always use `.get(key)` and `if x is not None:`.
- **TLS / certs** — `grpc.ssl_channel_credentials()` uses gRPC's bundled CA roots.
- **Error handling** — catch `grpc.RpcError`; inspect `.code()` for `UNAUTHENTICATED`, `UNAVAILABLE`, `CANCELLED`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| Python | [JS](../../javascript/swaps_partitionless/) | [TS](../../typescript/swaps_partitionless/) | [Rust](../../rust/swaps_partitionless/) | [Go](../../go/swaps_partitionless/) | [C#](../../csharp/swaps_partitionless/) | [Java](../../java/swaps_partitionless/) |
|---|---|---|---|---|---|---|
| ✓ (you are here) | View → | View → | View → | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
