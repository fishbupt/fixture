using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000132 RID: 306
	[CompilerGenerated]
	[Guid("3E177467-A3B0-11D5-8D6C-00108334AE96")]
	[TypeIdentifier]
	[ComImport]
	public interface ICalSet
	{
		// Token: 0x0600125C RID: 4700
		void _VtblGap1_10();

		// Token: 0x0600125D RID: 4701
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int HasCalType([In] NACalType Type, [In] int port1, [In] int port2 = 0, [In] int port3 = 0);
	}
}
