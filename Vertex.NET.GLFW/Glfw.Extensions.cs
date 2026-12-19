using System.Runtime.InteropServices;

namespace Vertex.NET.GLFW;

public partial class Glfw
{
    #region Cursors

    /// <summary>
    ///     Creates a cursor with a standard shape.
    /// </summary>
    /// <param name="shape">The standard cursor shape.</param>
    /// <returns>The created cursor, or <c>null</c> if creation failed.</returns>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static CursorPtr CreateStandardCursor(GlfwCursorShape shape)
        => CreateStandardCursor((int)shape);

    #endregion

    #region Error callback

    private static GLFWerrorfun? _errorCallback;

    /// <summary>
    ///     Sets the global error callback. Pass <c>null</c> to remove it.
    /// </summary>
    /// <param name="callback">
    ///     The callback invoked with the error code and UTF-8 error description,
    ///     or <c>null</c> to clear the currently registered callback.
    /// </param>
    /// <remarks>
    ///     The callback is invoked on the thread where the error occurred, which
    ///     may not be the calling thread. Keep <paramref name="callback" /> free of
    ///     blocking work.
    /// </remarks>
    public static unsafe void SetErrorCallback(Action<GlfwErrorCode, string>? callback)
    {
        if (callback is null)
        {
            _errorCallback = null;
            SetErrorCallback(default(GLFWerrorfun));
            return;
        }

        _errorCallback = (code, desc) =>
            callback((GlfwErrorCode)code, Marshal.PtrToStringUTF8((nint)desc) ?? string.Empty);
        SetErrorCallback(_errorCallback);
    }

    #endregion

    #region InitHint

    /// <summary>
    ///     Sets a boolean init hint for the next <see cref="Init" /> call.
    /// </summary>
    /// <param name="hint">The init hint to set.</param>
    /// <param name="value">The new value of the init hint.</param>
    /// <remarks>
    ///     Hint values are never reset by GLFW and only take effect during
    ///     initialization. Once GLFW is initialized, values set here are ignored
    ///     until the library is terminated and initialized again. Must only be
    ///     called from the main thread.
    /// </remarks>
    public static void InitHint(GlfwInitHintBool hint, bool value)
        => InitHint((int)hint, value ? GLFW_TRUE : GLFW_FALSE);

    /// <summary>
    ///     Sets an integer init hint for the next <see cref="Init" /> call.
    /// </summary>
    /// <param name="hint">The init hint to set.</param>
    /// <param name="value">The new value of the init hint.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void InitHint(GlfwInitHintInt hint, int value)
        => InitHint((int)hint, value);

    /// <summary>
    ///     Sets the ANGLE platform type
    ///     (for <see cref="GlfwInitHintInt.GlfwAnglePlatformType" />).
    /// </summary>
    /// <param name="hint">The init hint to set.</param>
    /// <param name="value">The ANGLE platform type.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void InitHint(GlfwInitHintInt hint, GlfwAnglePlatformType value)
        => InitHint((int)hint, (int)value);

    /// <summary>
    ///     Sets the platform selection hint
    ///     (for <see cref="GlfwInitHintPlatform.GlfwAnyPlatform" /> or a specific
    ///     platform).
    /// </summary>
    /// <param name="hint">The init hint to set.</param>
    /// <param name="value">The platform type.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void InitHint(GlfwInitHintPlatform hint, GlfwPlatformType value)
        => InitHint((int)hint, (int)value);

    #endregion

    #region WindowHint

    /// <summary>
    ///     Sets a boolean window hint for the next
    ///     <see cref="CreateWindow(int, int, string, MonitorPtr, WindowPtr)" /> call.
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The new value of the window hint.</param>
    /// <remarks>
    ///     Hints retain their values until changed,
    ///     <see cref="DefaultWindowHints" /> is called, or the library is
    ///     terminated. Must only be called from the main thread.
    /// </remarks>
    public static void WindowHint(GlfwWindowHintBool hint, bool value)
        => WindowHint((int)hint, value ? GLFW_TRUE : GLFW_FALSE);

