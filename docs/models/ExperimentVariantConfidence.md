# TalonOneSdk.Model.ExperimentVariantConfidence

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**VariantId** | **long** | The ID of the variant. | 
**Order** | **long** | The position of this variant in the experiment. Always ≥ 1 since the baseline variant (&#x60;order: 0&#x60;) is excluded from this array. | 
**Confidence** | [**ExperimentVariantResultConfidence**](ExperimentVariantResultConfidence.md) | The statistical confidence of this variant&#39;s performance relative to the baseline variant (&#x60;order: 0&#x60;). | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

