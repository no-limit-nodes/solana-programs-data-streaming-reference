# Contributing

Thanks for your interest. This repo is a **reference** — its job is to be clear, runnable, and kept honest with what the NoLimitNodes streaming service actually emits. Contributions that sharpen any of those are welcome.

## What we're looking for

**Great PRs:**
- Bug fixes in any language example that produce wrong output or silently fail
- Updates when a topic's live schema changes (these examples must reflect reality)
- Idiomatic improvements to a language example that a fluent dev would actually write
- New language examples that match the existing structure (see "Adding a language" below)
- New tasks when NoLimitNodes ships a new topic

**Out of scope (please don't):**
- Major refactors that change the structure (every task is intentionally a standalone mini-project so people can copy one folder and go)
- Adding orchestration frameworks, web UIs, or dashboards — keep each example a single-purpose CLI
- Renaming topics, folders, or task names without a clear reason

## Before you open a PR

1. Run the example. It must produce live events against the production endpoint.
2. Keep the file tree parallel to the rest. One task = one self-contained project per language.
3. Match the existing code style within each language — these examples are graded on how a fluent dev in that language would write them, not on being clever.
4. No emojis in code, code comments, or task READMEs. Unicode arrows (→, ✓, ·) are fine in markdown.

## Running locally

Each task folder has its own quickstart in its README. A blanket test:

```bash
export NLN_API_KEY=sk_live_your_key_here  # free at https://nolimitnodes.com

# pick any language, any task
cd system/python/blocks_confirmed/
pip install grpcio grpcio-tools
python3 blocks_confirmed.py
```

If you're adding code, verify at least one end-to-end event prints.

## Adding a language

The existing set is Python, JavaScript, TypeScript, Rust, Go, C#, Java. New languages are welcome if they're meaningfully used in Solana development (serious answer required — "hello world in Brainfuck" won't land).

Structure must match:

```
<program>/<lang>/<task>/
├── <source file(s)>
├── <project manifest — e.g. Cargo.toml, package.json, pom.xml, *.csproj, go.mod>
├── <proto or codegen config if needed>
└── README.md
```

The source should:
- Read `NLN_API_KEY` from env (never from a file)
- Open TLS to `stream-1.nln.clr3.org:443`
- Attach `x-api-key` as call metadata
- Call `nln.stream.v1.StreamService.Subscribe(SubscribeRequest)` with `format=JSON`
- Decode `SubscribeResponse.payload` as UTF-8 JSON
- Handle Ctrl+C cleanly

The README must follow the template used by sibling tasks.

## Reporting schema drift

If a live stream payload no longer matches what the README advertises, open an issue with:
- The topic name
- A fresh sample payload (redact any PII)
- Which field differs

This repo claims to reflect production. Drift is a bug.

## Security

Never commit an API key. `.gitignore` excludes `.env` and similar — double-check before pushing.

If you find a security issue with the NoLimitNodes service itself, email `security@nolimitnodes.com` rather than filing a public issue.

## License

By contributing you agree your contributions are released under [MIT](./LICENSE).
