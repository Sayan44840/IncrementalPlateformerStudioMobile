#ifndef GAME_CEL_LIGHTING_INCLUDED
#define GAME_CEL_LIGHTING_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float3 CelShadeOneLight(Light light, float3 normalWS)
{
    float diffuse = saturate(dot(normalize(normalWS), light.direction));
    float amount = diffuse * light.distanceAttenuation * light.shadowAttenuation;

    // Trois paliers nets : ombre, demi-teinte et lumière.
    float band = amount < 0.18 ? 0.25 : (amount < 0.55 ? 0.65 : 1.0);
    return light.color * band;
}

void CelLighting_float(float3 PositionWS, float3 NormalWS, float3 Albedo, out float3 Color)
{
    float3 normalWS = normalize(NormalWS);
    float3 lighting = 0.0;

    float4 shadowCoord = TransformWorldToShadowCoord(PositionWS);
    Light mainLight = GetMainLight(shadowCoord);
    lighting += CelShadeOneLight(mainLight, normalWS);

    uint lightCount = GetAdditionalLightsCount();
    for (uint lightIndex = 0; lightIndex < lightCount; lightIndex++)
    {
        Light additionalLight = GetAdditionalLight(lightIndex, PositionWS);
        lighting += CelShadeOneLight(additionalLight, normalWS);
    }

    Color = Albedo * lighting;
}

#endif
