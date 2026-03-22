using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000116 RID: 278
	[TypeIdentifier]
	[Guid("8A74F1D8-884E-4E5A-92B4-101AC024895C")]
	[DefaultMember("Visible")]
	[CompilerGenerated]
	[ComImport]
	public interface IApplication10 : IApplication9
	{
		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001220 RID: 4640
		// (set) Token: 0x06001221 RID: 4641
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
