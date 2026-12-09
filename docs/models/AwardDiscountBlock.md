# TalonOneSdk.Model.AwardDiscountBlock

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Type** | **string** | Identifies the block variant and determines which additional properties are present in it. | 
**Name** | **string** | The human-readable label attached to the discount. | 
**Value** | [**AwardDiscountBlock1Value**](AwardDiscountBlock1Value.md) |  | 
**Partial** | **bool** | Whether to apply a partial discount when the requested value exceeds the configured budget. | 
**Target** | [**AwardDiscountTarget**](AwardDiscountTarget.md) |  | 
**Id** | **string** | Unique identifier for this block. | [optional] [readonly] 
**Tags** | **List&lt;string&gt;** | Semantic labels attached to this block. | [optional] [readonly] 
**Scope** | **string** | The scope the discount applies to. Determined by the &#x60;target&#x60;.   For a &#x60;cart&#x60; target, the discount applies to the whole session: - &#x60;item&#x60; applies to the cart items only. - &#x60;additionalCost&#x60; applies to the additional costs only. - &#x60;cart&#x60; applies to both cart items and additional costs.  For per-item targets (&#x60;allItems&#x60;, &#x60;selector&#x60;, &#x60;globalFilter&#x60;, and &#x60;bundle&#x60;), the discount applies to each matched item: - &#x60;item&#x60; applies to the item&#39;s price, excluding its additional costs. - &#x60;additionalCost&#x60; applies to the item&#39;s additional costs only. - &#x60;cart&#x60; applies to the item&#39;s price and its additional costs.   If omitted, the Application&#39;s default discount scope is used. Not supported for prorated targets or for the &#x60;additionalCost&#x60; target. | [optional] 
**ExcludedFromPriceHistory** | **bool** | When set to &#x60;true&#x60;, the applied discount is excluded from the item&#39;s [price history](https://docs.talon.one/docs/dev/integration-guides/best-prior-price#price-history). | [optional] 

[[Back to Model list]](../../README.md#documentation-for-models) [[Back to API list]](../../README.md#documentation-for-api-endpoints) [[Back to README]](../../README.md)

