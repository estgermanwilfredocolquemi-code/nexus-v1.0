shader_type spatial;
render_mode cull_front, unshaded;

uniform vec4 ink_color : source_color = vec4(0.035, 0.025, 0.08, 1.0);
uniform float outline_width = 0.018;

void vertex() {
    VERTEX += NORMAL * outline_width;
}

void fragment() {
    ALBEDO = ink_color.rgb;
}
