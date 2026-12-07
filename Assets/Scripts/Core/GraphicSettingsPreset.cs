public readonly struct GraphicSettingsPreset {
    public readonly bool Bloom;
    public readonly bool Blur;
    public readonly bool Vignette;
    public readonly bool Shadow;

    public readonly float ShadowDistance;
    public readonly float GameResolut;

    public readonly int GraphicPresets;
    public readonly int ShadowResolution;

    public GraphicSettingsPreset(bool bloom, bool blur, bool vignette, bool shadow,
        float shadowDistSl, float gameResolutSl, int graphicPresets,
        int shadowResolution) {
        Bloom = bloom;
        Blur = blur;
        Vignette = vignette;
        Shadow = shadow;
        ShadowDistance = shadowDistSl;
        GameResolut = gameResolutSl;
        GraphicPresets = graphicPresets;
        ShadowResolution = shadowResolution;
    }
}