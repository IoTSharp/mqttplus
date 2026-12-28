# MQTTPlus NuGet package

MQTTPlus packages the MQTTnet management plane and the MQTT+ web console into one reusable ASP.NET Core library.

The package provides:

- MQTTnet Broker lifecycle and operational APIs
- Embedded static console resources
- EF Core Identity models and user management endpoints
- Broker registrations, credentials references and weighted broker groups
- Extension methods for an ASP.NET Core host

The standalone MQTTPlus Server distribution composes MQTTnet and this package into a runnable Broker.

The embedded console is served from the configured management path. It does not require a separate frontend deployment.
