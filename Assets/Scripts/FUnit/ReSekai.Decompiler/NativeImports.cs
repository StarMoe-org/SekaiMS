#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincosf(float value, ref float sine, ref float cosine);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float cosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float sinf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double fmod(double value, double divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float acosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atanf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atan2f(float y, float x);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float asinf(float value);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static void sincosf(float value, ref float sine, ref float cosine) { sine = global::System.MathF.Sin(value); cosine = global::System.MathF.Cos(value); }
        public static float cosf(float value) => global::System.MathF.Cos(value);
        public static float sinf(float value) => global::System.MathF.Sin(value);
        public static double fmod(double value, double divisor) => value % divisor;
        public static double cos(double value) => global::System.Math.Cos(value);
        public static float fmodf(float value, float divisor) => value % divisor;
        public static float acosf(float value) => global::System.MathF.Acos(value);
        public static float atanf(float value) => global::System.MathF.Atan(value);
        public static float atan2f(float y, float x) => global::System.MathF.Atan2(y, x);
        public static float asinf(float value) => global::System.MathF.Asin(value);
    }
}
#endif
