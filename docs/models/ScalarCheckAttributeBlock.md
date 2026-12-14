# TalonOneSdk.Model.ScalarCheckAttributeBlock
Variant of `CheckAttributeBlock` for operators that compare an attribute against a single value.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Operator** | **string** | The comparison operator applied to the attribute. | [optional] 
**Value** | **Object** | The comparison value for this operator. To compare only some parts of a time, use a &#x60;MaskedTime&#x60; object with &#x60;equals&#x60; or &#x60;not(equals)&#x60;, or a list of them with &#x60;oneOf&#x60; or &#x60;not(oneOf)&#x60;. With &#x60;equals&#x60; or &#x60;not(equals)&#x60;, an RFC3339 timestamp matches on the date only. | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

