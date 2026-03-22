using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000135 RID: 309
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("0DF65E71-FE11-4BBD-B69B-ED26CE261295")]
	[ComImport]
	public interface ICalSet4 : ICalSet3
	{
		// Token: 0x0600125E RID: 4702
		void _VtblGap1_49();

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600125F RID: 4703
		// (set) Token: 0x06001260 RID: 4704
		[DispId(48)]
		string Name { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] set; }
	}
}
