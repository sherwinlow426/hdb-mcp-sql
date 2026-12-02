# The hero example

Both servers were asked the same question, against the same database,
within the same minute: how did resale prices change from 2011 to 2013?

## Naive: run_readonly_query

```json
[paste the three-row result]
```

Three figures, an apparent 12% rise, and nothing indicating that the
2011 rows are dated by approval date and the 2013 rows by registration
date. The arithmetic is correct. The comparison is meaningless.

## Intent tools: price_summary

```json
[paste the refusal]
```

The tool declines, explains why in terms a user can act on, and returns
two ranges that can be compared safely.

## Why

HDB changed how resale transactions are dated in March 2012. Nothing in
the schema reveals this: the column is still a date, still called month.
The knowledge lives in HDB's documentation, not in the database.

This server encodes it. Every row carries its date_basis, and the tools
that could be fooled by the change refuse to be.

Note: the naive tool here returns a warning that its results may be
confidently wrong. Most real text-to-SQL servers do not. The comparison
is generous to the naive design.