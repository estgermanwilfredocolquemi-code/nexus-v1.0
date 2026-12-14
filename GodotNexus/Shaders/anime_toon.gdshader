shader_type spatial;
render_mode diffuse_toon, specular_toon;

uniform sampler2D albedo_texture : source_color, hint_default_white, filter_linear_mipmap;
uniform vec4 albedo_tint : source_color = vec4(1.0, 1.0, 1.0, 1.0);

void fragment() {
    vec4 painted = texture(albedo_texture, UV) * albedo_tint;
    ALBEDO = painted.rgb;
    ALPHA = painted.a;
    ROUGHNESS = 0.84;
}
