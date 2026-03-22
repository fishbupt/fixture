using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000123 RID: 291
	[DefaultMember("Visible")]
	[Guid("20A0B1E4-3D10-42E1-993D-FCA641366992")]
	[TypeIdentifier]
	[CompilerGenerated]
	[ComImport]
	public interface IApplication3 : IApplication2
	{
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x0600123A RID: 4666
		// (set) Token: 0x0600123B RID: 4667
		[DispId(0)]
		[IndexerName("Visible")]
		bool Visible { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
