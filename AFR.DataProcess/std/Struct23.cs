using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace std
{
	// Token: 0x0200007B RID: 123
	[NativeCppClass]
	[UnsafeValueType]
	[StructLayout(LayoutKind.Sequential, Size = 32)]
	internal struct Struct23
	{
		// Token: 0x04000206 RID: 518
		private long a;

		// Token: 0x0200007C RID: 124
		[NativeCppClass]
		[UnsafeValueType]
		[CLSCompliant(false)]
		[StructLayout(LayoutKind.Explicit, Size = 16)]
		public struct _Bxty
		{
			// Token: 0x04000207 RID: 519
			[FieldOffset(0)]
			private long a;
		}
	}
}
