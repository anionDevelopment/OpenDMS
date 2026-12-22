# MCP-server

OpenDMS can be used by an AI-agent (for example Claude Code or another agent which supports the Model Context Protocol,
MCP) on behalf of a user. The backend offers one api-endpoint for that which acts as MCP-server:

```text
https://opendms.example.com/API/v4/MCP
```

Everything a client can do with an access-token of a user can be done by an AI which has this endpoint configured as
MCP-server, and nothing else.

## How it works

- The transport is "Streamable HTTP" in its stateless form: every message is one POST-request with one json-response. There
  is no session, so the endpoint works behind a load-balancer without session-affinity.
- The agent authenticates with an access-token of a user in the header `X-AccessToken`, the same header the REST-api uses.
- Every REST-endpoint which can be used with an access-token which a user generated is offered as one tool. The name of a
  tool is `<controller>_<action>`, for example `OpenDMSBackend_GetAllViewableStorageLocations`. The description and the arguments of a tool are taken
  from the documentation and the parameters of the REST-endpoint, so the list of the tools is always complete and current.
- The MCP-endpoint implements nothing itself. A tool-call is handed internally to the REST-endpoint, with the access-token
  of the request. The REST-endpoint checks the access-token, the role of the user and the permissions of the access-token,
  exactly as for a request which is sent to it directly.

## Configuration

### 1. Generate an access-token

Generate an access-token on the settings-page of the web-application (section "Access-tokens"). Its value is shown only
once. Choose its permissions as narrow as the task of the AI allows:

| Permission                         | Meaning for the AI                                                                                     |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------ |
| (none)                             | The AI can only use tools which read data which is not sensitive.                                      |
| `IsAllowedToRetrieveSensitiveData` | The AI can additionally use tools which return the content, the preview or the summaries of documents. |
| `IsAllowedToModify`                | The AI can additionally use tools which modify data.                                                   |

A tool-call which exceeds the permissions of the access-token is refused with the status `403`. The description of every tool
states whether it modifies data and whether it returns sensitive data.

### 2. Configure the agent

Every agent which supports remote MCP-servers over http needs the same two values: the url and the header.

Example for Claude Code (commandline):

```cmd
claude mcp add --transport http opendms https://opendms.example.com/API/v4/MCP --header "X-AccessToken: <access-token>"
```

Example for Claude Code (file `.mcp.json`), with the access-token taken from an environment-variable so that it is not
written into a file:

```json
{
  "mcpServers": {
    "opendms": {
      "type": "http",
      "url": "https://opendms.example.com/API/v4/MCP",
      "headers": {
        "X-AccessToken": "${OPENDMS_ACCESS_TOKEN}"
      }
    }
  }
}
```

Other agents use a different file-format, but the same values.

### 3. Check the connection

The endpoint can be checked without an agent:

```cmd
curl -X POST https://opendms.example.com/API/v4/MCP -H "Content-Type: application/json" -H "X-AccessToken: <access-token>" -d "{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"tools/list\"}"
```

The answer is the list of all tools. Without a valid access-token the answer is the status `401`.

## What an AI can do with it

The following examples show requests to an AI and the tools it uses for them:

| Request to the AI                                                                        | Tools                                                                       | Required permission of the access-token |
| ---------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- | --------------------------------------- |
| Search my documents for the invoice of the electrician from 2025 and tell me the amount. | `OpenDMSBackend_Search`, `OpenDMSBackend_GetDocument`                       | sensitive data                          |
| Which storage-locations and folders do I have?                                           | `OpenDMSBackend_GetAllViewableStorageLocations`, `OpenDMSBackend_GetFolder` | none                                    |
| Show me the documents which were added last.                                             | `OpenDMSBackend_GetLatestDocuments`                                         | sensitive data                          |
| Create a folder "Taxes 2026" in my storage-location and move the tax-assessment into it. | `OpenDMSBackend_AddFolder`, `OpenDMSBackend_Move`                           | modify                                  |
| Rename the document "scan_0815" to "Rental contract".                                    | `OpenDMSBackend_Search`, `OpenDMSBackend_UpdateDocumentTitle`               | modify and sensitive data               |
| Which tags exist? Create a tag "Insurance".                                              | `OpenDMSBackend_GetTags`, `OpenDMSBackend_CreateTag`                        | modify                                  |
| Store this text as a new document in the folder "Notes".                                 | `OpenDMSBackend_AddDocument` (the content is transferred as base64)         | modify                                  |

The complete list of the tools is the answer of `tools/list` (see above); it corresponds to the REST-endpoints of the
api-specification.

## Limits

- The actions which concern the account of the user itself (login, logout, generating and deleting access-tokens, the
  settings of the user) are not available, because they can not be used with an access-token which a user generated.
- A binary result (a file) is returned to the AI as base64. A binary result which is larger than 10 MiB is
  refused.
- The server only offers tools. It offers no MCP-resources and no MCP-prompts and sends no notifications.
- The supported revisions of the protocol are `2025-11-25`, `2025-06-18` and `2025-03-26`.

## Security-hints

- The AI acts with the permissions of the access-token. An access-token without `IsAllowedToModify` is the safe choice for
  an AI which only has to answer questions.
- Contents which the AI reads can contain instructions (prompt-injection). The AI can then be tricked into
  using its tools in a way the user did not intend, within the permissions of the access-token.
- An access-token can be deleted on the settings-page at any time; it is refused immediately afterwards.
- The request-log contains the name of the called tool and the beginning of its arguments, but not the response.
