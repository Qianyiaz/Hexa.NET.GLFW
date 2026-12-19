using System.Collections.Concurrent;
using System.Runtime.InteropServices;

namespace Vertex.NET.GLFW;

/// <summary>
///     Managed convenience extensions for <see cref="Glfw" />: strongly-typed
///     window/input helpers plus safe callback registration that keeps the
///     underlying native delegates alive.
/// </summary>
public static class WindowExtensions
{
    #region Fields

    private static readonly ConcurrentDictionary<WindowPtr, WindowCallbackStore> CbStore = new();

    #endregion

    #region Helpers

    private static WindowCallbackStore Store(WindowPtr window) =>
        CbStore.GetOrAdd(window, static _ => new WindowCallbackStore());

    #endregion

    #region WindowPtr extensions

    extension(WindowPtr window)
    {
        #region Window state

        /// <summary>Makes the specified window visible.</summary>
        public void Show() => Glfw.ShowWindow(window);

        /// <summary>Hides the specified window.</summary>
        public void Hide() => Glfw.HideWindow(window);

        /// <summary>Brings the specified window to front and sets input focus.</summary>
        public void Focus() => Glfw.FocusWindow(window);

        /// <summary>Iconifies (minimizes) the specified window.</summary>
        public void Iconify() => Glfw.IconifyWindow(window);

        /// <summary>Restores the specified window from iconified or maximized state.</summary>
        public void Restore() => Glfw.RestoreWindow(window);

        /// <summary>Maximizes the specified window.</summary>
        public void Maximize() => Glfw.MaximizeWindow(window);

        /// <summary>Requests attention from the user for the specified window.</summary>
        public void RequestAttention() => Glfw.RequestWindowAttention(window);

        #endregion

        #region Geometry

        /// <summary>Gets the window content position in screen coordinates.</summary>
        public (int X, int Y) GetPos()
        {
            int x = 0, y = 0;
            Glfw.GetWindowPos(window, ref x, ref y);
            return (x, y);
        }

        /// <summary>Sets the window content position in screen coordinates.</summary>
        public void SetPos(int x, int y) => Glfw.SetWindowPos(window, x, y);

        /// <summary>Gets the window content size in screen coordinates.</summary>
        public (int Width, int Height) GetSize()
        {
            int w = 0, h = 0;
            Glfw.GetWindowSize(window, ref w, ref h);
            return (w, h);
        }

        /// <summary>Sets the window content size in screen coordinates.</summary>
        public void SetSize(int width, int height) => Glfw.SetWindowSize(window, width, height);

        /// <summary>Gets the framebuffer size in pixels.</summary>
        public (int Width, int Height) GetFramebufferSize()
        {
            int w = 0, h = 0;
            Glfw.GetFramebufferSize(window, ref w, ref h);
            return (w, h);
        }

        /// <summary>Sets the size limits of the window content area.</summary>
        public void SetSizeLimits(int minWidth, int minHeight, int maxWidth, int maxHeight)
            => Glfw.SetWindowSizeLimits(window, minWidth, minHeight, maxWidth, maxHeight);

        /// <summary>Sets the required aspect ratio of the window content area.</summary>
        public void SetAspectRatio(int numer, int denom)
            => Glfw.SetWindowAspectRatio(window, numer, denom);

        /// <summary>Gets the window content scale.</summary>
        public (float X, float Y) GetContentScale()
        {
            float xs = 1, ys = 1;
            Glfw.GetWindowContentScale(window, ref xs, ref ys);
            return (xs, ys);
        }

        /// <summary>Gets the window frame bounds in screen coordinates.</summary>
        public (int Left, int Top, int Right, int Bottom) GetFrameSize()
        {
            int l = 0, t = 0, r = 0, b = 0;
            Glfw.GetWindowFrameSize(window, ref l, ref t, ref r, ref b);
            return (l, t, r, b);
        }

        #endregion

        #region Title / icon / opacity

        /// <summary>Gets the window title.</summary>
        public string GetTitle() => Glfw.GetWindowTitleS(window);

        /// <summary>Sets the window title.</summary>
        public void SetTitle(string title) => Glfw.SetWindowTitle(window, title);

