    //Declaration of shader version and core profile functionality
#version 330 core

//Vertex Shader version declaration
//==============================================================

    //Input vertex attribue, the position variable has attribute position 0 (XYZ)
layout (location = 0) in vec3 aPosition;

    //The color variable has attribute position 1 (RGB)
layout (location = 1) in vec3 aColor;

//Ingoing variables from OpenGL
//==============================================================

    //Specify a color output to the fragment shader (RGB)
out vec3 ourColor;

//In-and outgoing variables
//==============================================================

    //Shader entry point
void main()
{
        //Built-in variable (gl_Position) that represents the final position of the vertex
        //gl_Position is a vec4, our input is a vec3, so using the function vec4()
        //and adding another vertex koordinate makes it complete (RGB+A)
    gl_Position = vec4(aPosition, 1.0);
        //Set ourColor to the input color we got from the vertex data
    ourColor = aColor;
}

//main() method entry point
//==============================================================