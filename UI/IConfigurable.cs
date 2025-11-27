using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnvironmentIcons.UI;
public interface IConfigurable<T>
{
	public void GetConfigSettings(T config);

	public void SetConfigSettings(T config);
}
