using Generator.Patching;
using HexaGen;
using HexaGen.Patching;

BatchGenerator batch = new();
batch.Start()
    .Setup<CsCodeGenerator>("generator.json")
    .AddPrePatch(new NamingPatch(["Glfw", "GLFW"], NamingPatchOptions.None, (NamingPatchMode)3))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwClientApi", "int", [], [
        "GLFW_NO_API",
        "GLFW_OPENGL_API",
        "GLFW_OPENGL_ES_API"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwErrorCode", "int", [], [
        "GLFW_NO_ERROR",
        "GLFW_NOT_INITIALIZED",
        "GLFW_NO_CURRENT_CONTEXT",
        "GLFW_INVALID_ENUM",
        "GLFW_INVALID_VALUE",
        "GLFW_OUT_OF_MEMORY",
        "GLFW_API_UNAVAILABLE",
        "GLFW_VERSION_UNAVAILABLE",
        "GLFW_PLATFORM_ERROR",
        "GLFW_FORMAT_UNAVAILABLE",
        "GLFW_NO_WINDOW_CONTEXT",
        "GLFW_CURSOR_UNAVAILABLE",
        "GLFW_FEATURE_UNAVAILABLE",
        "GLFW_FEATURE_UNIMPLEMENTED",
        "GLFW_PLATFORM_UNAVAILABLE",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwConnectedState", "int", [], [
        "GLFW_CONNECTED", "GLFW_DISCONNECTED"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwContextApi", "int", [], [
        "GLFW_NATIVE_CONTEXT_API", "GLFW_EGL_CONTEXT_API", "GLFW_OSMESA_CONTEXT_API"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwCursorShape", "int", [], [
        "GLFW_ARROW_CURSOR", "GLFW_IBEAM_CURSOR", "GLFW_CROSSHAIR_CURSOR",
        "GLFW_POINTING_HAND_CURSOR", "GLFW_RESIZE_EW_CURSOR", "GLFW_RESIZE_NS_CURSOR",
        "GLFW_RESIZE_NWSE_CURSOR", "GLFW_RESIZE_NESW_CURSOR", "GLFW_RESIZE_ALL_CURSOR",
        "GLFW_NOT_ALLOWED_CURSOR","GLFW_HAND_CURSOR","GLFW_VRESIZE_CURSOR","GLFW_HRESIZE_CURSOR"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwInputAction", "int", [], [
        "GLFW_RELEASE", "GLFW_PRESS", "GLFW_REPEAT"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwOpenGlProfile", "int", [], [
        "GLFW_OPENGL_CORE_PROFILE", "GLFW_OPENGL_COMPAT_PROFILE", "GLFW_OPENGL_ANY_PROFILE"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwRobustness", "int", [], [
        "GLFW_NO_ROBUSTNESS", "GLFW_NO_RESET_NOTIFICATION", "GLFW_LOSE_CONTEXT_ON_RESET"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwLockKeyAttribute", "int", [], [
        "GLFW_CAPS_LOCK", "GLFW_NUM_LOCK", "GLFW_SCROLL_LOCK"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowHintBool", "int", [], [
        "GLFW_FOCUSED",
        "GLFW_ICONIFIED",
        "GLFW_RESIZABLE",
        "GLFW_VISIBLE",
        "GLFW_DECORATED",
        "GLFW_AUTO_ICONIFY",
        "GLFW_FLOATING",
        "GLFW_MAXIMIZED",
        "GLFW_CENTER_CURSOR",
        "GLFW_TRANSPARENT_FRAMEBUFFER",
        "GLFW_HOVERED",
        "GLFW_FOCUS_ON_SHOW",
        "GLFW_OPENGL_FORWARD_COMPAT",
        "GLFW_CONTEXT_DEBUG",
        "GLFW_CONTEXT_NO_ERROR",
        "GLFW_SCALE_TO_MONITOR",
        "GLFW_SCALE_FRAMEBUFFER",
        "GLFW_COCOA_RETINA_FRAMEBUFFER",
        "GLFW_COCOA_GRAPHICS_SWITCHING",
        "GLFW_WIN32_KEYBOARD_MENU",
        "GLFW_WIN32_SHOWDEFAULT",
        "GLFW_STEREO",
        "GLFW_DOUBLEBUFFER",
        "GLFW_SRGB_CAPABLE",
        "GLFW_OPENGL_DEBUG_CONTEXT"
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowHintInt", "int", [], [
        "GLFW_POSITION_X",
        "GLFW_POSITION_Y",
        "GLFW_CONTEXT_VERSION_MAJOR",
        "GLFW_CONTEXT_VERSION_MINOR",
        "GLFW_CONTEXT_REVISION",
        "GLFW_RED_BITS",
        "GLFW_GREEN_BITS",
        "GLFW_BLUE_BITS",
        "GLFW_ALPHA_BITS",
        "GLFW_DEPTH_BITS",
        "GLFW_STENCIL_BITS",
        "GLFW_ACCUM_RED_BITS",
        "GLFW_ACCUM_GREEN_BITS",
        "GLFW_ACCUM_BLUE_BITS",
        "GLFW_ACCUM_ALPHA_BITS",
        "GLFW_AUX_BUFFERS",
        "GLFW_SAMPLES",
        "GLFW_REFRESH_RATE",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowAttributeGetBool", "int", [], [
        "GLFW_FOCUSED",
        "GLFW_ICONIFIED",
        "GLFW_RESIZABLE",
        "GLFW_VISIBLE",
        "GLFW_DECORATED",
        "GLFW_AUTO_ICONIFY",
        "GLFW_FLOATING",
        "GLFW_MAXIMIZED",
        "GLFW_CONTEXT_NO_ERROR",
        "GLFW_MOUSE_PASSTHROUGH",
        "GLFW_TRANSPARENT_FRAMEBUFFER",
        "GLFW_HOVERED",
        "GLFW_FOCUS_ON_SHOW",
        "GLFW_OPENGL_FORWARD_COMPAT",
        "GLFW_CONTEXT_DEBUG",
        "GLFW_DOUBLEBUFFER",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowAttribute", "int", [], [
        "GLFW_RESIZABLE",
        "GLFW_DECORATED",
        "GLFW_AUTO_ICONIFY",
        "GLFW_FLOATING",
        "GLFW_FOCUS_ON_SHOW",
        "GLFW_MOUSE_PASSTHROUGH",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWaylandLibDecor", "int", [], [
        "GLFW_WAYLAND_PREFER_LIBDECOR",
        "GLFW_WAYLAND_DISABLE_LIBDECOR",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwInitHintBool", "int", [], [
        "GLFW_COCOA_CHDIR_RESOURCES", "GLFW_COCOA_MENUBAR",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwInitHintInt", "int", [], [
        "GLFW_ANGLE_PLATFORM_TYPE", "GLFW_PLATFORM",
        "GLFW_X11_XCB_VULKAN_SURFACE", "GLFW_WAYLAND_LIBDECOR",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwInitHintPlatform", "int", [], [
        "GLFW_ANY_PLATFORM",
    ]))

    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowHintEnum", "int", [], [
        "GLFW_CLIENT_API", "GLFW_CONTEXT_ROBUSTNESS", "GLFW_OPENGL_PROFILE",
        "GLFW_CONTEXT_RELEASE_BEHAVIOR", "GLFW_CONTEXT_CREATION_API",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwWindowHintString", "int", [], [
        "GLFW_COCOA_FRAME_NAME", "GLFW_X11_CLASS_NAME",
        "GLFW_X11_INSTANCE_NAME", "GLFW_WAYLAND_APP_ID",
    ]))

    .AddPrePatch(new ConstantsToEnumPatch("_", "GlfwInputMode", "int", [], [
        "GLFW_CURSOR", "GLFW_STICKY_KEYS", "GLFW_STICKY_MOUSE_BUTTONS",
        "GLFW_LOCK_KEY_MODS", "GLFW_RAW_MOUSE_MOTION", "GLFW_UNLIMITED_MOUSE_BUTTONS",
    ]))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_KEY_", "GlfwKey", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_MOD_", "GlfwMod", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_MOUSE_", "GlfwMouse", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_HAT_", "GlfwHat", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_GAMEPAD_BUTTON_", "GlfwGamepadButton", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_GAMEPAD_AXIS_", "GlfwGamepadAxis", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_JOYSTICK_", "GlfwJoystick", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_CURSOR_", "GlfwCursorMode", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_PLATFORM_", "GlfwPlatformType", "int"))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_RELEASE_BEHAVIOR_", "GlfwReleaseBehavior", "int", [], ["GLFW_ANY_RELEASE_BEHAVIOR"]))
    .AddPrePatch(new ConstantsToEnumPatch("GLFW_ANGLE_PLATFORM_TYPE_", "GlfwAnglePlatformType", "int"))
    .AddPostPatch(new SuppressGcTransitionPatch())
    .AddPostPatch(new EnumItemPrefixStripPatch(["Glfw", "GLFW"]))
    .Generate("include/main.h", "../../../../Vertex.NET.GLFW/Generated", [.. Directory.GetFiles("include")])
    .Finish();
