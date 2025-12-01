#!/bin/bash
# Run from repo root
dotnet new sln -n BancoChu
dotnet new webapi -o src/BancoChu.Api -n BancoChu.Api --no-https
dotnet new classlib -o src/BancoChu.Application -n BancoChu.Application
dotnet new classlib -o src/BancoChu.Domain -n BancoChu.Domain
dotnet new classlib -o src/BancoChu.Infrastructure -n BancoChu.Infrastructure
dotnet new classlib -o src/BancoChu.CrossCutting -n BancoChu.CrossCutting
dotnet new xunit -o tests/BancoChu.Tests -n BancoChu.Tests

dotnet sln BancoChu.sln add src/**/**.csproj tests/**/**.csproj
echo "Solution created and projects added."
