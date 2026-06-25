using EnvironmentIcons.Config;
using Terraria.ModLoader;

namespace EnvironmentIcons;

public class EnvironmentPlayer : ModPlayer
{
    public override void PreSavePlayer()
    {
        ClientConfig.Instance.SaveChanges(broadcast: false);
    }
}
