using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000117 RID: 279
	[TypeIdentifier]
	[Guid("BF89B5B0-4ADE-4C8C-A3D1-F06F7CEC751E")]
	[CompilerGenerated]
	[DefaultMember("Visible")]
	[ComImport]
	public interface IApplication9 : IApplication8
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001222 RID: 4642
		// (set) Token: 0x06001223 RID: 4643
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
