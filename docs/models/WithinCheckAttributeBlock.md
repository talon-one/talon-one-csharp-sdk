# TalonOneSdk.Model.WithinCheckAttributeBlock
Variant of `CheckAttributeBlock` for the `within` and `not(within)` operators, which require both a start and end value.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Start** | [**WithinCheckAttributeBlockStart**](WithinCheckAttributeBlockStart.md) |  | 
**End** | [**WithinCheckAttributeBlockEnd**](WithinCheckAttributeBlockEnd.md) |  | 
**Operator** | **string** | The range comparison operator. Must be &#x60;within&#x60; or &#x60;not(within)&#x60;. | [optional] 
**StartInclusive** | **bool** | Whether the range for &#x60;within&#x60; and &#x60;not(within)&#x60; includes &#x60;start&#x60;. Must be &#x60;true&#x60; for &#x60;MaskedTime&#x60; bounds and &#x60;false&#x60; otherwise. Defaults to the required value. | [optional] 
**EndInclusive** | **bool** | Whether the range for &#x60;within&#x60; and &#x60;not(within)&#x60; includes &#x60;end&#x60;. Must be &#x60;true&#x60; for &#x60;MaskedTime&#x60; bounds and &#x60;false&#x60; otherwise. Defaults to the required value. | [optional] 
**TimezoneInsensitive** | **bool** | Only &#x60;false&#x60; is valid for &#x60;within&#x60; and &#x60;not(within)&#x60;. Omitting it has the same effect. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

