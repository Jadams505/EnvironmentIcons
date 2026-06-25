namespace EnvironmentIcons.UI;
public interface IConfigurable<T>
{
	public void GetConfigSettings(T config);

	public void SetConfigSettings(T config);
}
