using System.IO;
using System.Text;

namespace HTVroom.Utils;

public sealed class NulTextWriter : TextWriter
{
	public override Encoding Encoding => Encoding.UTF8;
}
