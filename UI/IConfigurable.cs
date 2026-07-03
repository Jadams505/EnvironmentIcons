namespace EnvironmentIcons.UI;
public interface IConfigurable<T>
{
	/// <summary>
	/// Used to take configuration settings in <paramref name="config"/> and apply them to this instance
	/// </summary>
	/// <param name="config"></param>
	public void GetConfigSettingsFrom(T config);

	/// <summary>
	/// Used to take configuration settings stored on the instance and apply them to the <paramref name="config"/>
	/// </summary>
	/// <param name="config"></param>
	public void ApplyConfigSettingsTo(T config);
}
