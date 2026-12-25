// The original server targets Microsoft.NET.Sdk.Web, whose implicit usings already include these
// namespaces. The offline core is a plain class library (so it can be referenced from Android),
// so it declares the same set here.
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;