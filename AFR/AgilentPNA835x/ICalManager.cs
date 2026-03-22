using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200012A RID: 298
	[CompilerGenerated]
	[Guid("3E177463-A3B0-11D5-8D6C-00108334AE96")]
	[TypeIdentifier]
	[ComImport]
	public interface ICalManager
	{
		// Token: 0x06001256 RID: 4694
		void _VtblGap1_6();

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001257 RID: 4695
		[DispId(7)]
		ICalSets CalSets { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