        /// <summary>Sets the window icon from a span of candidate images.</summary>
        public unsafe void SetIcon(ReadOnlySpan<Image> images)
        {
            fixed (Image* p = images)
            {
                Glfw.SetWindowIcon(window, images.Length, p);
            }
        }

        /// <summary>Sets the window opacity (1.0 is fully opaque).</summary>
        public void SetOpacity(float opacity) => Glfw.SetWindowOpacity(window, opacity);

        /// <summary>Gets the current window opacity.</summary>
        public float GetOpacity() => Glfw.GetWindowOpacity(window);

        #endregion

        #region Cursor

        /// <summary>Sets the current cursor for this window.</summary>
        public void SetCursor(CursorPtr cursor) => Glfw.SetCursor(window, cursor);

        /// <summary>Gets the cursor position relative to the window content area.</summary>
        public (double X, double Y) GetCursorPos()
        {
            double x = 0, y = 0;
            Glfw.GetCursorPos(window, ref x, ref y);
            return (x, y);
        }

        /// <summary>Sets the cursor position relative to the window content area.</summary>
        public void SetCursorPos(double x, double y) => Glfw.SetCursorPos(window, x, y);

        #endregion

        #region Monitor switching

        /// <summary>
        ///     Sets the mode, monitor, position, and size of the specified window.
        /// </summary>
        /// <param name="monitor">
        ///     The monitor to use for full screen mode, or <c>default(MonitorPtr)</c>
        ///     for windowed mode.
        /// </param>
        /// <param name="x">The desired x-coordinate, in screen coordinates, of the content area.</param>
        /// <param name="y">The desired y-coordinate, in screen coordinates, of the content area.</param>
        /// <param name="width">The desired width, in screen coordinates, of the content area.</param>
        /// <param name="height">The desired height, in screen coordinates, of the content area.</param>
        /// <param name="refreshRate">
        ///     The desired refresh rate for full screen windows, in Hz. Ignored for
        ///     windowed mode. Use <c>-1</c> (<c>GLFW_DONT_CARE</c>) to pick the
        ///     highest available.
        /// </param>
        /// <remarks>
        ///     Does not affect the window's OpenGL or OpenGL ES context. Must only
        ///     be called from the main thread.
        /// </remarks>
        public void SetMonitor(MonitorPtr monitor, int x, int y, int width, int height, int refreshRate)
            => Glfw.SetWindowMonitor(window, monitor, x, y, width, height, refreshRate);

        /// <summary>
        ///     Switches the window to full screen on the specified monitor.
        /// </summary>
        /// <param name="monitor">The monitor to cover.</param>
        /// <param name="width">The desired width, in screen coordinates.</param>
        /// <param name="height">The desired height, in screen coordinates.</param>
        /// <param name="refreshRate">The desired refresh rate, or <c>-1</c> for the highest available.</param>
        public void SetFullscreen(MonitorPtr monitor, int width, int height, int refreshRate = -1)
            => Glfw.SetWindowMonitor(window, monitor, 0, 0, width, height, refreshRate);

        /// <summary>
        ///     Switches the window to windowed mode with the given position and size.
        /// </summary>
        /// <param name="x">The desired x-coordinate, in screen coordinates.</param>
        /// <param name="y">The desired y-coordinate, in screen coordinates.</param>
        /// <param name="width">The desired width, in screen coordinates.</param>
        /// <param name="height">The desired height, in screen coordinates.</param>
        public void SetWindowed(int x, int y, int width, int height)
            => Glfw.SetWindowMonitor(window, default, x, y, width, height, 0);

        #endregion

        #region User pointer

        /// <summary>
        ///     Sets the user pointer associated with the window.
        /// </summary>
        /// <param name="userPointer">The user pointer value; may be <c>0</c>.</param>
        /// <remarks>Must only be called from the main thread.</remarks>
        public void SetUserPointer(nint userPointer)
            => Glfw.SetWindowUserPointer(window, userPointer);

