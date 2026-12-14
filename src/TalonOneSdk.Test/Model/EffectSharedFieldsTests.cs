using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using TalonOneSdk.Client;
using TalonOneSdk.Model;
using Xunit;

namespace TalonOneSdk.Test.Model
{
    /// <summary>
    /// The fields shared by every effect must be readable on <see cref="Effect"/> itself, without
    /// checking which effect type it is, while the effect-specific props stay typed.
    ///
    /// Maintained in talon-service, see sdks/generator/codegen/csharp.
    /// </summary>
    public sealed class EffectSharedFieldsTests
    {
        private const string State = @"{
  ""createdCoupons"": [],
  ""createdReferrals"": [],
  ""effects"": [
  {
    ""campaignId"": 244,
    ""rulesetId"": 73,
    ""ruleIndex"": 2,
    ""ruleName"": ""Give 20% discount"",
    ""conditionIndex"": 786,
    ""effectType"": ""setDiscount"",
    ""triggeredByCoupon"": 4928,
    ""props"": {
      ""name"": ""20% off"",
      ""value"": 12.5,
      ""scope"": ""cartItems""
    }
  },
  {
    ""campaignId"": 245,
    ""rulesetId"": 74,
    ""ruleIndex"": 0,
    ""ruleName"": ""Reject expired coupons"",
    ""effectType"": ""rejectCoupon"",
    ""props"": {
      ""value"": ""SUMMER20"",
      ""rejectionReason"": ""CouponExpired""
    }
  }
]
}";

        private static readonly string OtherTypes = ("{'createdCoupons':[],'createdReferrals':[],'effects':[" +
            "{'campaignId':246,'rulesetId':75,'ruleIndex':1,'ruleName':'Custom effect','effectType':'customEffect'," +
            "'props':{'effectId':12,'name':'my_effect','payload':{'key':'value'}}}," +
            "{'campaignId':247,'rulesetId':76,'ruleIndex':3,'ruleName':'Roll back coupon','effectType':'rollbackCoupon'," +
            "'props':{'value':'SUMMER20'}}]}").Replace('\'', '"');

        private static JsonSerializerOptions Options()
        {
            ServiceCollection services = new ServiceCollection();
            new HostConfiguration(services);
            return services.BuildServiceProvider()
                .GetRequiredService<JsonSerializerOptionsProvider>().Options;
        }

        private static List<Effect> ReadEffects(string state = State)
        {
            // The same path as the response of UpdateCustomerSessionV2
            return JsonSerializer.Deserialize<IntegrationStateV2>(state, Options()).Effects;
        }

        [Fact]
        public void SharedFieldsAreReadableWithoutKnowingTheEffectType()
        {
            List<Effect> effects = ReadEffects();
            Assert.Equal(2, effects.Count);

            // Typed locals: the properties must have the declared types, not just equal values
            Effect discount = effects[0];
            long campaignId = discount.CampaignId;
            long rulesetId = discount.RulesetId;
            long ruleIndex = discount.RuleIndex;
            long? conditionIndex = discount.ConditionIndex;
            string ruleName = discount.RuleName;
            long? triggeredByCoupon = discount.TriggeredByCoupon;
            Assert.Equal(244, campaignId);
            Assert.Equal(73, rulesetId);
            Assert.Equal(2, ruleIndex);
            Assert.Equal(786, conditionIndex);
            Assert.Equal("Give 20% discount", ruleName);
            Assert.Equal("setDiscount", Convert.ToString(discount.EffectType), ignoreCase: true);
            Assert.Equal(4928, triggeredByCoupon);

            Effect rejected = effects[1];
            Assert.Equal(245, rejected.CampaignId);
            Assert.Equal(74, rejected.RulesetId);
            Assert.Equal(0, rejected.RuleIndex);
            Assert.Equal("Reject expired coupons", rejected.RuleName);
            Assert.Equal("rejectCoupon", Convert.ToString(rejected.EffectType), ignoreCase: true);
            Assert.Null(rejected.ConditionIndex);
            Assert.Null(rejected.TriggeredByCoupon);
        }

        [Fact]
        public void EffectSpecificPropsStayTyped()
        {
            List<Effect> effects = ReadEffects();

            SetDiscountEffectProps discount = effects[0].EffectSetDiscount.Props;
            Assert.Equal("20% off", discount.Name);
            Assert.Equal(12.5m, discount.Value);
            Assert.Equal("cartItems", discount.Scope);

            RejectCouponEffectProps rejected = effects[1].EffectRejectCoupon.Props;
            Assert.Equal("SUMMER20", rejected.Value);
            Assert.Equal("CouponExpired", Convert.ToString(rejected.RejectionReason), ignoreCase: true);
        }

        [Fact]
        public void SharedFieldsAreReadableWhenTheEffectIsBuiltInCode()
        {
            EffectSetDiscount discount = ReadEffects()[0].EffectSetDiscount;

            Effect effect = new Effect(discount);

            Assert.Equal(244, effect.CampaignId);
            Assert.Equal("Give 20% discount", effect.RuleName);
            Assert.Equal(786, effect.ConditionIndex);
            Assert.Equal("setDiscount", effect.EffectType);
        }

