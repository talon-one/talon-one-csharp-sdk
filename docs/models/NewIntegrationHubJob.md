# TalonOneSdk.Model.NewIntegrationHubJob
The parameters of an asynchronous integration hub delivery job. The `type` field picks the job type and the shape of `params`. 

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | The type of integration hub job. | 
**Params** | [**IntegrationHubExpiringPointsJobParams**](IntegrationHubExpiringPointsJobParams.md) |  | 
**BatchSize** | **long** | The number of events processed per batch. | [optional] [default to 1000]

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

