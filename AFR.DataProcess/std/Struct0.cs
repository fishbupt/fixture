using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace std
{
	// Token: 0x02000043 RID: 67
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 24)]
	internal struct Struct0
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x0007B350 File Offset: 0x00073F50
		public unsafe static void <MarshalCopy>(Struct0* pStruct0_0, Struct0* pStruct0_1)
		{
			bg bg_;
			initblk(ref bg_, 0, 1L);
			Struct0* ptr = <Module>.a(24UL, (void*)pStruct0_0, bg_);
			if (ptr != null)
			{
				<Module>.b(ptr, pStruct0_1);
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000EA3C File Offset: 0x0000DE3C
		public unsafe static void <MarshalDestroy>(Struct0* pStruct0_0)
		{
			<Module>.e(pStruct0_0);
		}

		// Token: 0x040001DE RID: 478
		private long a;

		// Token: 0x0200006D RID: 109
		[NativeCppClass]
		[StructLayout(LayoutKind.Sequential, Size = 40)]
		internal struct _Reallocation_guard
		{
			// Token: 0x040001F9 RID: 505
			private long a;
		}
	}
}
