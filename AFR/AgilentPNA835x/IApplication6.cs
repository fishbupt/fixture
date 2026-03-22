using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000126 RID: 294
	[DefaultMember("Visible")]
	[Guid("62B386E4-934F-492A-B863-D37F0BD57A0F")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface IApplication6 : IApplication5
	{
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001240 RID: 4672
		// (set) Token: 0x06001241 RID: 4673
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
