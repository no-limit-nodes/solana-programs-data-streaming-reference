//! Stream PumpFun graduation (curve → AMM) events from NoLimitNodes.
//!
//! Topic:    prod.rpc.solana.pumpfun.graduate
//! Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
//! Auth:     x-api-key metadata

use std::env;

use serde::Deserialize;
use tonic::{
    metadata::MetadataValue,
    transport::{Channel, ClientTlsConfig},
    Request,
};

pub mod nln_stream {
    tonic::include_proto!("nln.stream.v1");
}
use nln_stream::{
    stream_service_client::StreamServiceClient, OutputFormat, SubscribeRequest,
};

const ENDPOINT: &str = "https://stream-1.nln.clr3.org:443";
const TOPIC: &str = "prod.rpc.solana.pumpfun.graduate";

#[derive(Deserialize)]
struct GraduateEvent {
    signature: String,
    slot: String,
    tx_index: u64,
    user: String,
    mint: String,
    mint_amount: String,
    sol_amount: String,
    pool_migration_fee: String,
    bonding_curve: String,
    timestamp: String,
    pool: String,
}

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let api_key = env::var("NLN_API_KEY")
        .map_err(|_| "NLN_API_KEY not set — get a key at https://nolimitnodes.com")?;

    let tls = ClientTlsConfig::new().with_webpki_roots();
    let channel = Channel::from_static(ENDPOINT)
        .tls_config(tls)?
        .connect()
        .await?;

    let api_key_meta: MetadataValue<_> = api_key.parse()?;
    let mut client = StreamServiceClient::with_interceptor(
        channel,
        move |mut req: Request<()>| {
            req.metadata_mut().insert("x-api-key", api_key_meta.clone());
            Ok(req)
        },
    );

    let request = Request::new(SubscribeRequest {
        topic: TOPIC.to_string(),
        format: OutputFormat::Json as i32,
    });

    println!("→ subscribing to {TOPIC}");
    let mut stream = client.subscribe(request).await?.into_inner();

    while let Some(msg) = stream.message().await? {
        let ev: GraduateEvent = serde_json::from_slice(&msg.payload)?;
        let _ = (&ev.signature, &ev.tx_index, &ev.user, &ev.mint_amount,
                 &ev.pool_migration_fee, &ev.bonding_curve, &ev.timestamp);
        let mint_short = &ev.mint[..ev.mint.len().min(8)];
        let pool_short = &ev.pool[..ev.pool.len().min(8)];
        println!(
            "slot={}  mint={}..  pool={}..  sol={}",
            ev.slot, mint_short, pool_short, ev.sol_amount
        );
    }

    Ok(())
}
