using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GraphProcessor;
using System.Linq;

namespace Mixture
{
	[Documentation(@"
Allow to adjust the gamma (exponent) of input image. The color is clamped so it treats negative values as zeroes. Does not apply to Alpha channel.
")]

	[System.Serializable, NodeMenuItem("Color/Gamma"), NodeMenuItem("Color/Exponent")]
	public class Gamma : FixedShaderNode
	{
		public override string name => "Gamma";

		public override string shaderName => "Hidden/Mixture/Gamma";

		public override bool displayMaterialInspector => true;

		// Enumerate the list of material properties that you don't want to be turned into a connectable port.
		protected override IEnumerable<string> filteredOutProperties => new string[]{};
	}
}