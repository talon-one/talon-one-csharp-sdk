# TalonOneSdk.Model.LoyaltyTransactionReference
An addition transaction referenced by a deduction, with the points taken from it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TransactionUUID** | **Guid** | The identifier of the addition transaction in the loyalty ledger. | 
**Amount** | **decimal** | The number of points deducted from this addition transaction. | 
**Created** | **DateTime** | The timestamp when the addition transaction was created. | 
**ExpiryDate** | **DateTime** | The expiry date of the points in the addition transaction. This property is  returned only when the points have an expiry date.  | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

