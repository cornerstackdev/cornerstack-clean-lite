# 1. Clean Architecture layers

Status: accepted

## Context
A starter gets copied into many projects. Business rules should survive a change of database, web framework or identity library.

## Decision
Four projects: Domain, Application, Infrastructure and Api. Dependencies point inward. Domain references nothing, Application references Domain and defines the interfaces it needs, Infrastructure implements them, and Api wires everything together.

## Consequences
Domain and Application are tested without a database or web server. A small feature touches several projects, which is more ceremony than a single-project API.
