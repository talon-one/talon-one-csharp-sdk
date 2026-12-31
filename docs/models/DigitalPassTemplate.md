# TalonOneSdk.Model.DigitalPassTemplate

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**TemplateId** | **Guid** | The ID of the digital pass template. | 
**LoyaltyProgramId** | **long** | The ID of the loyalty program the digital pass template belongs to. | 
**Name** | **string** | The name of the digital pass template. | 
**Platform** | **string** | The wallet platform of the digital pass template. | 
**Status** | **string** | The status of the digital pass template.  An archived template cannot be used to generate new digital passes.  | 
**Body** | **Dictionary&lt;string, Object&gt;** | The digital pass template configuration, including its version, variables, assets, and platform-specific payload.  | 
**CreatedAt** | **DateTime** | The date and time the digital pass template was created. | 
**UpdatedAt** | **DateTime** | The date and time the digital pass template was last updated. | 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

