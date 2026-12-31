# TalonOneSdk.Model.IntegrationHubMarketplaceConnection

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Key** | **string** | The key of the connection type. | 
**Label** | **string** | The label of the connection type. | 
**Inputs** | [**List&lt;IntegrationHubMarketplaceConnectionInput&gt;**](IntegrationHubMarketplaceConnectionInput.md) | The inputs that the user fills in for the connection. | 
**Oauth2Type** | **string** | The OAuth 2.0 grant type. Absent for connections that do not use OAuth 2.0. | [optional] 
**ScopedConfigVariableId** | **string** | The ID of the customer connection type. Set when the configuration variable takes a customer connection, which the customer creates once and links to any number of instances with &#x60;customerConnectionId&#x60;. | [optional] 
**Scope** | **string** | The scope of a customer connection type, for example &#x60;CUSTOMER&#x60;. | [optional] 
**ManagedBy** | **string** | Who manages the connections of a customer connection type, for example &#x60;CUSTOMER&#x60; or &#x60;ORG&#x60;. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

