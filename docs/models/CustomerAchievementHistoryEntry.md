# TalonOneSdk.Model.CustomerAchievementHistoryEntry

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Status** | **string** | The status of the customer&#39;s progress in the achievement:  - &#x60;inprogress&#x60;: The customer has started the achievement and has not yet   reached the target. - &#x60;completed&#x60;: The customer has reached the target. - &#x60;expired&#x60;: The period ended before the customer reached the target. - &#x60;not_started&#x60;: The customer has not started the achievement yet, or the previous period of a recurring achievement has ended and they have not made progress in the new period yet.  | 
**Progress** | **decimal** | The current progress of the customer in the achievement. | 
**ProgressTrackerId** | **long** | The ID of the customer&#39;s progress tracker for this achievement. | 
**StartDate** | **DateTime** | Timestamp at which the customer started the achievement. | [optional] 
**CompletionDate** | **DateTime** | Timestamp at which point the customer completed the achievement. | [optional] 
**EndDate** | **DateTime** | Timestamp at which point the achievement ends and resets for the customer. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

