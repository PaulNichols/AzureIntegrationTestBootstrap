# APIM Self-Hosted Gateway Smoke

This example is intentionally documentation-first.

Azure API Management self-hosted gateway is useful for smoke-testing policies and edge behaviour, but it is not a true local emulator of the managed APIM service.

You still need:

- a real APIM instance
- a gateway deployment token
- outbound connectivity to the APIM control plane

Use this profile when you want to validate gateway-specific behaviour in a containerised environment without pretending the full APIM platform is running locally.

Useful references:

- [Self-hosted gateway overview](https://learn.microsoft.com/azure/api-management/self-hosted-gateway-overview)
- [Deploy self-hosted gateway to Azure Container Apps](https://learn.microsoft.com/azure/api-management/how-to-deploy-self-hosted-gateway-container-apps)
