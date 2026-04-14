#!/usr/bin/env node
/**
 * Stream Raydium Stable swaps from NoLimitNodes.
 *
 * Topic:    prod.mat.solana.program.swaps.raydium_stable
 * Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
 * Auth:     x-api-key metadata
 *
 * Usage:
 *   npm install
 *   NLN_API_KEY=sk_live_... npm start
 *
 * Get a key at https://nolimitnodes.com — free tier works for this demo.
 */
import * as fs from 'node:fs';
import * as os from 'node:os';
import * as path from 'node:path';
import * as grpc from '@grpc/grpc-js';
import * as protoLoader from '@grpc/proto-loader';

const ENDPOINT = 'stream-1.nln.clr3.org:443';
const TOPIC = 'prod.mat.solana.program.swaps.raydium_stable';

// Inlined service definition. In a larger project keep this in a
// .proto file alongside your source and load it from disk.
const PROTO_SRC = `
syntax = "proto3";
package nln.stream.v1;

service StreamService {
  rpc Subscribe(SubscribeRequest) returns (stream SubscribeResponse);
}

message SubscribeRequest { string topic = 1; OutputFormat format = 2; }
enum OutputFormat { PROTO = 0; JSON = 1; }

message SubscribeResponse {
  string topic = 1;
  int64 partition = 2;
  int64 offset = 3;
  int64 timestamp_ms = 4;
  bytes payload = 5;
}
`;

interface SubscribeResponse {
  topic: string;
  partition: string;     // int64 marshalled as string (see loader options)
  offset: string;
  timestamp_ms: string;
  payload: Buffer;
}

interface SwapPayload {
  signature: string;
  slot: string;
  tx_index: number;
  dex: string;
  trader: string;
  pool: string;
  input_amount: string;
  output_amount: string;
  direction?: boolean;
  input_mint: string;
  output_mint: string;
  input_amount_decimal: string;
  output_amount_decimal: string;
  input_decimals: number;
  output_decimals: number;
  net_sol: number;
  is_atomic?: boolean;
}

function loadService(): grpc.ServiceClientConstructor {
  // proto-loader reads from disk; stage the proto to a temp file.
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'nln-'));
  const file = path.join(dir, 'stream_service.proto');
  fs.writeFileSync(file, PROTO_SRC);
  const def = protoLoader.loadSync(file, {
    keepCase: true,
    longs: String,   // int64 as string — matches Solana slot/offset semantics
    enums: String,
    defaults: true,
  });
  const pkg = grpc.loadPackageDefinition(def) as any;
  return pkg.nln.stream.v1.StreamService;
}

function main(): void {
  const apiKey = process.env.NLN_API_KEY;
  if (!apiKey) {
    console.error('NLN_API_KEY not set — get a key at https://nolimitnodes.com');
    process.exit(1);
  }

  const Service = loadService();
  const client = new Service(ENDPOINT, grpc.credentials.createSsl());

  const metadata = new grpc.Metadata();
  metadata.set('x-api-key', apiKey);

  console.log(`→ subscribing to ${TOPIC}`);
  const stream = client.Subscribe({ topic: TOPIC, format: 'JSON' }, metadata);

  stream.on('data', (msg: SubscribeResponse) => {
    // payload is a Buffer of UTF-8 JSON bytes when format=JSON.
    const swap = JSON.parse(msg.payload.toString('utf8')) as SwapPayload;
    const traderShort = `${swap.trader.slice(0, 8)}..`;
    console.log(
      `slot=${swap.slot}  ` +
      `dex=${swap.dex}  ` +
      `trader=${traderShort}  ` +
      `in=${swap.input_amount_decimal}  ` +
      `out=${swap.output_amount_decimal}  ` +
      `net_sol=${swap.net_sol}`,
    );
  });
  stream.on('error', (err: Error) => {
    console.error('stream error:', err.message);
    process.exit(1);
  });

  process.on('SIGINT', () => { stream.cancel(); process.exit(0); });
}

main();
