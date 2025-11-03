# Technical Exercise

## Assumptions

- 1-3 Hours to time, if any unfinished areas feel free to share what you would have done
- Environment capable of running software engineering tools
- Built via Programming Language of your choice (pseudo code is acceptable to describe what you would do)

## AI Use: Permitted

Please document any use of AI tools (e.g., Copilot, ChatGPT) in your submission. Include what you used it for and what decisions you made independently.

## Tasks to Complete (Software Engineer)

### API Endpoints - Backend Exercise

- We get a daily data file containing transactions and we need a way to expose this data over http(s) so our other applications can use this data for further processing and searching.
- Seed the database with approximately 1000 sample transactions (you may generate or transform from JSON)

#### Endpoints

- Retrieve a single transactions by ID
- Find/Search for Transactions (any property is searchable)
  - Multiple query parameters are possible
- Retrieve all transactions by Account Number
- Retrieve all transactions by DateRange based on DateFields

#### Viewing Data - Frontend Exercise

After the data is available via the API please provide a app, script, or documentation on how to make requests to the api

- curl
- Postman
- Consuming application (such as web app, serverless app, etc.)

Regardless of solution picked provide examples for as many of the endpoints given the time boxed commitment.

## Data File Input

Json File with 1000 entries with the following structure.

```json
[
    {​​​​​​
        "$id": "1",
        "AccountNumber": "1122334455",
        "Id": "1",
        "IdType": 0,
        "CommentCode": 0,
        "TransferCode": 0,
        "AdjustmentCode": 0,
        "RegECode": 0,
        "RegDCheckCode": 0,
        "RegDTransferCode": 0,
        "VoidCode": 0,
        "SubActionCode": "P",
        "SequenceNumber": 456789,
        "EffectiveDate": "2021-06-17T14:38:19.35912-04:00",
        "PostDate": "2021-06-17T14:38:19.366439-04:00",
        "PostTime": 0,
        "PreviousAvailableBalance": 153.63,
        "UserNumber": 0,
        "UserOverride": 0,
        "SecurityLevels": 0,
        "Description": "Consequatur enim inventore voluptas aspernatur laboriosam ipsum et quia accusantium.",
        "ActionCode": "D",
        "SourceCode": "G",
        "BalanceChange": 0.0,
        "InterestPenalty": 0.0,
        "NewBalance": 745.64,
        "FeeAmount": 0.0,
        "EscrowAmount": 0.0,
        "LastTranDate": "2021-06-17T14:38:19.364574-04:00",
        "MaturityLoanDueDate": null,
        "Comment": "Consectetur voluptas ea eum.",
        "Branch": 8,
        "ConsoleNumber": 0,
        "BatchSequence": 0,
        "SalesTaxAmount": 0.0,
        "ActivityDate": "2021-06-17T14:38:19.288834-04:00",
        "BilledFeeAmount": 0.0,
        "ProcessorUser": 0,
        "MemberBranch": "",
        "SubSourceCode": 6,
        "ConfirmationSequence": 0,
        "MicrAccountNumber": "888800000022334455",
        "MicrRtNumber": "",
        "Recurring": 0,
        "FeeExemptCourtesyAmount": 0.0,
        "BalSeg001SegmentId": "",
        "BalSeg001PmtChangeDate": null,
        "InterestEffectiveDate": null,
        "BalSeg001PrevFirstPmtDate": null,
        "DraftNumber": "",
        "TracerNumber": "0000234567",
        "SubSourceDescription": "",
        "TransactionAmount": 467.72,
        "ConfirmationNumber": "0000000001"
    },
    ...​​​​​​
]
```
