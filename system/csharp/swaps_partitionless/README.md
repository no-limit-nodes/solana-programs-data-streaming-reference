# Swaps (partitionless firehose) — C#

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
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

Optional fields (may be absent on some DEXs): `bool? Direction`, `double? NetSol`, `bool? IsAtomic`.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. No separate install step — dotnet restores on first run
#    (proto stubs are generated via Grpc.Tools at build time)

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
dotnet run
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `.csproj` references `Grpc.Net.Client`, `Google.Protobuf`, and `Grpc.Tools`; `stream_service.proto` is compiled automatically on build.
- Creates a `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")`.
- Builds a `Metadata` object with `x-api-key`, passes it on the `Subscribe` call.
- Uses `await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))`.
- Decodes each `Payload` `ByteString` with `System.Text.Json` into a typed record. Optional fields are declared as nullable value types (`double?`, `bool?`).

See [`Program.cs`](./Program.cs) for the full source (~100 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```csharp
  if (s.NetSol is double n && n < -10) Handle(s);
  ```
  Or filter by DEX: `if (s.Dex == "raydium_clmm") ...`
- **Reconnect on disconnect** — catch `RpcException` around `await foreach`, sleep with exponential backoff, retry. `StatusCode.Unauthenticated` is terminal.
- **Multiple topics** — reuse the `GrpcChannel` and spawn one `Task` per topic with its own `CancellationTokenSource`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — `await foreach` awaits the network naturally. For 10+/s with heavier handlers, push events onto a bounded `Channel<T>` and consume from a separate `Task`.
- **Optional fields** — declare `Direction`, `NetSol`, `IsAtomic` as nullable (`bool?`, `double?`). `System.Text.Json` decodes missing keys to `null`.
- **TLS / certs** — `GrpcChannel.ForAddress` with `https://` uses the OS cert store.
- **Error handling** — `try { ... } catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled) { ... }` for clean shutdown.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps_partitionless/) | [JS](../../javascript/swaps_partitionless/) | [TS](../../typescript/swaps_partitionless/) | [Rust](../../rust/swaps_partitionless/) | [Go](../../go/swaps_partitionless/) | C# | [Java](../../java/swaps_partitionless/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | ✓ (you are here) | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
