using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x0200011D RID: 285
	[DefaultMember("Visible")]
	[TypeIdentifier]
	[CompilerGenerated]
	[Guid("C217BE41-99CB-465C-A08C-0A6E03473B92")]
	[ComImport]
	public interface IApplication16 : IApplication15
	{
		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x0600122E RID: 4654
		// (set) Token: 0x0600122F RID: 4655
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
