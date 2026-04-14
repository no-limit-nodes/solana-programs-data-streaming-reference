// Stream Solana confirmed blocks from NoLimitNodes.
//
// Topic:    prod.rpc.solana.system.blocks-confirmed
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata
//
// Usage:
//   export NLN_API_KEY=sk_live_...
//   mvn -q compile exec:java
//
// Get a key at https://nolimitnodes.com — free tier works for this demo.
package com.nln.reference;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.nln.stream.v1.OutputFormat;
import com.nln.stream.v1.StreamServiceGrpc;
import com.nln.stream.v1.SubscribeRequest;
import com.nln.stream.v1.SubscribeResponse;
import io.grpc.ManagedChannel;
import io.grpc.Metadata;
import io.grpc.Grpc;
import io.grpc.TlsChannelCredentials;
import io.grpc.stub.MetadataUtils;

import java.util.Iterator;

public final class BlocksConfirmed {
    private static final String ENDPOINT = "stream-1.nln.clr3.org:443";
    private static final String TOPIC = "prod.rpc.solana.system.blocks-confirmed";
    private static final Metadata.Key<String> API_KEY_HEADER =
            Metadata.Key.of("x-api-key", Metadata.ASCII_STRING_MARSHALLER);

    public static void main(String[] args) throws Exception {
        String apiKey = System.getenv("NLN_API_KEY");
        if (apiKey == null || apiKey.isBlank()) {
            System.err.println("NLN_API_KEY not set — get a key at https://nolimitnodes.com");
            System.exit(1);
        }

        // TLS channel using the JVM's default trust store.
        ManagedChannel channel = Grpc.newChannelBuilder(ENDPOINT, TlsChannelCredentials.create())
                .build();

        // Attach x-api-key to every RPC via a client interceptor.
        Metadata metadata = new Metadata();
        metadata.put(API_KEY_HEADER, apiKey);
        StreamServiceGrpc.StreamServiceBlockingStub stub = StreamServiceGrpc
                .newBlockingStub(channel)
                .withInterceptors(MetadataUtils.newAttachHeadersInterceptor(metadata));

        SubscribeRequest request = SubscribeRequest.newBuilder()
                .setTopic(TOPIC)
                .setFormat(OutputFormat.JSON)
                .build();

        // Ctrl+C cleanly shuts the channel down and the blocking iterator will exit.
        Runtime.getRuntime().addShutdownHook(new Thread(channel::shutdownNow));

        System.out.println("→ subscribing to " + TOPIC);
        ObjectMapper json = new ObjectMapper();
        Iterator<SubscribeResponse> it = stub.subscribe(request);
        while (it.hasNext()) {
            SubscribeResponse msg = it.next();
            // payload is UTF-8 JSON bytes when format=JSON.
            JsonNode block = json.readTree(msg.getPayload().toByteArray());
            System.out.printf("slot=%10s  txs=%5s  ts=%d  offset=%d%n",
                    block.get("slot").asText(),
                    block.get("tx_count").asText(),
                    msg.getTimestampMs(),
                    msg.getOffset());
        }
    }
}
