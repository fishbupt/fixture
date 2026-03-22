using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace std
{
	// Token: 0x02000045 RID: 69
	[NativeCppClass]
	[StructLayout(LayoutKind.Sequential, Size = 24)]
	internal struct Struct1
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x0007B390 File Offset: 0x00073F90
		public unsafe static void <MarshalCopy>(Struct1* pStruct1_0, Struct1* pStruct1_1)
		{
			bg bg_;
			initblk(ref bg_, 0, 1L);
			Struct1* ptr = <Module>.a(24UL, (void*)pStruct1_0, bg_);
			if (ptr != null)
			{
				<Module>.a(ptr, pStruct1_1);
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000EA28 File Offset: 0x0000DE28
		public unsafe static void <MarshalDestroy>(Struct1* pStruct1_0)
		{
			<Module>.d(pStruct1_0);
		}

		// Token: 0x040001DF RID: 479
		private long a;

		// Token: 0x0200006C RID: 108
		[NativeCppClass]
		[StructLayout(LayoutKind.Sequential, Size = 40)]
		internal struct _Reallocation_guard
		{
			// Token: 0x040001F8 RID: 504
			private long a;
		}
	}
}