        [Fact]
        public void SharedFieldsFollowChangesMadeOnTheTypedEffect()
        {
            EffectSetDiscount discount = ReadEffects()[0].EffectSetDiscount;
            Effect effect = new Effect(discount);
            Assert.Equal(244, effect.CampaignId);

            discount.CampaignId = 5;
            discount.RuleName = "Renamed";

            Assert.Equal(5, effect.CampaignId);
            Assert.Equal("Renamed", effect.RuleName);
        }

        // ---- Regression guards: behaviour that must survive any refactor of the shared properties ----

        [Fact]
        public void EffectEntityStaysAvailableAfterParsing()
        {
            Effect effect = ReadEffects()[0];

            Assert.NotNull(effect.EffectEntity);
            Assert.Equal(244, effect.EffectEntity.CampaignId);
            Assert.Equal("Give 20% discount", effect.EffectEntity.RuleName);
        }

        [Fact]
        public void SharedFieldsAreReadableForEveryEffectTypeInTheSample()
        {
            List<Effect> effects = ReadEffects().Concat(ReadEffects(OtherTypes)).ToList();
            Assert.Equal(4, effects.Count);

            long[] campaignIds = { 244, 245, 246, 247 };
            string[] effectTypes = { "setDiscount", "rejectCoupon", "customEffect", "rollbackCoupon" };
            string[] ruleNames = { "Give 20% discount", "Reject expired coupons", "Custom effect", "Roll back coupon" };
            for (int i = 0; i < effects.Count; i++)
            {
                Assert.Equal(campaignIds[i], effects[i].CampaignId);
                Assert.Equal(ruleNames[i], effects[i].RuleName);
                Assert.Equal(effectTypes[i], Convert.ToString(effects[i].EffectType), ignoreCase: true);
            }
        }

        [Fact]
        public void SharedFieldsAreReadableFromAnEffectBuiltInCodeWithoutOptionalFields()
        {
            EffectRejectCoupon rejected = ReadEffects()[1].EffectRejectCoupon;

            Effect effect = new Effect(rejected);

            Assert.Equal(245, effect.CampaignId);
            Assert.Equal("Reject expired coupons", effect.RuleName);
            Assert.Null(effect.ConditionIndex);
            Assert.Null(effect.TriggeredByCoupon);
        }

        [Fact]
        public void TheWrapperStillSerializesToTheWireFormat()
        {
            using JsonDocument state = JsonDocument.Parse(State);
            List<Effect> effects = ReadEffects();

            for (int i = 0; i < effects.Count; i++)
            {
                JsonElement expected = state.RootElement.GetProperty("effects")[i];
                using JsonDocument actual = JsonDocument.Parse(JsonSerializer.Serialize(effects[i], Options()));

                Assert.Equal(
                    expected.EnumerateObject().Select(p => p.Name).OrderBy(n => n),
                    actual.RootElement.EnumerateObject().Select(p => p.Name).OrderBy(n => n));
                Assert.Equal(
                    expected.GetProperty("campaignId").GetInt64(),
                    actual.RootElement.GetProperty("campaignId").GetInt64());
            }
        }

        [Fact]
        public void TypedAccessorOfAnotherEffectTypeIsNull()
        {
            Effect discount = ReadEffects()[0];

            Assert.Null(discount.EffectRejectCoupon);
            Assert.NotNull(discount.EffectSetDiscount);
        }

        [Fact]
        public void AnUnknownEffectTypeIsStillRejected()
        {
            string unknown = ("{'campaignId':1,'rulesetId':2,'ruleIndex':0,'ruleName':'future'," +
                "'effectType':'doesNotExist','props':{}}").Replace('\'', '"');

            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Effect>(unknown, Options()));
        }

        [Fact]
        public void SharedFieldsFollowChangesMadeOnTheTypedEffectAfterParsing()
        {
            Effect effect = ReadEffects()[0];

            effect.EffectSetDiscount.CampaignId = 5;
            effect.EffectSetDiscount.RuleName = "Renamed";

            Assert.Equal(5, effect.CampaignId);
            Assert.Equal("Renamed", effect.RuleName);
        }

        [Fact]
        public void EveryEffectTypeExposesTheSharedFields()
        {
            // One instance of every typed effect the wrapper can hold, found through the wrapper itself
            int typedEffects = typeof(Effect).GetProperties()
                .Count(p => p.PropertyType != typeof(EffectEntity) && p.PropertyType.GetProperty("CampaignId") != null);
            Assert.True(typedEffects > 0);

            int checkedEffects = 0;
            foreach (ConstructorInfo constructor in typeof(Effect).GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
            {
                ParameterInfo[] parameters = constructor.GetParameters();
                if (parameters.Length != 1 || parameters[0].ParameterType.GetProperty("CampaignId") == null)
                {
                    continue;
                }

                Type typedEffect = parameters[0].ParameterType;
                object variant = RuntimeHelpers.GetUninitializedObject(typedEffect);
                typedEffect.GetProperty("CampaignId").SetValue(variant, 31L);
                typedEffect.GetProperty("RuleName").SetValue(variant, "rule of " + typedEffect.Name);

                Effect effect = (Effect)constructor.Invoke(new[] { variant });

                Assert.True(effect.CampaignId == 31, typedEffect.Name);
                Assert.True(effect.RuleName == "rule of " + typedEffect.Name, typedEffect.Name);
                checkedEffects++;
            }

            Assert.Equal(typedEffects, checkedEffects);
        }
    }
}
