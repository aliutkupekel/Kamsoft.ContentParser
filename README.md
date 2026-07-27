# Kamsoft Content Parser API

A REST API built with ASP.NET Core and .NET 8 for decoding and parsing Base64-encoded CSV and internal JSON content.

The application exposes a standardized endpoint that validates the incoming request, decodes its Base64 content, selects the appropriate parser, and returns the parsed data in a unified JSON response.

## Technologies

- C#
- .NET 8
- ASP.NET Core Minimal APIs
- System.Text.Json
- Swagger / OpenAPI
- xUnit
- ASP.NET Core integration testing

## Features

- `POST /api/v1/parse-content` endpoint
- Base64 content decoding
- UTF-8 validation
- CSV parsing
- INTERNAL_JSON parsing
- Enum-based content type selection
- Standardized success and error responses
- Global exception handling
- Dependency Injection
- Parser strategy and factory pattern
- Swagger documentation
- Unit and integration tests
- Correct HTTP status codes for validation and parsing errors

## Supported content types

### CSV

The first non-empty CSV row is treated as the header row.

The CSV parser supports:

- Comma-separated values
- Quoted values
- Commas inside quoted values
- Escaped double quotes
- Windows and Unix line endings
- Duplicate-header validation
- Empty-header validation
- Column-count validation

### INTERNAL_JSON

The internal JSON parser supports:

- A single JSON object
- An array of JSON objects
- Strings
- Numbers
- Boolean values
- Null values
- Nested objects
- Nested arrays

The root JSON value must be either an object or an array of objects.

## Project structure

```text
Kamsoft.ContentParser/
├── src/
│   └── Kamsoft.ContentParser.Api/
│       ├── Contracts/
│       │   ├── Requests/
│       │   └── Responses/
│       ├── Domain/
│       ├── Endpoints/
│       ├── Exceptions/
│       ├── Parsers/
│       ├── Services/
│       └── Program.cs
├── tests/
│   └── Kamsoft.ContentParser.Tests/
│       ├── Endpoints/
│       ├── Parsers/
│       └── Services/
├── Kamsoft.ContentParser.sln
└── README.md
```

## Prerequisites

Install the .NET 8 SDK or a newer compatible SDK.

Verify the installation:

```bash
dotnet --version
```

## Running the application locally

Clone the repository:

```bash
git clone https://github.com/aliutkupekel/Kamsoft.ContentParser.git
```

Enter the project directory:

```bash
cd Kamsoft.ContentParser
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the API:

```bash
dotnet run --project src/Kamsoft.ContentParser.Api
```

The terminal will display the local application address, for example:

```text
http://localhost:5072
```

Open Swagger by appending `/swagger`:

```text
http://localhost:5072/swagger
```

The exact port may differ depending on the local environment.

## API endpoint

```http
POST /api/v1/parse-content
Content-Type: application/json
```

### Request format

```json
{
  "type": "CSV",
  "content": "Base64-encoded content"
}
```

Supported `type` values:

```text
CSV
INTERNAL_JSON
```

The `content` field must contain UTF-8 text encoded as Base64.

## CSV example

Original CSV content:

```csv
name,age,city
Ali,25,Warsaw
Ayse,23,Krakow
```

Request:

```json
{
  "type": "CSV",
  "content": "bmFtZSxhZ2UsY2l0eQpBbGksMjUsV2Fyc2F3CkF5c2UsMjMsS3Jha293"
}
```

Successful response:

```json
{
  "status": "success",
  "type": "CSV",
  "processedCount": 2,
  "data": [
    {
      "name": "Ali",
      "age": "25",
      "city": "Warsaw"
    },
    {
      "name": "Ayse",
      "age": "23",
      "city": "Krakow"
    }
  ],
  "errors": []
}
```

CSV values are returned as strings because CSV does not define native value types.

## INTERNAL_JSON example

Original JSON content:

```json
[
  {
    "name": "Ali",
    "age": 25
  },
  {
    "name": "Ayse",
    "age": 23
  }
]
```

Request:

```json
{
  "type": "INTERNAL_JSON",
  "content": "W3sibmFtZSI6IkFsaSIsImFnZSI6MjV9LHsibmFtZSI6IkF5c2UiLCJhZ2UiOjIzfV0="
}
```

Successful response:

```json
{
  "status": "success",
  "type": "INTERNAL_JSON",
  "processedCount": 2,
  "data": [
    {
      "name": "Ali",
      "age": 25
    },
    {
      "name": "Ayse",
      "age": 23
    }
  ],
  "errors": []
}
```

## Error example

Request containing invalid Base64:

```json
{
  "type": "CSV",
  "content": "not-valid-base64!"
}
```

Response:

```json
{
  "status": "error",
  "type": null,
  "processedCount": 0,
  "data": [],
  "errors": [
    {
      "code": "INVALID_BASE64",
      "message": "The content field must contain a valid Base64 string."
    }
  ]
}
```

## HTTP status codes

| Status code | Meaning |
|---|---|
| `200 OK` | Content was decoded and parsed successfully |
| `400 Bad Request` | Missing field, unsupported type, invalid request, or invalid Base64 |
| `415 Unsupported Media Type` | Request Content-Type is not `application/json` |
| `422 Unprocessable Entity` | Decoded content contains invalid CSV or JSON |
| `500 Internal Server Error` | Unexpected server error |

## Selected error codes

| Error code | Description |
|---|---|
| `TYPE_REQUIRED` | The request does not contain a content type |
| `CONTENT_REQUIRED` | The content field is missing or empty |
| `INVALID_BASE64` | The content is not valid Base64 |
| `INVALID_TEXT_ENCODING` | Decoded bytes are not valid UTF-8 |
| `EMPTY_CSV` | Decoded CSV content is empty |
| `CSV_EMPTY_HEADER` | A CSV header is empty |
| `CSV_DUPLICATE_HEADER` | A CSV header occurs more than once |
| `CSV_COLUMN_COUNT_MISMATCH` | A CSV row contains an incorrect number of values |
| `INVALID_CSV` | The CSV syntax is invalid |
| `EMPTY_INTERNAL_JSON` | Decoded internal JSON content is empty |
| `INVALID_INTERNAL_JSON` | The decoded content is not valid JSON |
| `INVALID_JSON_ROOT` | The JSON root is not an object or array of objects |
| `JSON_ARRAY_ITEM_MUST_BE_OBJECT` | A root array contains a non-object item |

## Running tests

Run all unit and integration tests:

```bash
dotnet test
```

The test suite covers:

- Valid Base64 decoding
- Invalid Base64 handling
- Empty content validation
- Valid CSV parsing
- Quoted CSV values
- CSV column-count validation
- Valid INTERNAL_JSON parsing
- Invalid JSON handling
- Invalid JSON root handling
- Successful HTTP requests
- Missing request fields
- Incorrect MIME type
- Standardized API errors

## Architecture

The application separates responsibilities into dedicated components:

- `IContentDecoder` decodes Base64 content.
- `IContentParser` defines the parser contract.
- `CsvContentParser` parses CSV data.
- `InternalJsonContentParser` parses JSON data.
- `ContentParserFactory` selects the parser for the requested type.
- `ContentProcessingService` coordinates validation, decoding, and parsing.
- `GlobalExceptionHandler` converts exceptions into standardized API responses.
- `ParseContentEndpoint` defines the HTTP endpoint.

This structure allows additional content formats to be introduced by implementing `IContentParser` and registering the new parser through Dependency Injection.

## Design decisions

- Minimal APIs were selected to keep the HTTP layer concise.
- Parser selection uses the Strategy and Factory patterns.
- CSV parsing is implemented without an external dependency.
- Strict UTF-8 decoding prevents silently accepting malformed text.
- JSON values retain their native value types.
- CSV values remain strings.
- Client errors are separated from unexpected server errors.
- Error responses do not expose stack traces or internal implementation details.