# TalonOneSdk.Model.ConnectedToSessionCheckEventBlock

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | A block discriminator of type &#x60;checkEvent&#x60;. | 
**Operator** | **string** | The operator applied to the event. Must be &#x60;connectedToSession&#x60;. | 
**Id** | **string** | Unique identifier for this block. | [optional] [readonly] 
**Tags** | **List&lt;string&gt;** | Semantic labels attached to this block. | [optional] [readonly] 
**EventType** | **string** | The event type to check against. Required for &#x60;ofType&#x60; and not allowed for &#x60;connectedToSession&#x60;. | [optional] 
**Matchers** | [**List&lt;Block&gt;**](Block.md) | Conditions on the event&#39;s attributes. All must pass. A bare &#x60;attribute&#x60; name refers to an event attribute. Not allowed for &#x60;connectedToSession&#x60;. In requests, each must be a &#x60;checkAttribute&#x60; block without &#x60;onFailure&#x60;. | [optional] 
**OnFailure** | [**List&lt;Block&gt;**](Block.md) | Promotion blocks evaluated when this block fails or returns false. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

