# Spec Delta

## Purpose

Lets a user work with OpenDMS through any AI-agent which supports the Model Context Protocol (MCP), with exactly the
permissions of the access-token the agent is configured with.

## ADDED Requirements

### Requirement: The backend offers an MCP-endpoint

The backend SHALL offer an api-endpoint at the route `/API/v{major-version}/MCP` which acts as MCP-server. It SHALL implement
the Streamable-HTTP-transport in stateless mode: every message is one POST-request which is answered with one
json-response. It SHALL be part of the backend and SHALL NOT require any additional service or container.

#### Scenario: An agent initializes a connection

- **WHEN** an authenticated MCP-client sends an `initialize`-request to the MCP-endpoint
- **THEN** the server answers with a protocol-version, its name, its version and the capability `tools`

#### Scenario: A message which expects no response

- **WHEN** an authenticated MCP-client sends a notification
- **THEN** the server answers with status `202` and without content

#### Scenario: Requests are not bound to a server-side session

- **WHEN** two consecutive requests of the same client are processed by two different instances of the backend
- **THEN** both requests succeed, because no server-side session-state is required

### Requirement: The MCP-endpoint is authorized by the access-token of a user

Every request to the MCP-endpoint SHALL be authenticated with an access-token of a user, sent in the same header as for
the REST-api. An access-token which a user generated SHALL be accepted, regardless of its permissions, because the
MCP-endpoint itself neither modifies data nor returns sensitive data.

#### Scenario: A request without access-token

- **WHEN** a request without access-token is sent to the MCP-endpoint
- **THEN** the backend answers with status `401` and no MCP-message is processed

#### Scenario: A request with an access-token which a user generated

- **WHEN** a request with a valid access-token which a user generated is sent to the MCP-endpoint
- **THEN** the message is processed on behalf of that user

#### Scenario: An access-token without any permission lists the tools

- **WHEN** a client with an access-token which is allowed neither to modify nor to retrieve sensitive data sends `tools/list`
- **THEN** the server answers with the tools

### Requirement: Every api-endpoint which is usable with an access-token is offered as tool

The MCP-server SHALL offer exactly one tool for every api-endpoint which can be used with an access-token which a user
generated, so that an AI can do everything through the MCP-endpoint which a client can do with such an access-token. It
SHALL NOT offer a tool for any other api-endpoint.

#### Scenario: An api-endpoint which is usable with an access-token

- **WHEN** a client sends `tools/list`
- **THEN** the answer contains a tool for every api-endpoint which requires an authentication and accepts access-tokens which users generate, for example `OpenDMSBackend_GetAllViewableStorageLocations`

#### Scenario: An api-endpoint which is not usable with an access-token

- **WHEN** a client sends `tools/list`
- **THEN** the answer contains no tool for the api-endpoints of the user-controller, for the api-endpoints which require no authentication and for the MCP-endpoint itself

#### Scenario: A new api-endpoint is added

- **WHEN** a developer adds an api-endpoint which is usable with an access-token which a user generated
- **THEN** the MCP-server offers it as tool without any change of the MCP-endpoint

### Requirement: A tool is described by the declaration of its api-endpoint

The name, the description and the arguments of a tool SHALL be derived from the declaration of its api-endpoint: the name
from the controller and the action, the description from its documentation and one argument per parameter. A tool
SHALL state as hint whether it only reads data.

#### Scenario: The description of a tool

- **WHEN** a client sends `tools/list`
- **THEN** every tool has a name of the form `<controller>_<action>`, a description which names the REST-endpoint, and an input-schema with one property per parameter of the api-endpoint

#### Scenario: A binary request-body

- **WHEN** an api-endpoint expects binary content as request-body
- **THEN** the corresponding argument of the tool is a string which contains the content encoded as base64

### Requirement: The MCP-endpoint only delegates a tool-call to the controller-endpoint

The MCP-endpoint SHALL only delegate a tool-call internally to the controller-endpoint the tool represents, with the
credentials of the request which carried the tool-call, and SHALL return the response of that controller-endpoint. It
SHALL NOT contain domain-logic.

#### Scenario: A tool is called

- **WHEN** a client calls the tool `OpenDMSBackend_GetAllViewableStorageLocations`
- **THEN** the result contains exactly what the REST-endpoint `GetAllViewableStorageLocations` returns for the same access-token

#### Scenario: The behavior of an api-endpoint changes

- **WHEN** the behavior of an api-endpoint changes
- **THEN** the tool which represents it shows the changed behavior without being changed itself

### Requirement: The permissions of the access-token are checked by the controller-endpoint

The check whether the access-token is permitted to do what a tool-call asks for SHALL be done for the controller-endpoint
the tool-call is delegated to, by the same mechanism which checks a request which a client sends to that endpoint
directly. The MCP-endpoint SHALL NOT decide about permissions itself.

#### Scenario: A modifying tool is called with an access-token which is not allowed to modify

- **WHEN** a client with an access-token without the permission `IsAllowedToModify` calls the tool `OpenDMSBackend_AddStorageLocation`
- **THEN** the tool-result is an error which names the status `403`, and the api-endpoint is not executed

#### Scenario: A tool which returns sensitive data is called with an access-token which is not allowed to retrieve it

- **WHEN** a client with an access-token without the permission `IsAllowedToRetrieveSensitiveData` calls the tool `OpenDMSBackend_Search`
- **THEN** the tool-result is an error which names the status `403`, and the api-endpoint is not executed

#### Scenario: A tool is called whose api-endpoint requires a role the user does not have

- **WHEN** a user without the role of the administrators calls the tool `ProfilePicture_SetProfilePicturesFromGravatarAreEnabled`
- **THEN** the tool-result is an error which names the status `403`, and the api-endpoint is not executed

#### Scenario: A tool is called within the permissions of the access-token

- **WHEN** a client calls a tool whose api-endpoint the access-token is permitted to use
- **THEN** the api-endpoint is executed and the tool-result contains its response

### Requirement: A refused tool-call is returned as tool-error

A tool-call whose api-endpoint does not answer with a status of success SHALL be returned as tool-result which is marked
as error and names the status. The result SHALL NOT contain any information beyond what the REST-endpoint returns in the
same case.

#### Scenario: The api-endpoint refuses the request

- **WHEN** the api-endpoint of a tool answers with a status like `400`, `403` or `404`
- **THEN** the tool-result is marked as error and contains the status and the body of that answer

#### Scenario: The arguments do not fit the tool

- **WHEN** a client calls a tool with an unknown argument or without an argument which is part of the address of the api-endpoint
- **THEN** the tool-result is marked as error and names that argument

### Requirement: The response of an api-endpoint is returned in a form an AI can use

A response which is text or json SHALL be returned unchanged as text-content. A binary response (a file)
SHALL be returned as image- or resource-content with its mime-type, as long as it is not larger than 10 MiB; a larger one
SHALL be answered with an error.

#### Scenario: A json-response

- **WHEN** the api-endpoint of a tool answers with json
- **THEN** the tool-result contains that json as text

#### Scenario: A binary response above the limit

- **WHEN** the api-endpoint of a tool answers with binary content which is larger than 10 MiB
- **THEN** the tool-result is marked as error and names the size and the limit

### Requirement: The MCP-endpoint does not belong to the api-specification

The MCP-endpoint SHALL NOT be part of the generated api-specification, because its content is defined by the Model
Context Protocol. The response-body of the MCP-endpoint SHALL NOT be written to the request-log.

#### Scenario: The api-specification is generated

- **WHEN** the api-specification of the backend is generated
- **THEN** it does not contain the MCP-endpoint, and the generated client of the frontend is unchanged
