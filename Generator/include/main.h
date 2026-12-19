#ifndef VK_VERSION_1_0
#define VK_VERSION_1_0
typedef void* VkInstance;
typedef void* VkPhysicalDevice;
typedef void* VkAllocationCallbacks;
typedef void* VkSurfaceKHR;
typedef int   VkResult;
typedef void* PFN_vkGetInstanceProcAddr;
typedef void* PFN_vkVoidFunction;
#endif

#include "glfw3.h"
#define GLFW_NATIVE_INCLUDE_NONE

/* ---- Windows ---- */
typedef void* HWND;
typedef void* HGLRC;

/* ---- macOS / Cocoa / NSGL ---- */
typedef unsigned long CGDirectDisplayID;
typedef void* id;

/* ---- X11 ---- */
typedef void* Display;
typedef void* Window;
typedef void* RRCrtc;
typedef void* RROutput;

/* ---- GLX ---- */
typedef void* GLXContext;
typedef void* GLXWindow;
typedef void* GLXFBConfig;

/* ---- EGL ---- */
typedef void* EGLDisplay;
typedef void* EGLContext;
typedef void* EGLSurface;
typedef void* EGLConfig;

/* ---- OSMesa ---- */
typedef void* OSMesaContext;

/* ---- Wayland ---- */
struct wl_display;
struct wl_output;
struct wl_surface;

#define GLFW_EXPOSE_NATIVE_WIN32
#define GLFW_EXPOSE_NATIVE_WGL
#define GLFW_EXPOSE_NATIVE_COCOA
#define GLFW_EXPOSE_NATIVE_NSGL
#define GLFW_EXPOSE_NATIVE_X11
#define GLFW_EXPOSE_NATIVE_GLX
#define GLFW_EXPOSE_NATIVE_EGL
#define GLFW_EXPOSE_NATIVE_OSMESA
#define GLFW_EXPOSE_NATIVE_WAYLAND

#include "glfw3native.h"