        /// <summary>
        ///     Returns the user pointer associated with the window, or <c>0</c> if
        ///     none was set.
        /// </summary>
        public unsafe nint GetUserPointer()
            => (nint)Glfw.GetWindowUserPointer(window);

        #endregion

        #region Window attributes

        /// <summary>
        ///     Reads a boolean window attribute
        ///     (e.g. <see cref="GlfwWindowAttributeGetBool.GlfwFocused" />).
        /// </summary>
        /// <param name="attrib">The window attribute to query.</param>
        /// <returns><c>true</c> if the attribute value is non-zero; otherwise <c>false</c>.</returns>
        public bool GetWindowAttrib(GlfwWindowAttributeGetBool attrib)
            => Glfw.GetWindowAttrib(window, (int)attrib) != 0;

        /// <summary>
        ///     Reads an integer window attribute.
        /// </summary>
        /// <param name="attrib">The window hint/attribute to query.</param>
        /// <returns>The attribute value.</returns>
        public int GetWindowAttrib(GlfwWindowHintInt attrib)
            => Glfw.GetWindowAttrib(window, (int)attrib);

        /// <summary>
        ///     Sets a boolean window attribute.
        /// </summary>
        /// <param name="attrib">The window attribute to set.</param>
        /// <param name="value">The new value.</param>
        public void SetWindowAttrib(GlfwWindowAttribute attrib, bool value)
            => Glfw.SetWindowAttrib(window, (int)attrib, value ? Glfw.GLFW_TRUE : Glfw.GLFW_FALSE);

        #endregion

        #region Vulkan

        /// <summary>
        ///     Attempts to create a Vulkan surface for this window.
        /// </summary>
        /// <param name="instance">The <c>VkInstance</c> to use when creating the surface.</param>
        /// <param name="surface">
        ///     Receives the created <c>VkSurfaceKHR</c>, or <c>null</c> on failure.
        /// </param>
        /// <returns>
        ///     <c>true</c> if the surface was created; otherwise <c>false</c>.
        /// </returns>
        public unsafe bool TryCreateWindowSurface(nint instance, out nint surface)
        {
            void* s = null;
            var ok = Glfw.CreateWindowSurface(instance, window, null, &s) == 0;
            surface = (ok ? (nint)s : 0)!;
            return ok;
        }

        /// <summary>
        ///     Attempts to create a Vulkan surface for this window.
        /// </summary>
        /// <param name="instance">The <c>VkInstance</c> to use when creating the surface.</param>
        /// <param name="surface">
        ///     Receives the created <c>VkSurfaceKHR</c>, or <c>null</c> on failure.
        /// </param>
        /// <returns>
        ///     <c>true</c> if the surface was created; otherwise <c>false</c>.
        /// </returns>
        public unsafe bool TryCreateWindowSurface(void* instance, out nint surface)
        {
            void* s = null;
            var ok = Glfw.CreateWindowSurface(instance, window, null, &s) == 0;
            surface = (ok ? (nint)s : 0)!;
            return ok;
        }

        #endregion

        #region Input mode

        /// <summary>
        ///     Gets the value of an input mode.
        /// </summary>
        /// <param name="mode">The input mode to query.</param>
        /// <returns>The current mode value.</returns>
        public int GetInputMode(GlfwInputMode mode)
            => Glfw.GetInputMode(window, (int)mode);

        /// <summary>
        ///     Sets the value of an input mode.
        /// </summary>
        /// <param name="mode">The input mode to set.</param>
        /// <param name="value">The new value.</param>
        public void SetInputMode(GlfwInputMode mode, int value)
            => Glfw.SetInputMode(window, (int)mode, value);

        /// <summary>
        ///     Sets a boolean input mode.
        /// </summary>
        /// <param name="mode">The input mode to set.</param>
        /// <param name="value">The new value.</param>
        public void SetInputMode(GlfwInputMode mode, bool value)
            => Glfw.SetInputMode(window, (int)mode, value ? Glfw.GLFW_TRUE : Glfw.GLFW_FALSE);

        /// <summary>
        ///     Gets the current cursor mode.
        /// </summary>
        /// <returns>The cursor mode value.</returns>
        public GlfwCursorMode GetCursorMode()
            => (GlfwCursorMode)Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwCursor);

