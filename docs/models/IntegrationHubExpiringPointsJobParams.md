# TalonOneSdk.Model.IntegrationHubExpiringPointsJobParams
The parameters of an `expiring_points` job. The job processes the events in the window `(after, before]`: `after` is exclusive and `before` is inclusive. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**LoyaltyProgramId** | **long** | The ID of the loyalty program the job runs for. | 
**After** | **DateTime** | The exclusive lower bound of the event window. | 
**Before** | **DateTime** | The inclusive upper bound of the event window. Must be later than &#x60;after&#x60;.  | 
**SubledgerId** | **string** | The ID of the subledger the job runs for. When not set, the job runs for all subledgers. An empty string selects the main ledger.  | [optional] 
**MinimumPoints** | **decimal** | Only ledger entries with more than this number of points are included. Defaults to 0.  | [optional] [default to 0M]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

