#version 330 core
in vec3 color;
in float waterMask;
in float depth;
in vec3 worldPos;

out vec4 FragColor;

uniform float time;

// ---- light (world space, does not rotate with the model) ----
uniform vec3  lightPos;
uniform vec3  lightColor     = vec3(1.0, 0.95, 0.85);
uniform float lightIntensity = 1.2;
uniform float lightRadius    = 3.0;   // falloff distance
uniform float ambient        = 0.35;

// ---- tweakables ----
const float SHALLOW_LIGHTEN = 0.20;
const float DEEP_EXPONENT   = 1.8;
const float DEEP_BRIGHTNESS = 0.9;
const float DEEP_RANGE      = 0.8;
const float WAVE_FREQ       = 25.0;
const float WAVE_SPEED      = 1.5;
const float WAVE_AMOUNT     = 0.12;

vec3 waterGradient(vec3 base, float d)
{
	vec3 shallow = mix(base, vec3(1.0), SHALLOW_LIGHTEN);
	vec3 deep    = pow(base, vec3(DEEP_EXPONENT)) * DEEP_BRIGHTNESS;
	return mix(shallow, deep, smoothstep(0.0, DEEP_RANGE, d));
}

float waveBands(float d, float t)
{
	return sin(d * WAVE_FREQ + t * WAVE_SPEED) * 0.5 + 0.5;
}

void main()
{
	// --- albedo (water gradient + waves) ---
	vec3 water = waterGradient(color, depth);
	water *= 1.0 + (waveBands(depth, time) - 0.5) * WAVE_AMOUNT;
	vec3 albedo = mix(color, clamp(water, 0.0, 1.0), waterMask);

	// --- point light (world space) ---
	// Flat-shaded normal from screen-space derivatives
	vec3 N = normalize(cross(dFdx(worldPos), dFdy(worldPos)));

	vec3  toLight = lightPos - worldPos;
	float dist    = length(toLight);
	vec3  L       = toLight / dist;

	float diffuse = max(dot(N, L), 0.0);

	// Smooth falloff that reaches exactly 0 at lightRadius
	float atten = clamp(1.0 - dist / lightRadius, 0.0, 1.0);
	atten *= atten;

	vec3 lighting = vec3(ambient) + lightColor * lightIntensity * diffuse * atten;

	FragColor = vec4(albedo * lighting, 1.0);
}