using Terraria.UI;

namespace EnvironmentIcons.UI;
public class EnvironmentIconsState : UIState
{
	public UIDraggableContainer? Container { get; private set; }

	public override void OnInitialize()
	{
		Container = new()
		{
			Top = { Percent = 0.5f },
			Left = { Percent = 0.5f },
			Width = { Percent = 0.1f },
			Height = { Percent = 0.1f },
			MinWidth = { Pixels = 40 },
			MinHeight = { Pixels = 40 },
		};
		Append(Container);
	}
}
