#!/usr/bin/env node
/**
 * Stream PumpFun raw transaction metadata from NoLimitNodes.
 *
 * Topic:    prod.rpc.solana.pumpfun.transaction
 * Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
 * Auth:     x-api-key metadata
 */
import * as fs from 'node:fs';
import * as os from 'node:os';
import * as path from 'node:path';
import * as grpc from '@grpc/grpc-js';
import * as protoLoader from '@grpc/proto-loader';

const ENDPOINT = 'stream-1.nln.clr3.org:443';
const TOPIC = 'prod.rpc.solana.pumpfun.transaction';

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
  partition: string;
  offset: string;
  timestamp_ms: string;
  payload: Buffer;
}

// All fields optional in proto; JSON may omit any.
interface TransactionPayload {
  signature?: string;
  slot?: string;
  tx_index?: number;
  first_signer?: string;
  num_signers?: number;
  compute_unit_limit?: string;
  compute_unit_price?: string;
  priority_fee?: string;
  is_inner_instruction?: boolean;
  ix_count?: number;
  iix_count?: number;
}

function loadService(): grpc.ServiceClientConstructor {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'nln-'));
  const file = path.join(dir, 'stream_service.proto');
  fs.writeFileSync(file, PROTO_SRC);
  const def = protoLoader.loadSync(file, {
    keepCase: true,
    longs: String,
    enums: String,
    defaults: true,
  });
  const pkg = grpc.loadPackageDefinition(def) as any;
  return pkg.nln.stream.v1.StreamService;
}

// Render optional field as '-' when missing/null.
function s(v: unknown): string {
  return (v === undefined || v === null) ? '-' : String(v);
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
    const ev = JSON.parse(msg.payload.toString('utf8')) as TransactionPayload;
    const sig = ev.signature ?? '';
    const signer = ev.first_signer ?? '';
    console.log(
      `slot=${s(ev.slot)}  ` +
      `sig=${sig.slice(0, 12)}..  ` +
      `signer=${signer.slice(0, 8)}..  ` +
      `ixs=${s(ev.ix_count)}/${s(ev.iix_count)}  ` +
      `cu_limit=${s(ev.compute_unit_limit)}`,
    );
  });
  stream.on('error', (err: Error) => {
    console.error('stream error:', err.message);
    process.exit(1);
  });

  process.on('SIGINT', () => { stream.cancel(); process.exit(0); });
}

main();
