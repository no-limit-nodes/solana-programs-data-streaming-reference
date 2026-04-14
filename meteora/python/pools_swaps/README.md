# Meteora Pools Swaps — Python

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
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
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 pools_swaps.py
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends your API key via `x-api-key` call metadata.
- Subscribes with `format=JSON`; each `SubscribeResponse.payload` is UTF-8 JSON bytes.
- Iterates the server stream with a blocking `for` loop — `SIGINT` cancels cleanly.
- Inlines the `.proto` and compiles stubs at startup so the script is single-file.

See [`pools_swaps.py`](./pools_swaps.py) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if swap.get("net_sol", 0) < -10: ...`
- **Track a single pool:** `if swap["pool"] == "<pool address>": ...`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/python/clmm_swaps/), [`orca/`](../../../orca/python/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/python/swaps/).
- **Reconnect:** wrap the `Subscribe` call in a retry loop with exponential backoff on `grpc.RpcError`.

## Production considerations

- **Backpressure:** the blocking `for msg in stub.Subscribe(...)` loop naturally applies backpressure. If you forward to a queue, use an `asyncio.Queue` or a `multiprocessing.Queue` and measure lag.
- **Optional fields:** `direction`, `net_sol`, `is_atomic` may be absent — the example uses `.get()` with defaults.
- **TLS:** `grpc.ssl_channel_credentials()` uses the system trust store. No cert pinning required.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ JS](../../javascript/pools_swaps/) | [✓ TS](../../typescript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ Go](../../go/pools_swaps/) | [✓ C#](../../csharp/pools_swaps/) | [✓ Java](../../java/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/python/swaps/) · [raydium clmm](../../../raydium/python/clmm_swaps/) · [orca whirlpool](../../../orca/python/whirlpool_swaps/) · [cross-DEX firehose](../../../system/python/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
