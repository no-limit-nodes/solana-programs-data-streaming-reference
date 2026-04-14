//! Stream PumpFun raw transaction metadata from NoLimitNodes.
//!
//! Topic:    prod.rpc.solana.pumpfun.transaction
//! Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
//! Auth:     x-api-key metadata

use std::env;
use std::fmt::Display;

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
const TOPIC: &str = "prod.rpc.solana.pumpfun.transaction";

// All fields optional in proto; JSON may omit any.
#[derive(Deserialize, Default)]
#[serde(default)]
struct TransactionEvent {
    signature: Option<String>,
    slot: Option<String>,
    tx_index: Option<u64>,
    first_signer: Option<String>,
    num_signers: Option<u64>,
    compute_unit_limit: Option<String>,
    compute_unit_price: Option<String>,
    priority_fee: Option<String>,
    is_inner_instruction: Option<bool>,
    ix_count: Option<u64>,
    iix_count: Option<u64>,
}

fn opt<T: Display>(v: &Option<T>) -> String {
    match v {
        Some(x) => x.to_string(),
        None => "-".to_string(),
    }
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
        let ev: TransactionEvent = serde_json::from_slice(&msg.payload)?;
        let sig = ev.signature.as_deref().unwrap_or("");
        let sig_short = &sig[..sig.len().min(12)];
        let signer = ev.first_signer.as_deref().unwrap_or("");
        let signer_short = &signer[..signer.len().min(8)];
        let _ = (&ev.compute_unit_price, &ev.priority_fee, &ev.is_inner_instruction,
                 &ev.num_signers, &ev.tx_index);
        println!(
            "slot={}  sig={}..  signer={}..  ixs={}/{}  cu_limit={}",
            opt(&ev.slot),
            sig_short,
            signer_short,
            opt(&ev.ix_count),
            opt(&ev.iix_count),
            opt(&ev.compute_unit_limit),
        );
    }

    Ok(())
}
