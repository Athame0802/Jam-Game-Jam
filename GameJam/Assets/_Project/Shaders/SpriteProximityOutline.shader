Shader "Custom/SpriteProximityOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _OutlineColor ("Outline Color", Color) = (1,1,1,1)
        _OutlineSize ("Outline Size", Range(0,10)) = 1
        _OutlineEnabled ("Outline Enabled", Range(0,1)) = 0

        [MaterialToggle] PixelSnap ("Pixel Snap", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM

            #pragma vertex SpriteVert
            #pragma fragment frag
            #pragma target 2.0
            #pragma multi_compile_instancing
            #pragma multi_compile _ PIXELSNAP_ON

            #include "UnitySprites.cginc"
            
            float4 _MainTex_TexelSize;

            fixed4 _OutlineColor;
            float _OutlineSize;
            float _OutlineEnabled;

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 sprite = SampleSpriteTexture(IN.texcoord) * IN.color;

                float2 offset = _MainTex_TexelSize.xy * _OutlineSize;

                float surroundingAlpha = 0;
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(offset.x, 0)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(-offset.x, 0)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(0, offset.y)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(0, -offset.y)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(offset.x, offset.y)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(-offset.x, offset.y)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(offset.x, -offset.y)).a
                );
                surroundingAlpha = max(
                    surroundingAlpha,
                    tex2D(_MainTex, IN.texcoord + float2(-offset.x, -offset.y)).a
                );

                float outlineMask =
                    saturate(surroundingAlpha - sprite.a) * _OutlineEnabled;

                fixed4 outline = _OutlineColor;
                outline.a *= outlineMask;
                outline.rgb *= outline.a;

                sprite.rgb *= sprite.a;

                return sprite + outline * (1.0 - sprite.a);
            }

            ENDCG
        }
    }
}