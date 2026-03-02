shader_type canvas_item;

uniform float line_spacing : hint_range(1.0, 8.0) = 3.0;
uniform float line_opacity : hint_range(0.0, 1.0) = 0.12;
uniform float flicker_strength : hint_range(0.0, 0.1) = 0.015;
uniform float vignette_strength : hint_range(0.0, 1.0) = 0.3;

void fragment() {
    // Scanlines effect
    float scanline = 1.0 - (step(0.5, fract(FRAGCOORD.y / line_spacing)) * line_opacity);

    // Subtle CRT flicker
    float flicker = 1.0 - (flicker_strength * sin(TIME * 7.0));

    // Vignette (darker corners)
    vec2 uv = UV * 2.0 - 1.0;
    float vignette = 1.0 - dot(uv, uv) * vignette_strength;

    float alpha = (1.0 - scanline) + (1.0 - flicker * vignette) * 0.1;
    COLOR = vec4(0.0, 0.0, 0.0, clamp(alpha, 0.0, 0.4));
}