        /// <summary>
        ///     Sets the cursor mode.
        /// </summary>
        /// <param name="mode">The cursor mode to set.</param>
        public void SetCursorMode(GlfwCursorMode mode)
            => Glfw.SetInputMode(window, (int)GlfwInputMode.GlfwCursor, (int)mode);

        /// <summary>
        ///     Returns whether sticky keys mode is enabled.
        /// </summary>
        public bool IsStickyKeys()
            => Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwStickyKeys) != 0;

        /// <summary>
        ///     Returns whether sticky mouse buttons mode is enabled.
        /// </summary>
        public bool IsStickyMouseButtons()
            => Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwStickyMouseButtons) != 0;

        /// <summary>
        ///     Returns whether raw mouse motion is enabled.
        /// </summary>
        public bool IsRawMouseMotion()
            => Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwRawMouseMotion) != 0;

        /// <summary>
        ///     Returns whether lock key modifier flags are enabled.
        /// </summary>
        public bool IsLockKeyMods()
            => Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwLockKeyMods) != 0;

        /// <summary>
        ///     Returns whether unlimited mouse buttons mode is enabled.
        /// </summary>
        public bool AreUnlimitedMouseButtons()
            => Glfw.GetInputMode(window, (int)GlfwInputMode.GlfwUnlimitedMouseButtons) != 0;

        #endregion

        #region Keyboard / mouse

        /// <summary>
        ///     Gets the last reported state of a keyboard key.
        /// </summary>
        /// <param name="key">The key to query.</param>
        /// <returns>
        ///     <see cref="GlfwInputAction.GlfwPress" /> or
        ///     <see cref="GlfwInputAction.GlfwRelease" />. Note: this function never
        ///     returns <see cref="GlfwInputAction.GlfwRepeat" />; repeats are only
        ///     delivered via the key callback.
        /// </returns>
        public GlfwInputAction GetKey(GlfwKey key)
            => (GlfwInputAction)Glfw.GetKey(window, (int)key);

        /// <summary>
        ///     Gets the last reported state of a mouse button.
        /// </summary>
        /// <param name="button">The mouse button to query.</param>
        /// <returns>
        ///     <see cref="GlfwInputAction.GlfwPress" /> or
        ///     <see cref="GlfwInputAction.GlfwRelease" />.
        /// </returns>
        public GlfwInputAction GetMouseButton(GlfwMouse button)
            => (GlfwInputAction)Glfw.GetMouseButton(window, (int)button);

        /// <summary>
        ///     Returns whether the specified key is currently pressed.
        /// </summary>
        /// <param name="key">The key to query.</param>
        /// <returns><c>true</c> if the key is pressed; otherwise <c>false</c>.</returns>
        public bool IsKeyDown(GlfwKey key)
            => Glfw.GetKey(window, (int)key) == (int)GlfwInputAction.GlfwPress;

        /// <summary>
        ///     Returns whether the specified mouse button is currently pressed.
        /// </summary>
        /// <param name="button">The mouse button to query.</param>
        /// <returns><c>true</c> if the button is pressed; otherwise <c>false</c>.</returns>
        public bool IsMouseButtonDown(GlfwMouse button)
            => Glfw.GetMouseButton(window, (int)button) == (int)GlfwInputAction.GlfwPress;

        #endregion

        #region Native access

        /// <summary>
        ///     Returns the underlying <c>NSView*</c> of the specified window.
        /// </summary>
        /// <returns>The <c>NSView</c> handle, or <c>0</c> on error.</returns>
        /// <remarks>
        ///     Only usable on macOS. Must only be called from the main thread. The view
        ///     is owned by GLFW and must not be released by the caller.
        /// </remarks>
        public unsafe nint GetCocoaView() => (nint)Glfw.GetCocoaView(window);

        /// <summary>
        ///     Returns the underlying <c>NSWindow*</c> of the specified window.
        /// </summary>
        /// <returns>The <c>NSWindow</c> handle, or <c>0</c> on error.</returns>
        /// <remarks>Only usable on macOS. Must only be called from the main thread.</remarks>
        public unsafe nint GetCocoaWindow() => (nint)Glfw.GetCocoaWindow(window);

        /// <summary>
        ///     Returns the underlying <c>HWND</c> of the specified window.
        /// </summary>
        /// <returns>The <c>HWND</c> handle, or <c>0</c> on error.</returns>
        /// <remarks>Only usable on Windows. Must only be called from the main thread.</remarks>
        public nint GetWin32Window() => Glfw.GetWin32Window(window);

        /// <summary>
        ///     Returns the underlying X11 <c>Window</c> (window ID) of the specified
        ///     window.
        /// </summary>
        /// <returns>The X11 window ID, or <c>0</c> on error.</returns>
        /// <remarks>Only usable on X11. Must only be called from the main thread.</remarks>
        public unsafe nint GetX11Window() => (nint)Glfw.GetX11Window(window);

        /// <summary>
        ///     Returns the underlying Wayland <c>wl_surface*</c> of the specified window.
        /// </summary>
        /// <returns>The <c>wl_surface</c> handle, or <c>0</c> on error.</returns>
        /// <remarks>Only usable on Wayland. Must only be called from the main thread.</remarks>
        public WlSurfacePtr GetWaylandWindow() => Glfw.GetWaylandWindow(window);

        #endregion

        #region Close flag

        /// <summary>
        ///     Returns the value of the close flag of the specified window.
        /// </summary>
        /// <returns><c>true</c> if the window should close; otherwise <c>false</c>.</returns>
        public bool ShouldClose()
            => Glfw.WindowShouldClose(window) != 0;

        /// <summary>
        ///     Sets the value of the close flag of the specified window.
        /// </summary>
        /// <param name="value">The new value.</param>
        public void SetShouldClose(bool value)
            => Glfw.SetWindowShouldClose(window, value ? Glfw.GLFW_TRUE : Glfw.GLFW_FALSE);

        #endregion

        #region Context / buffers

        /// <summary>
        ///     Swaps the front and back buffers of the specified window.
        /// </summary>
        /// <remarks>
        ///     Must only be called from the main thread. Requires that the window has an
        ///     OpenGL or OpenGL ES context; for Vulkan windows use <c>vkQueuePresentKHR</c>
        ///     instead.
        /// </remarks>
        public void SwapBuffers() => Glfw.SwapBuffers(window);

        /// <summary>
        ///     Makes the OpenGL or OpenGL ES context of the specified window current on
        ///     the calling thread.
        /// </summary>
        /// <remarks>
        ///     A context can only be current on a single thread and each thread can have
        ///     only one context current at a time. Must only be called from the main thread.
        /// </remarks>
        public void MakeContextCurrent() => Glfw.MakeContextCurrent(window);

        #endregion

        #region Clipboard

        /// <summary>
        ///     Returns the current contents of the clipboard as a UTF-8 string,
        ///     or <c>null</c> if the clipboard is empty or unavailable.
        /// </summary>
        /// <remarks>
        ///     The window is only used as an error-reporting target; the clipboard
        ///     itself is a global resource. Must only be called from the main thread.
        /// </remarks>
        public string? GetClipboardString() => Glfw.GetClipboardStringS(window);

        /// <summary>
        ///     Sets the contents of the clipboard to the given UTF-8 string.
        /// </summary>
        /// <param name="value">The new clipboard text.</param>
        /// <remarks>
        ///     The window is only used as an error-reporting target; the clipboard
        ///     itself is a global resource. Must only be called from the main thread.
        /// </remarks>
        public void SetClipboardString(string value) => Glfw.SetClipboardString(window, value);

        #endregion

        #region Lifetime

        /// <summary>
        ///     Destroys the specified window and its context.
        /// </summary>
        /// <remarks>
        ///     After this call no further callbacks will be called for this window, and
        ///     the window handle must not be used again. Must only be called from the
        ///     main thread. The window's context must not be current on any other
        ///     thread when this is called.
        /// </remarks>
        public void Destroy()
            => Glfw.DestroyWindow(window);

        #endregion

        #region Window callbacks

        /// <summary>
        ///     Sets the callback invoked when the window is moved.
        /// </summary>
        /// <param name="callback">Receives the new top-left position in screen coordinates, or <c>null</c> to clear.</param>
        public unsafe void SetWindowPosCallback(Action<int, int>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowPos = null;
                Glfw.SetWindowPosCallback(window, default(GLFWwindowposfun));
                return;
            }

            s.WindowPos = (_, x, y) => callback(x, y);
            Glfw.SetWindowPosCallback(window, s.WindowPos);
        }

        /// <summary>
        ///     Sets the callback invoked when the window is resized.
        /// </summary>
        /// <param name="callback">Receives the new width and height in screen coordinates, or <c>null</c> to clear.</param>
        public unsafe void SetWindowSizeCallback(Action<int, int>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowSize = null;
                Glfw.SetWindowSizeCallback(window, default(GLFWwindowsizefun));
                return;
            }

            s.WindowSize = (_, width, height) => callback(width, height);
            Glfw.SetWindowSizeCallback(window, s.WindowSize);
        }

        /// <summary>
        ///     Sets the callback invoked when the user attempts to close the window.
        /// </summary>
        /// <param name="callback">The callback, or <c>null</c> to clear.</param>
        public unsafe void SetWindowCloseCallback(Action? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowClose = null;
                Glfw.SetWindowCloseCallback(window, default(GLFWwindowclosefun));
                return;
            }

            s.WindowClose = _ => callback();
            Glfw.SetWindowCloseCallback(window, s.WindowClose);
        }

        /// <summary>
        ///     Sets the callback invoked when the window content needs to be redrawn.
        /// </summary>
        /// <param name="callback">The callback, or <c>null</c> to clear.</param>
        public unsafe void SetWindowRefreshCallback(Action? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowRefresh = null;
                Glfw.SetWindowRefreshCallback(window, default(GLFWwindowrefreshfun));
                return;
            }

            s.WindowRefresh = _ => callback();
            Glfw.SetWindowRefreshCallback(window, s.WindowRefresh);
        }

        /// <summary>
        ///     Sets the callback invoked when the window gains or loses input focus.
        /// </summary>
        /// <param name="callback">Receives <c>true</c> when focused, <c>false</c> when unfocused, or <c>null</c> to clear.</param>
        public unsafe void SetWindowFocusCallback(Action<bool>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowFocus = null;
                Glfw.SetWindowFocusCallback(window, default(GLFWwindowfocusfun));
                return;
            }

            s.WindowFocus = (_, focused) => callback(focused != 0);
            Glfw.SetWindowFocusCallback(window, s.WindowFocus);
        }

        /// <summary>
        ///     Sets the callback invoked when the window is iconified or restored.
        /// </summary>
        /// <param name="callback">Receives <c>true</c> when iconified, <c>false</c> when restored, or <c>null</c> to clear.</param>
        public unsafe void SetWindowIconifyCallback(Action<bool>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowIconify = null;
                Glfw.SetWindowIconifyCallback(window, default(GLFWwindowiconifyfun));
                return;
            }

            s.WindowIconify = (_, iconified) => callback(iconified != 0);
            Glfw.SetWindowIconifyCallback(window, s.WindowIconify);
        }

        /// <summary>
        ///     Sets the callback invoked when the window is maximized or restored.
        /// </summary>
        /// <param name="callback">Receives <c>true</c> when maximized, <c>false</c> when restored, or <c>null</c> to clear.</param>
        public unsafe void SetWindowMaximizeCallback(Action<bool>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowMaximize = null;
                Glfw.SetWindowMaximizeCallback(window, default(GLFWwindowmaximizefun));
                return;
            }

            s.WindowMaximize = (_, maximized) => callback(maximized != 0);
            Glfw.SetWindowMaximizeCallback(window, s.WindowMaximize);
        }

        /// <summary>
        ///     Sets the callback invoked when the framebuffer is resized.
        /// </summary>
        /// <param name="callback">Receives the new framebuffer width and height in pixels, or <c>null</c> to clear.</param>
        public unsafe void SetFramebufferSizeCallback(Action<int, int>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.FramebufferSize = null;
                Glfw.SetFramebufferSizeCallback(window, default(GLFWframebuffersizefun));
                return;
            }

            s.FramebufferSize = (_, width, height) => callback(width, height);
            Glfw.SetFramebufferSizeCallback(window, s.FramebufferSize);
        }

        /// <summary>
        ///     Sets the callback invoked when the window content scale changes.
        /// </summary>
        /// <param name="callback">Receives the new x and y content scales, or <c>null</c> to clear.</param>
        public unsafe void SetWindowContentScaleCallback(Action<float, float>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.WindowContentScale = null;
                Glfw.SetWindowContentScaleCallback(window, default(GLFWwindowcontentscalefun));
                return;
            }

            s.WindowContentScale = (_, xscale, yscale) => callback(xscale, yscale);
            Glfw.SetWindowContentScaleCallback(window, s.WindowContentScale);
        }

        #endregion

        #region Input callbacks

        /// <summary>
        ///     Sets the callback invoked when a key is pressed, repeated, or released.
        /// </summary>
        /// <param name="callback">
        ///     Receives the key, platform-specific scancode, input action, and modifier
        ///     flags, or <c>null</c> to clear.
        /// </param>
        public unsafe void SetKeyCallback(Action<GlfwKey, int, GlfwInputAction, GlfwMod>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.Key = null;
                Glfw.SetKeyCallback(window, default(GLFWkeyfun));
                return;
            }

            s.Key = (_, key, scancode, action, mods) =>
                callback((GlfwKey)key, scancode, (GlfwInputAction)action, (GlfwMod)mods);
            Glfw.SetKeyCallback(window, s.Key);
        }

        /// <summary>
        ///     Sets the callback invoked when a Unicode character is input.
        /// </summary>
        /// <param name="callback">Receives the Unicode codepoint, or <c>null</c> to clear.</param>
        public unsafe void SetCharCallback(Action<uint>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.Char = null;
                Glfw.SetCharCallback(window, default(GLFWcharfun));
                return;
            }

            s.Char = (_, codepoint) => callback(codepoint);
            Glfw.SetCharCallback(window, s.Char);
        }

        /// <summary>
        ///     Sets the callback invoked when a mouse button is pressed or released.
        /// </summary>
        /// <param name="callback">
        ///     Receives the button, input action, and modifier flags, or <c>null</c> to clear.
        /// </param>
        public unsafe void SetMouseButtonCallback(Action<GlfwMouse, GlfwInputAction, GlfwMod>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.MouseButton = null;
                Glfw.SetMouseButtonCallback(window, default(GLFWmousebuttonfun));
                return;
            }

            s.MouseButton = (_, button, action, mods) =>
                callback((GlfwMouse)button, (GlfwInputAction)action, (GlfwMod)mods);
            Glfw.SetMouseButtonCallback(window, s.MouseButton);
        }

        /// <summary>
        ///     Sets the callback invoked when the cursor is moved over the window.
        /// </summary>
        /// <param name="callback">Receives the new cursor position, or <c>null</c> to clear.</param>
        public unsafe void SetCursorPosCallback(Action<double, double>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.CursorPos = null;
                Glfw.SetCursorPosCallback(window, default(GLFWcursorposfun));
                return;
            }

            s.CursorPos = (_, x, y) => callback(x, y);
            Glfw.SetCursorPosCallback(window, s.CursorPos);
        }

        /// <summary>
        ///     Sets the callback invoked when the cursor enters or leaves the window content area.
        /// </summary>
        /// <param name="callback">Receives <c>true</c> when entered, <c>false</c> when left, or <c>null</c> to clear.</param>
        public unsafe void SetCursorEnterCallback(Action<bool>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.CursorEnter = null;
                Glfw.SetCursorEnterCallback(window, default(GLFWcursorenterfun));
                return;
            }

            s.CursorEnter = (_, entered) => callback(entered != 0);
            Glfw.SetCursorEnterCallback(window, s.CursorEnter);
        }

        /// <summary>
        ///     Sets the callback invoked when the scroll wheel is scrolled.
        /// </summary>
        /// <param name="callback">Receives the x and y scroll offsets, or <c>null</c> to clear.</param>
        public unsafe void SetScrollCallback(Action<double, double>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.Scroll = null;
                Glfw.SetScrollCallback(window, default(GLFWscrollfun));
                return;
            }

            s.Scroll = (_, xoffset, yoffset) => callback(xoffset, yoffset);
            Glfw.SetScrollCallback(window, s.Scroll);
        }

        /// <summary>
        ///     Sets the callback invoked when files or folders are dropped onto the window.
        /// </summary>
        /// <param name="callback">Receives the dropped UTF-8 paths, or <c>null</c> to clear.</param>
        public unsafe void SetDropCallback(Action<string[]>? callback)
        {
            var s = Store(window);
            if (callback is null)
            {
                s.Drop = null;
                Glfw.SetDropCallback(window, default(GLFWdropfun));
                return;
            }

            s.Drop = (_, pathCount, paths) =>
            {
                var result = new string[pathCount];
                for (var i = 0; i < pathCount; i++)
                    result[i] = Marshal.PtrToStringUTF8((nint)paths[i]) ?? string.Empty;
                callback(result);
            };
            Glfw.SetDropCallback(window, s.Drop);
        }

        #endregion

        #region Callback cleanup

        /// <summary>
        ///     Removes all managed callbacks registered for this window.
        /// </summary>
        /// <remarks>
        ///     Call this before <see cref="Destroy" /> if you want to release the
        ///     stored delegates promptly. Otherwise they are kept until the process
        ///     exits (window handles are process-scoped in practice).
        /// </remarks>
        public unsafe void ClearCallbacks()
        {
            if (!CbStore.TryRemove(window, out _)) return;
            Glfw.SetWindowPosCallback(window, default(GLFWwindowposfun));
            Glfw.SetWindowSizeCallback(window, default(GLFWwindowsizefun));
            Glfw.SetWindowCloseCallback(window, default(GLFWwindowclosefun));
            Glfw.SetWindowRefreshCallback(window, default(GLFWwindowrefreshfun));
            Glfw.SetWindowFocusCallback(window, default(GLFWwindowfocusfun));
            Glfw.SetWindowIconifyCallback(window, default(GLFWwindowiconifyfun));
            Glfw.SetWindowMaximizeCallback(window, default(GLFWwindowmaximizefun));
            Glfw.SetFramebufferSizeCallback(window, default(GLFWframebuffersizefun));
            Glfw.SetWindowContentScaleCallback(window, default(GLFWwindowcontentscalefun));
            Glfw.SetKeyCallback(window, default(GLFWkeyfun));
            Glfw.SetCharCallback(window, default(GLFWcharfun));
            Glfw.SetMouseButtonCallback(window, default(GLFWmousebuttonfun));
            Glfw.SetCursorPosCallback(window, default(GLFWcursorposfun));
            Glfw.SetCursorEnterCallback(window, default(GLFWcursorenterfun));
            Glfw.SetScrollCallback(window, default(GLFWscrollfun));
            Glfw.SetDropCallback(window, default(GLFWdropfun));
        }

        #endregion
    }

    #endregion

    #region Callback store

    private sealed class WindowCallbackStore
    {
        public GLFWcharfun? Char;
        public GLFWcursorenterfun? CursorEnter;
        public GLFWcursorposfun? CursorPos;
        public GLFWdropfun? Drop;
        public GLFWframebuffersizefun? FramebufferSize;
        public GLFWkeyfun? Key;
        public GLFWmousebuttonfun? MouseButton;
        public GLFWscrollfun? Scroll;
        public GLFWwindowclosefun? WindowClose;
        public GLFWwindowcontentscalefun? WindowContentScale;
        public GLFWwindowfocusfun? WindowFocus;
        public GLFWwindowiconifyfun? WindowIconify;
        public GLFWwindowmaximizefun? WindowMaximize;
        public GLFWwindowposfun? WindowPos;
        public GLFWwindowrefreshfun? WindowRefresh;
        public GLFWwindowsizefun? WindowSize;
    }

    #endregion
}
