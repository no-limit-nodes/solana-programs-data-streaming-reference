# Meteora DLMM Swaps — Python

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_dlmm` — every swap on Meteora's Dynamic Liquidity Market Maker, the flagship high-volume DEX.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135049",
  "tx_index": 3,
  "dex": "meteora_dlmm",
  "trader": "HQE876dG...",
  "pool": "...",
  "input_amount": "49400000",
  "output_amount": "9527",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.049400",
  "output_amount_decimal": "0.000009527",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -5.001e-06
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
python3 dlmm_swaps.py
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=None
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends your API key via `x-api-key` call metadata.
- Subscribes with `format=JSON`; each `SubscribeResponse.payload` is UTF-8 JSON bytes.
- Iterates the server stream with a blocking `for` loop — `SIGINT` cancels cleanly.
- Inlines the `.proto` and compiles stubs at startup so the script is single-file.

See [`dlmm_swaps.py`](./dlmm_swaps.py) for the source.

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

| [✓ JS](../../javascript/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/python/swaps/) · [raydium clmm](../../../raydium/python/clmm_swaps/) · [orca whirlpool](../../../orca/python/whirlpool_swaps/) · [cross-DEX firehose](../../../system/python/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
