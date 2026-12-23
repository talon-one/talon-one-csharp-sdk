# TalonOneSdk.Model.UpdateTierBlock

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | Identifies the block variant and determines which additional properties are present in it. | 
**Operator** | **string** | The action to perform. | 
**Subledger** | **string** | The name of the subledger to update the tier in, if subledgers are enabled for the loyalty program. Can be empty if this block boosts the tier in the loyalty program&#39;s main ledger instead of a subledger. | 
**Tier** | [**TierBlockReference**](TierBlockReference.md) | The tier to update. | 
**Reason** | **string** | The reason for the tier update.  | 
**Id** | **string** | Unique identifier for this block. | [optional] [readonly] 
**Tags** | **List&lt;string&gt;** | Semantic labels attached to this block. | [optional] [readonly] 
**Program** | [**UpdateTierBlock1Program**](UpdateTierBlock1Program.md) |  | [optional] 
**ExpiryDate** | **Object** | Expiration date of the loyalty tier boost. | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

