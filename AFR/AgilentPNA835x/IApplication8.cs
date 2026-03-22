using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000128 RID: 296
	[DefaultMember("Visible")]
	[Guid("3962BBB8-2F0D-495A-ACA8-55CB21704DC8")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface IApplication8 : IApplication7
	{
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001244 RID: 4676
		// (set) Token: 0x06001245 RID: 4677
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
