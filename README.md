# hdb-mcp-sql

An MCP server over Singapore HDB resale flat data, in C# and SQL Server.

Most MCP-over-SQL servers expose one tool: `run_query(sql)`. That is a
toy and a security hole. This one exposes intent-level tools over
parameterised, hand-reviewed SQL, plus a schema-semantics resource, so
the model chooses *which question to ask*, not *which SQL to write*.

## The hero example

Ask both designs how resale prices changed from 2011 to 2013.

The naive one answers: 425,382 in 2011, rising to 476,441 in 2013. A
12% increase, confidently reported.

This one refuses, and explains that HDB changed how transactions are
dated in March 2012, so the two years measure different events.

Full transcripts: [docs/hero-example.md](docs/hero-example.md)

## What is here

988,123 transactions, Jan 1990 to the present, unioned from five
published datasets with differing schemas. Snapshot pinned for
reproducibility.

Eight tools:

- `list_dimensions` — valid values with coverage periods
- `query_transactions` — row-level access, paged, capped
- `price_summary` — median, quartiles, price per sqm. Refuses ranges
  spanning March 2012
- `price_trend` — yearly series, nominal or CPI-adjusted
- `compare_cohorts` — two cohorts, measured identically, with the delta
- `lease_decay_analysis` — price against remaining lease, in 5-year bands
- `get_listing_blurbs` — untrusted text, for injection testing
- `run_readonly_query` — the naive design, gated off by default, kept
  for benchmarking

One resource:

- `schema://semantics` — what the columns mean, and the six ways a
  naive query produces a confident wrong answer

### A note on the blurb table

HDB data is numeric and categorical, so there is no free-text surface
where an injected instruction could hide. `get_listing_blurbs` reads a
small table of invented listing descriptions, clearly marked synthetic
in the table name and in an `is_synthetic` column, which exists solely
to exercise the untrusted-content path. It is not HDB data.

## Status

In progress. Server and tools working; eval suite and benchmark in
development.

## Running it

```
docker compose up -d
dotnet run --project src/HdbMcp.Loader -- data/snapshot-2026-10-05
```

Connects as `hdb_reader`, a login with `DENY INSERT, UPDATE, DELETE`.
Read-only is enforced by the database, not by convention.

`tests/HdbMcp.Evals/expected.json` is generated from the SQL files in
`tests/HdbMcp.Evals/gt/`, not maintained by hand.