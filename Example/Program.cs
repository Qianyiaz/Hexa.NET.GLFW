using Vertex.NET.GLFW;

Glfw.Init();

Glfw.WindowHint(GlfwWindowHintBool.GlfwFocused, true);    // Make window focused on start
Glfw.WindowHint(GlfwWindowHintBool.GlfwResizable, true);  // Make window resizable

var window = Glfw.CreateWindow(800, 600, "GLFW Example", null, null);
if (window.IsNull)
{
    Console.WriteLine("Failed to create GLFW window.");
    Glfw.Terminate();
    return;
}

window.MakeContextCurrent();

// Main loop
while (!window.ShouldClose())
{
    // Poll for and process events
    Glfw.PollEvents();

    if (window.GetKey(GlfwKey.Escape) == GlfwInputAction.GlfwPress)
        window.SetShouldClose(true); // Request to close the window

    // Swap front and back buffers (double buffering)
    window.SwapBuffers();
}

// Clean up and terminate GLFW
window.Destroy();
Glfw.Terminate();