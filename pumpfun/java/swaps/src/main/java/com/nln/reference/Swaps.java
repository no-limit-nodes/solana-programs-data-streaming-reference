// Stream PumpFun curve swaps (swap-normalized pipeline) from NoLimitNodes.
//
// Topic:    prod.mat.solana.program.swaps.pumpfun
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata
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

public final class Swaps {
    private static final String ENDPOINT = "stream-1.nln.clr3.org:443";
    private static final String TOPIC = "prod.mat.solana.program.swaps.pumpfun";
    private static final Metadata.Key<String> API_KEY_HEADER =
            Metadata.Key.of("x-api-key", Metadata.ASCII_STRING_MARSHALLER);

    private static String head(String s, int n) {
        if (s == null) return "";
        return s.substring(0, Math.min(n, s.length()));
    }

    public static void main(String[] args) throws Exception {
        String apiKey = System.getenv("NLN_API_KEY");
        if (apiKey == null || apiKey.isBlank()) {
            System.err.println("NLN_API_KEY not set — get a key at https://nolimitnodes.com");
            System.exit(1);
        }

        ManagedChannel channel = Grpc.newChannelBuilder(ENDPOINT, TlsChannelCredentials.create())
                .build();

        Metadata metadata = new Metadata();
        metadata.put(API_KEY_HEADER, apiKey);
        StreamServiceGrpc.StreamServiceBlockingStub stub = StreamServiceGrpc
                .newBlockingStub(channel)
                .withInterceptors(MetadataUtils.newAttachHeadersInterceptor(metadata));

        SubscribeRequest request = SubscribeRequest.newBuilder()
                .setTopic(TOPIC)
                .setFormat(OutputFormat.JSON)
                .build();

        Runtime.getRuntime().addShutdownHook(new Thread(channel::shutdownNow));

        System.out.println("→ subscribing to " + TOPIC);
        ObjectMapper json = new ObjectMapper();
        Iterator<SubscribeResponse> it = stub.subscribe(request);
        while (it.hasNext()) {
            SubscribeResponse msg = it.next();
            JsonNode ev = json.readTree(msg.getPayload().toByteArray());
            String trader = ev.path("trader").asText("");
            System.out.printf("slot=%s  dex=%s  trader=%s..  in=%s  out=%s  net_sol=%s%n",
                    ev.path("slot").asText(""),
                    ev.path("dex").asText(""),
                    head(trader, 8),
                    ev.path("input_amount_decimal").asText(""),
                    ev.path("output_amount_decimal").asText(""),
                    ev.path("net_sol").asText(""));
        }
    }
}
