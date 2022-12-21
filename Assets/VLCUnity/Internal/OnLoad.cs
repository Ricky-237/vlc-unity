using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace LibVLCSharp
{
    class OnLoad
    {
#if UNITY_ANDROID
        const string UnityPlugin = "libVLCUnityPlugin";
#else
        const string UnityPlugin = "VLCUnityPlugin";
#endif
        [DllImport(UnityPlugin, CallingConvention = CallingConvention.Cdecl, EntryPoint = "libvlc_unity_set_color_space")]
        static extern void SetColorSpace(UnityColorSpace colorSpace);

        [DllImport(UnityPlugin, CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr GetRenderEventFunc();

        [DllImport(UnityPlugin, CallingConvention = CallingConvention.Cdecl)]
        static extern void SetLogCallback(LogCallback cb);
        delegate void LogCallback(IntPtr request, int color, int size);

        [AOT.MonoPInvokeCallback(typeof(LogCallback))]
        static void OnLogCallback(IntPtr request, int color, int size)
        {
            string debug_string = Marshal.PtrToStringAnsi(request, size);

            debug_string =
                String.Format("{0}{1}{2}{3}{4}",
                "<color=",
                ((Color)color).ToString(),
                ">",
                debug_string,
                "</color>"
                );

            UnityEngine.Debug.Log(debug_string);
        }
        static UnityColorSpace PlayerColorSpace => QualitySettings.activeColorSpace == 0 ? UnityColorSpace.Gamma : UnityColorSpace.Linear;
        enum UnityColorSpace
        {
            Gamma = 0,
            Linear = 1,
        }

        enum Color { red, green, blue, black, white, yellow, orange };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void OnBeforeSceneLoadRuntimeMethod()
        {
            SetLogCallback(OnLogCallback);
            SetColorSpace(PlayerColorSpace);
#if UNITY_ANDROID
            GL.IssuePluginEvent(GetRenderEventFunc(), 1);
#endif
        }
    }
}