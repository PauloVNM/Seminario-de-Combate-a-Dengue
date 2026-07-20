Shader "Custom/AguaStencil" {
    Properties { _Color ("Color", Color) = (0,0.5,1,0.5) }
    SubShader {
        Tags { "RenderType"="Transparent" "Queue"="Geometry" }
        Blend SrcAlpha OneMinusSrcAlpha
        Stencil {
            Ref 1
            Comp equal
        }
        Pass {
            Color [_Color]
        }
    }
}