#version 330 core
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aColor;
layout (location = 2) in float aDepth;

out vec3 color;
out float waterMask;
out float depth;
out vec3 worldPos;

uniform mat4 mvp;
uniform mat4 model;     // new: the model matrix only

void main()
{
	waterMask = smoothstep(0.0, 0.01, aDepth);
	depth = aDepth;
	color = aColor;
	worldPos = vec3(model * vec4(aPos, 1.0));
	gl_Position = mvp * vec4(aPos, 1.0);
}