    /// <summary>
    ///     Sets an integer window hint for the next
    ///     <see cref="CreateWindow(int, int, string, MonitorPtr, WindowPtr)" /> call.
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The new value of the window hint.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintInt hint, int value)
        => WindowHint((int)hint, value);

    /// <summary>
    ///     Sets the client API window hint
    ///     (for <see cref="GlfwWindowHintEnum.GlfwClientApi" />).
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The client API type.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintEnum hint, GlfwClientApi value)
        => WindowHint((int)hint, (int)value);

    /// <summary>
    ///     Sets the context creation API window hint
    ///     (for <see cref="GlfwWindowHintEnum.GlfwContextCreationApi" />).
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The context creation API type.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintEnum hint, GlfwContextApi value)
        => WindowHint((int)hint, (int)value);

    /// <summary>
    ///     Sets the OpenGL profile window hint
    ///     (for <see cref="GlfwWindowHintEnum.GlfwOpenglProfile" />).
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The OpenGL profile.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintEnum hint, GlfwOpenGlProfile value)
        => WindowHint((int)hint, (int)value);

    /// <summary>
    ///     Sets the context release behavior window hint
    ///     (for <see cref="GlfwWindowHintEnum.GlfwContextReleaseBehavior" />).
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The context release behavior.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintEnum hint, GlfwReleaseBehavior value)
        => WindowHint((int)hint, (int)value);

    /// <summary>
    ///     Sets the context robustness window hint
    ///     (for <see cref="GlfwWindowHintEnum.GlfwContextRobustness" />).
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The context robustness level.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHint(GlfwWindowHintEnum hint, GlfwRobustness value)
        => WindowHint((int)hint, (int)value);

    /// <summary>
    ///     Sets a string window hint for the next
    ///     <see cref="CreateWindow(int, int, string, MonitorPtr, WindowPtr)" /> call.
    /// </summary>
    /// <param name="hint">The window hint to set.</param>
    /// <param name="value">The new value of the window hint.</param>
    /// <remarks>Must only be called from the main thread.</remarks>
    public static void WindowHintString(GlfwWindowHintString hint, string value)
        => WindowHintString((int)hint, value);

    #endregion

    #region Keyboard

    /// <summary>
    ///     Returns the layout-specific name of the specified key, or <c>null</c> if
    ///     the key has no printable name.
    /// </summary>
    /// <param name="key">The key to query.</param>
    /// <returns>The UTF-8 encoded key name, or <c>null</c>.</returns>
    public static string? GetKeyName(GlfwKey key) => GetKeyNameS((int)key, 0);

    /// <summary>
    ///     Returns the platform-specific scancode of the specified key.
    /// </summary>
    /// <param name="key">The key to query.</param>
    /// <returns>The platform-specific scancode, or <c>-1</c> if unknown.</returns>
    public static int GetKeyScancode(GlfwKey key) => GetKeyScancode((int)key);

    /// <summary>
    ///     Returns the layout-specific name of the specified key using the given
    ///     scancode, or <c>null</c> if the key has no printable name.
    /// </summary>
    /// <param name="key">The key to query.</param>
    /// <param name="scancode">The platform-specific scancode of the key, or <c>0</c>.</param>
    public static string? GetKeyName(GlfwKey key, int scancode) => GetKeyNameS((int)key, scancode);

    #endregion

    #region Platform

    /// <summary>
    ///     Returns whether the library was compiled with support for the specified
    ///     platform.
    /// </summary>
    /// <param name="platform">The platform to query.</param>
    /// <returns>
    ///     <c>true</c> if the platform is supported; otherwise <c>false</c>.
    /// </returns>
    public static bool PlatformSupported(GlfwPlatformType platform)
        => PlatformSupported((int)platform) != 0;

    /// <summary>
    ///     Returns the platform that was selected during initialization.
    /// </summary>
    /// <returns>The currently selected platform.</returns>
    public static GlfwPlatformType GetPlatformEnum()
        => (GlfwPlatformType)GetPlatform();

    #endregion

    #region Joystick

    /// <summary>
    ///     Returns whether the specified joystick is present.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <returns>
    ///     <c>true</c> if the joystick is present; otherwise <c>false</c>.
    /// </returns>
    public static bool IsJoystickPresent(GlfwJoystick jid)
        => JoystickPresent((int)jid) != 0;

    /// <summary>
    ///     Returns the name of the specified joystick, or <c>null</c> if it is not
    ///     present.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <returns>The UTF-8 encoded joystick name, or <c>null</c>.</returns>
    public static string? GetJoystickName(GlfwJoystick jid)
        => GetJoystickNameS((int)jid);

    /// <summary>
    ///     Returns the SDL-compatible gamepad GUID of the specified joystick.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <returns>
    ///     The GUID string, or <c>null</c> if the joystick is not present.
    /// </returns>
    public static string? GetJoystickGuid(GlfwJoystick jid)
        => GetJoystickGUIDS((int)jid);

    /// <summary>
    ///     Returns the values of all axes of the specified joystick.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <param name="count">Receives the number of axis values returned.</param>
    /// <returns>
    ///     A pointer to the axis values array (range -1.0 to 1.0), or <c>null</c> if
    ///     the joystick is not present.
    /// </returns>
    /// <remarks>
    ///     The returned array is owned by GLFW and valid until the joystick is
    ///     disconnected or the library is terminated.
    /// </remarks>
    public static unsafe float* GetJoystickAxes(GlfwJoystick jid, out int count)
    {
        int c;
        var r = GetJoystickAxes((int)jid, &c);
        count = c;
        return r;
    }

    /// <summary>
    ///     Returns the states of all buttons of the specified joystick.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <param name="count">Receives the number of button states returned.</param>
    /// <returns>
    ///     A pointer to the button state array (<c>GLFW_PRESS</c> or
    ///     <c>GLFW_RELEASE</c>), or <c>null</c> if the joystick is not present.
    /// </returns>
    /// <remarks>
    ///     The returned array is owned by GLFW and valid until the joystick is
    ///     disconnected or the library is terminated.
    /// </remarks>
    public static unsafe byte* GetJoystickButtons(GlfwJoystick jid, out int count)
    {
        int c;
        var r = GetJoystickButtons((int)jid, &c);
        count = c;
        return r;
    }

    /// <summary>
    ///     Returns the states of all hats of the specified joystick.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <param name="count">Receives the number of hat states returned.</param>
    /// <returns>
    ///     A pointer to the hat state array (a bitmask of <see cref="GlfwHat" />
    ///     values), or <c>null</c> if the joystick is not present.
    /// </returns>
    /// <remarks>
    ///     The returned array is owned by GLFW and valid until the joystick is
    ///     disconnected or the library is terminated.
    /// </remarks>
    public static unsafe byte* GetJoystickHats(GlfwJoystick jid, out int count)
    {
        int c;
        var r = GetJoystickHats((int)jid, &c);
        count = c;
        return r;
    }

    #endregion

    #region Gamepad

    /// <summary>
    ///     Retrieves the current state of the specified gamepad.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <param name="state">Receives the gamepad state.</param>
    /// <returns>
    ///     <c>true</c> if the gamepad state was retrieved; otherwise <c>false</c>.
    /// </returns>
    public static bool GetGamepadState(GlfwJoystick jid, GamepadstatePtr state)
        => GetGamepadState((int)jid, state) != 0;

    /// <summary>
    ///     Returns the human-readable name of the specified gamepad, or <c>null</c>
    ///     if it is not a gamepad.
    /// </summary>
    /// <param name="jid">The joystick to query.</param>
    /// <returns>The UTF-8 encoded gamepad name, or <c>null</c>.</returns>
    public static string? GetGamepadName(GlfwJoystick jid)
        => GetGamepadNameS((int)jid);

    #endregion

    #region CreateWindow conveniences

    /// <summary>
    ///     Creates a windowed-mode window with a UTF-8 byte title and no shared
    ///     context.
    /// </summary>
    /// <param name="width">The desired width, in screen coordinates.</param>
    /// <param name="height">The desired height, in screen coordinates.</param>
    /// <param name="title">The initial, UTF-8 encoded window title.</param>
    /// <returns>The created window, or a null handle on failure.</returns>
    public static unsafe WindowPtr CreateWindow(int width, int height, byte* title)
        => CreateWindow(width, height, title, default, default);

    /// <summary>
    ///     Creates a windowed-mode window with a string title and no shared
    ///     context.
    /// </summary>
    /// <param name="width">The desired width, in screen coordinates.</param>
    /// <param name="height">The desired height, in screen coordinates.</param>
    /// <param name="title">The initial window title.</param>
    /// <returns>The created window, or a null handle on failure.</returns>
    public static WindowPtr CreateWindow(int width, int height, string title)
        => CreateWindow(width, height, title, default, default);

    /// <summary>
    ///     Creates a windowed-mode window with a UTF-8 span title and no shared
    ///     context.
    /// </summary>
    /// <param name="width">The desired width, in screen coordinates.</param>
    /// <param name="height">The desired height, in screen coordinates.</param>
    /// <param name="title">The initial, UTF-8 encoded window title.</param>
    /// <returns>The created window, or a null handle on failure.</returns>
    public static WindowPtr CreateWindow(int width, int height, ReadOnlySpan<byte> title)
        => CreateWindow(width, height, title, default, default);

    #endregion

    #region Context

    /// <summary>
    ///     Detaches the current OpenGL or OpenGL ES context from the calling
    ///     thread, leaving no context current.
    /// </summary>
    public static void DetachContextCurrent() => MakeContextCurrent(default);

    /// <summary>
    ///     Enables or disables vertical synchronization for the current context.
    /// </summary>
    /// <param name="enabled"><c>true</c> to enable vsync; <c>false</c> to disable it.</param>
    /// <remarks>
    ///     Requires a current context. Use <c>SwapInterval(-1)</c> for adaptive
    ///     vsync where the driver supports it.
    /// </remarks>
    public static void SwapInterval(bool enabled)
        => SwapInterval(enabled ? GLFW_TRUE : GLFW_FALSE);

    #endregion

    #region Error

    /// <summary>
    ///     Returns and clears the last GLFW error on the calling thread.
    /// </summary>
    /// <returns>
    ///     The error code, plus a human-readable description (or <c>null</c> if
    ///     no description was provided).
    /// </returns>
    public static unsafe (GlfwErrorCode Code, string? Description) GetLastError()
    {
        byte* desc = null;
        var code = GetError(&desc);
        return ((GlfwErrorCode)code, desc == null ? null : Marshal.PtrToStringUTF8((nint)desc));
    }

    #endregion
}
