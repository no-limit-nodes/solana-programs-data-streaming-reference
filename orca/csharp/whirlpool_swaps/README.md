# Orca Whirlpool Swaps — C#

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135121",
  "tx_index": 3,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "99900000",
  "output_amount": "70938664",
  "input_amount_decimal": "99.900000",
  "output_amount_decimal": "70.938664",
  "input_decimals": 6,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -5.592e-06
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install — handled by dotnet on first build

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
dotnet run
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413135121  dex=orca_whirlpool  trader=7W2LkrZ1..  in=99.900000  out=70.938664  net_sol=-5.592E-06
slot=413135122  dex=orca_whirlpool  trader=kNRxMHMa..  in=0.009919  out=1.2421  net_sol=-5.084E-06
slot=413135122  dex=orca_whirlpool  trader=7HkzG4LY..  in=0.005657  out=0.008607  net_sol=
slot=413135124  dex=orca_whirlpool  trader=BjVanGXA..  in=0.384074140  out=42.135134  net_sol=
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `WhirlpoolSwaps.csproj` points `<Protobuf Include="stream_service.proto" />`
  at the local `.proto`; the build generates client + message types under the
  `Nln.Stream.V1` namespace.
- Opens a TLS channel with `GrpcChannel.ForAddress("https://...")` —
  `Grpc.Net.Client` handles ALPN + HTTP/2 + the system certificate store.
- Passes `NLN_API_KEY` as `x-api-key` in a `Grpc.Core.Metadata` collection on
  the call.
- Requests `OutputFormat.Json`; each `msg.Payload.Span` is UTF-8 JSON bytes,
  deserialized into the `Swap` record with `System.Text.Json`.
- Consumes the stream with `await foreach (var msg in call.ResponseStream
  .ReadAllAsync(cts.Token))`, and a `CancelKeyPress` handler triggers the
  `CancellationTokenSource` on Ctrl+C.

See [`Program.cs`](Program.cs) for the source.

## Adapting this example

- **Filter whales:** `if (double.TryParse(swap.input_amount_decimal, out var v)
  && v > 1.0) { ... }`.
- **Track a pool:** add `pool` to the `Swap` record and compare.
- **Cross-DEX arb:** pair with [`raydium/csharp/clmm_swaps`](../../../raydium/csharp/clmm_swaps/)
  and [`meteora/csharp/dlmm_swaps`](../../../meteora/csharp/dlmm_swaps/) for
  CLMM-to-CLMM opportunities.
- **Reconnect:** wrap the `await foreach` in a loop that catches `RpcException`
  (anything other than `StatusCode.Cancelled`) and sleeps with exponential
  backoff before retrying.

## Production considerations

- **Backpressure:** `await foreach` on `ResponseStream.ReadAllAsync(token)`
  drains one message at a time; slow consumer work inside the loop naturally
  slows the server. Catch `RpcException` for transport errors and
  `OperationCanceledException` for graceful shutdown via the linked token.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` may be absent;
  the `Swap` record types `net_sol` as `double?` so missing values are `null`
  and print as an empty string (see the trailing `net_sol=` lines above).
- **TLS:** `GrpcChannel.ForAddress` uses the OS certificate store by default
  via `SocketsHttpHandler`.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [JavaScript](../../javascript/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/csharp/clmm_swaps/)
- [Meteora DLMM](../../../meteora/csharp/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/csharp/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
