# TalonOneSdk.Model.IntegrationHubMarketplaceConfigVariable

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The ID of the instance configuration variable. | 
**Key** | **string** | The key of the configuration variable, used by page elements and when saving values. | 
**DataType** | **string** | The data type of the configuration variable, for example &#x60;STRING&#x60;, &#x60;BOOLEAN&#x60;, &#x60;PICKLIST&#x60; or &#x60;CONNECTION&#x60;. | 
**Description** | **string** | The help text of the configuration variable. | [optional] 
**Header** | **string** | The heading shown above the configuration variable. | [optional] 
**DefaultValue** | **string** | The default value of the configuration variable. | [optional] 
**CollectionType** | **string** | The collection type of the configuration variable, if it holds several values. | [optional] 
**OrgOnly** | **bool** | Indicates whether only the organization can set the configuration variable. | [optional] 
**PickList** | **List&lt;string&gt;** | The allowed values of a &#x60;PICKLIST&#x60; configuration variable. | [optional] 
**Meta** | **Object** | Additional display settings of the configuration variable, as defined in the Integration Hub. | [optional] 
**Value** | **string** | The current value of the configuration variable. | [optional] 
**Status** | **string** | The status of a &#x60;CONNECTION&#x60; configuration variable, for example &#x60;PENDING&#x60; or &#x60;ACTIVE&#x60;. | [optional] 
**AuthorizeUrl** | **string** | The URL to open to authorize an OAuth 2.0 connection. | [optional] 
**Inputs** | [**List&lt;IntegrationHubMarketplaceInput&gt;**](IntegrationHubMarketplaceInput.md) | The current values of the inputs of a &#x60;CONNECTION&#x60; configuration variable. | [optional] 
**Connection** | [**IntegrationHubMarketplaceConnection**](IntegrationHubMarketplaceConnection.md) |  | [optional] 
**CustomerConnectionId** | **string** | The ID of the customer connection linked to the configuration variable. | [optional] 
**DataSourceId** | **string** | The ID of the data source that provides the options of the configuration variable. | [optional] 
**DataSourceType** | **string** | The type of content that the data source returns, for example &#x60;picklist&#x60; or &#x60;jsonForm&#x60;. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

