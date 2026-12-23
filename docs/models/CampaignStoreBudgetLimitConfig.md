# TalonOneSdk.Model.CampaignStoreBudgetLimitConfig

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Action** | **string** | The limitable action to which this [budget limit](https://docs.talon.one/docs/product/campaigns/settings/manage-campaign-budgets) applies. For example: - &#x60;setDiscount&#x60; - &#x60;setDiscountEffect&#x60; - &#x60;createCoupon&#x60; - &#x60;redeemCoupon&#x60; - &#x60;createReferral&#x60; - &#x60;redeemReferral&#x60; - &#x60;createLoyaltyPoints&#x60; - &#x60;createLoyaltyPointsEffect&#x60; - &#x60;redeemLoyaltyPoints&#x60; - &#x60;redeemLoyaltyPointsEffect&#x60; - &#x60;awardGiveaway&#x60; - &#x60;customEffect&#x60; - &#x60;callApi&#x60; - &#x60;addFreeItemEffect&#x60;  | 
**Limit** | **decimal** | The value to set for the limit. | 
**Entities** | **List&lt;CampaignStoreBudgetLimitConfig.EntitiesEnum&gt;** | The entity that this limit applies to. | 
**Imported** | **bool** | Indicates whether this limit configuration is managed via a CSV file. | 
**Period** | **string** | The period on which the budget limit recurs. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

