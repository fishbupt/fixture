using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000124 RID: 292
	[TypeIdentifier]
	[DefaultMember("Visible")]
	[CompilerGenerated]
	[Guid("9757B11A-6092-439D-B4F3-310A2993E291")]
	[ComImport]
	public interface IApplication4 : IApplication3
	{
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600123C RID: 4668
		// (set) Token: 0x0600123D RID: 4669
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
