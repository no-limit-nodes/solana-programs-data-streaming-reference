// Stream Meteora Pools swaps from NoLimitNodes.
//
// Topic:    prod.mat.solana.program.swaps.meteora_pools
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

public final class PoolsSwaps {
    private static final String ENDPOINT = "stream-1.nln.clr3.org:443";
    private static final String TOPIC = "prod.mat.solana.program.swaps.meteora_pools";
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
            JsonNode swap = json.readTree(msg.getPayload().toByteArray());
            String trader = swap.path("trader").asText("");
            String traderShort = trader.length() > 8 ? trader.substring(0, 8) : trader;
            JsonNode netSol = swap.path("net_sol");
            String netSolStr = netSol.isMissingNode() || netSol.isNull() ? "null" : netSol.asText();
            System.out.printf("slot=%s  dex=%s  trader=%s..  in=%s  out=%s  net_sol=%s%n",
                    swap.path("slot").asText(""),
                    swap.path("dex").asText(""),
                    traderShort,
                    swap.path("input_amount_decimal").asText(""),
                    swap.path("output_amount_decimal").asText(""),
                    netSolStr);
        }
    }
}
