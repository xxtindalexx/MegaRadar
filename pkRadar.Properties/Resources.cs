using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;

namespace MegaRadar.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				ResourceManager resourceManager = new ResourceManager("Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap booli_256x256
	{
		get
		{
			object obj = ResourceManager.GetObject("booli_256x256", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static UnmanagedMemoryStream EnemySpotted => ResourceManager.GetStream("EnemySpotted", resourceCulture);

	internal static UnmanagedMemoryStream Whoomp => ResourceManager.GetStream("Whoomp", resourceCulture);

    internal static UnmanagedMemoryStream RunAwayLittleGirl => ResourceManager.GetStream("RunAwayLittleGirl", resourceCulture);

    internal static UnmanagedMemoryStream TargetLocked => ResourceManager.GetStream("TargetLocked", resourceCulture);

    internal static UnmanagedMemoryStream PewPew => ResourceManager.GetStream("PewPew", resourceCulture);

    internal static UnmanagedMemoryStream Warning => ResourceManager.GetStream("Warning", resourceCulture);

    internal static UnmanagedMemoryStream Trolled => ResourceManager.GetStream("Trolled", resourceCulture);

    internal Resources()
	{
	}
}
