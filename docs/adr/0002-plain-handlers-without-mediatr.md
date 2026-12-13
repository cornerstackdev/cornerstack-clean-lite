# 2. Plain handlers, no MediatR

Status: accepted

## Context
Each use case needs one obvious place in the code. A mediator library adds a dependency and hides which class handles a request.

## Decision
Each use case is a class implementing `IHandler<TRequest, TResponse>`, registered in `AddApplication` and injected into the endpoint that needs it.

## Consequences
You can follow a call from endpoint to handler in the IDE. There is no pipeline for cross-cutting behaviour, and each new handler needs its own registration line.
