# TalonOneSdk.Model.OfTypeCheckEventBlock
A variant of `CheckEventBlock` for the `ofType` operator, which checks the type of the event.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**EventType** | **string** | The event type to check against. | 
**Operator** | **string** | The operator applied to the event. Must be &#x60;ofType&#x60;. | [optional] 
**Matchers** | [**List&lt;Block&gt;**](Block.md) | Conditions on the event&#39;s attributes. All must pass. A bare &#x60;attribute&#x60; name refers to an event attribute. In requests, each must be a &#x60;checkAttribute&#x60; block without &#x60;onFailure&#x60;. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

