# TalonOneSdk.Model.RuleFailureReason
Details about why a rule failed.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CampaignID** | **long** | The ID of the campaign that contains the rule that failed. | 
**CampaignName** | **string** | The name of the campaign that contains the rule that failed. | 
**RulesetID** | **long** | The ID of the ruleset that contains the rule that failed. | 
**RuleIndex** | **long** | The index of the rule that failed within the ruleset. | 
**RuleName** | **string** | The name of the rule that failed within the ruleset. | 
**CouponID** | **long** | The ID of the coupon that was being evaluated at the time of the rule failure. | [optional] 
**CouponValue** | **string** | The code of the coupon that was being evaluated at the time of the rule failure. | [optional] 
**ReferralID** | **long** | The ID of the referral that was being evaluated at the time of the rule failure. | [optional] 
**ReferralValue** | **string** | The code of the referral that was being evaluated at the time of the rule failure. | [optional] 
**RewardId** | **long** | The ID of the reward that was being evaluated at the time of the rule failure. | [optional] 
**RewardIntegrationId** | **string** | The integration ID of the reward that was being evaluated at the time of the rule failure. | [optional] 
**ConditionIndex** | **long** | The index of the condition that failed. | [optional] 
**EffectIndex** | **long** | The index of the effect that failed. | [optional] 
**Details** | **string** | More details about the failure. | [optional] 
**EvaluationGroupID** | **long** | The ID of the evaluation group. For more information, see [Managing campaign evaluation](https://docs.talon.one/docs/product/applications/managing-campaign-evaluation). | [optional] 
**EvaluationGroupMode** | **string** | The evaluation mode of the evaluation group. For more information, see [Managing campaign evaluation](https://docs.talon.one/docs/product/applications/managing-campaign-evaluation). | [optional] 
**BudgetAction** | **string** | The limitable action of the budget limit that was reached. For example: - &#x60;setDiscount&#x60; - &#x60;setDiscountEffect&#x60; - &#x60;createCoupon&#x60; - &#x60;redeemCoupon&#x60; - &#x60;createReferral&#x60; - &#x60;redeemReferral&#x60; - &#x60;createLoyaltyPoints&#x60; - &#x60;createLoyaltyPointsEffect&#x60; - &#x60;redeemLoyaltyPoints&#x60; - &#x60;redeemLoyaltyPointsEffect&#x60; - &#x60;awardGiveaway&#x60; - &#x60;customEffect&#x60; - &#x60;callApi&#x60; - &#x60;addFreeItemEffect&#x60;  | [optional] 
**BudgetLimit** | **decimal** | The configured budget limit that was reached. | [optional] 
**BudgetCounter** | **decimal** | The value of the budget counter at the time the limit was reached. | [optional] 
**BudgetDelta** | **decimal** | The value that the budget counter was about to be increased by when the budget limit was reached. Adding this value to &#x60;budgetCounter&#x60; will exceed &#x60;budgetLimit&#x60;. | [optional] 
**BudgetEntities** | **List&lt;RuleFailureReason.BudgetEntitiesEnum&gt;** | The entities that the reached budget limit applies to. | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

