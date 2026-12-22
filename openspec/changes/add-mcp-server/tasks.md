# Tasks

## 1. Delegation

- [x] 1.1 Publish the pipeline behind the exception-handler (`IInternalRequestPipeline`, `InternalRequestPipelineMiddleware`) and register the middleware in `CustomMiddlewares1`
- [x] 1.2 Implement `ControllerActionCaller` which builds the request for an action and sends it through that pipeline

## 2. Tools

- [x] 2.1 Implement `MCPToolCatalog` and `MCPToolFactory` which derive the tools from the controller-actions
- [x] 2.2 Implement `ActionDocumentation` which reads the descriptions from the xml-documentation-file
- [x] 2.3 Implement `MCPToolResultFactory` for the representation of the responses

## 3. Protocol and endpoint

- [x] 3.1 Implement `MCPServer` (`initialize`, `ping`, `tools/list`, `tools/call`, notifications, json-rpc-errors)
- [x] 3.2 Implement `MCPController` and register the services in `Program.cs`

## 4. Verification

- [x] 4.1 Add integration-testcases: protocol, list of the tools, delegation, role-check and permissions of the access-token
- [x] 4.2 Add unit-testcases for the representation of the results
- [ ] 4.3 Verify the configuration of the reference-article with a real AI-agent against a deployed instance

## 5. Documentation

- [x] 5.1 Write the reference-article `MCPServer.md` and link it in the index of the articles
- [x] 5.2 Add the feature to `Other/Reference/Reference.md` and to the changelog
