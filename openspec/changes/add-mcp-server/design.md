# Design

## Context

See `proposal.md` for the motivation and `specs/mcp-server/spec.md` for the required behavior. Facts of the code which shape
the approach:

- The authentication and the authorization are middlewares (`OpenDMSAuthenticationMiddleware`,
  `OpenDMSAuthorizationMiddleware`). They decide by the controller-action of the endpoint of the request: whether an
  access-token which a user generated is accepted, which role is required and whether the permissions of the access-token
  cover the action (`AccessTokenPermissionCheck` of `GRYLibrary`).
- The middlewares only protect controller-actions. An endpoint which is not a controller-action would not be protected.
- `GRYLibrary` builds the request-pipeline and offers `CustomMiddlewares1`, which are located behind the request-logging and the
  exception-handler and in front of the authentication.

## Decisions

### D1: The MCP-endpoint is a controller-action

`MCPController.HandleMessage` is a regular controller-action with `[Authenticate]` and `[Authorize]`, so it is protected by
the existing middlewares without any change of `GRYLibrary`. It is marked with `[ReadOnlyOperation]` and not with
`[RetrievesSensitiveData]`, because it does neither itself: an access-token without any permission may talk to the
MCP-server, and the delegated action checks what it requires.

### D2: The protocol is implemented in the backend, without a further package

Only the stateless part of the protocol is needed: `initialize`, `ping`, `tools/list`, `tools/call`, notifications and the
json-rpc-errors (`MCPServer`). The SDK `ModelContextProtocol.AspNetCore` owns its own route (`MapMcp`), which is not a
controller-action and would therefore not be protected by the middlewares (see context).

Trade-off: a new revision of the protocol has to be followed by hand. The supported revisions are listed in
`MCPServer.SupportedProtocolVersions`.

### D3: The tools are derived from the controller-actions

`MCPToolCatalog` reads all actions from the api-explorer of ASP.NET and offers an action if it requires an authentication
and its controller is not marked with `NotAccessibleWithUserAccessTokenAttribute` (the same rule the authentication uses).
`MCPToolFactory` derives the name (`<controller>_<action>`), the description (from the xml-documentation-file, the same
source as the api-specification) and the input-schema (one property per parameter, generated with the serializer-options of
the controllers). An action with a parameter which a tool can not fill (for example an uploaded form) is not offered.

Alternative: one hand-written class per tool. Rejected: the requirement is that everything which is usable with an
access-token is usable through MCP, and a hand-written list would drift.

### D4: A tool-call re-enters the request-pipeline in front of the authentication

`InternalRequestPipelineMiddleware` (registered in `CustomMiddlewares1`) publishes the part of the pipeline which follows
it: authentication, authorization and the execution of the endpoint. `ControllerActionCaller` builds a request for the
action (method, path, query, headers, body and the endpoint of the action), copies the credentials of the calling request
and sends it through that pipeline, wrapped by the exception-handler so that a refusal becomes the same status-code as for
a REST-request.

So the token is validated again and the role and the permissions of the access-token are checked for the action which is
really called, by the unchanged middlewares. The MCP-code contains no permission-check.

Alternative: a real http-request to the own address. Rejected: second hop, and the backend would have to know its own
address. Alternative: instantiate the controller and call the method. Rejected: the checks of the middlewares would have to
be repeated in the MCP-code, which is what must not happen.

Trade-off: the delegated request is not written to the request-log a second time; the request-log contains the MCP-request
with the name of the tool and its arguments.

### D5: Representation of the results

`MCPToolResultFactory`: text and json unchanged as text-content, images as image-content, other binary content as embedded
resource; binary content above `MCPMaximalSizeOfBinaryToolResultInBytes` (10 MiB) is answered with an error. A status which
is not a success becomes a tool-result with `isError` and the status and the body of the response.

## Risks / Trade-offs

- [The code of the folder `MCP` is the same in OpenDMS and in ConSurv] → It only depends on `GRYLibrary` and on the
  attribute `NotAccessibleWithUserAccessTokenAttribute`. It is a candidate to be moved into `GRYLibrary`.
- [Prompt-injection through contents which the AI reads] → Can not be prevented by the server. It is limited by the
  permissions of the access-token; the article recommends a token with the least permissions.
- [The `Origin`-header is not validated] → A browser can not send the access-token of the user, because it is not a cookie.
