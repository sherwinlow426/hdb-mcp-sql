-- Count of 5 ROOM resale transactions in Woodlands, calendar 2023.
-- Registration-dated throughout, so no date basis issue.
SELECT COUNT(*) AS answer
FROM dbo.resale_transactions
WHERE town = 'WOODLANDS'
  AND flat_type = '5 ROOM'
  AND month_text >= '2023-01'
  AND month_text <= '2023-12';