#!/usr/bin/env node
/**
 * Stream PumpFun curve swaps (swap-normalized pipeline) from NoLimitNodes.
 *
 * Topic:    prod.mat.solana.program.swaps.pumpfun
 * Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
 * Auth:     x-api-key metadata
 */
'use strict';

const fs = require('fs');
const os = require('os');
const path = require('path');
const grpc = require('@grpc/grpc-js');
const protoLoader = require('@grpc/proto-loader');

const ENDPOINT = 'stream-1.nln.clr3.org:443';
const TOPIC = 'prod.mat.solana.program.swaps.pumpfun';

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

function loadService() {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'nln-'));
  const file = path.join(dir, 'stream_service.proto');
  fs.writeFileSync(file, PROTO_SRC);
  const def = protoLoader.loadSync(file, {
    keepCase: true,
    longs: String,
    enums: String,
    defaults: true,
  });
  return grpc.loadPackageDefinition(def).nln.stream.v1.StreamService;
}

function main() {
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

  stream.on('data', (msg) => {
    const ev = JSON.parse(msg.payload.toString('utf8'));
    const trader = ev.trader || '';
    console.log(
      `slot=${ev.slot || ''}  ` +
      `dex=${ev.dex || ''}  ` +
      `trader=${trader.slice(0, 8)}..  ` +
      `in=${ev.input_amount_decimal || ''}  ` +
      `out=${ev.output_amount_decimal || ''}  ` +
      `net_sol=${ev.net_sol}`,
    );
  });
  stream.on('error', (err) => {
    console.error('stream error:', err.message);
    process.exit(1);
  });

  process.on('SIGINT', () => { stream.cancel(); process.exit(0); });
}

main();
