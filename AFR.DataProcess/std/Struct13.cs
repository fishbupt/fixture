using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace std
{
	// Token: 0x02000068 RID: 104
	[NativeCppClass]
	[UnsafeValueType]
	[StructLayout(LayoutKind.Sequential, Size = 32)]
	internal struct Struct13
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x0007B3D0 File Offset: 0x00073FD0
		public unsafe static void <MarshalCopy>(Struct13* pStruct13_0, Struct13* pStruct13_1)
		{
			bg bg_;
			initblk(ref bg_, 0, 1L);
			Struct13* ptr = <Module>.a(32UL, (void*)pStruct13_0, bg_);
			if (ptr != null)
			{
				<Module>.a(ptr, pStruct13_1);
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000E630 File Offset: 0x0000DA30
		public unsafe static void <MarshalDestroy>(Struct13* pStruct13_0)
		{
			<Module>.c(pStruct13_0);
		}

		// Token: 0x040001F5 RID: 501
		private long a;
	}
}
