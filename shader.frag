    //Fragment shader is all about calculating the color output for the pixels
    //Declaration of shader version and core profile functionality
#version 330 core

//Fragment Shader version declaration
//==============================================================

    //The input variable from Vertex Shader (same name and type)
in vec3 ourColor;

    //Vec4 that defines the final color output that we should calculate ourselves
out vec4 FragColor;

//In-and outgoing variables
//==============================================================

    //Shader entry point
void main()
{
        //Colors in computer graphics are represented as a vector of 4 values:
        //- red
        //- green
        //- blue
        //- alpha (opacity)
    FragColor = vec4(ourColor, 1.0);
}

//main() method entry point
//==============================================================