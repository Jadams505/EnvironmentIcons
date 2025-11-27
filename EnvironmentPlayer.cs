using EnvironmentIcons.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EnvironmentIcons;

public class EnvironmentPlayer : ModPlayer
{
    public override void PreSavePlayer()
    {
        ClientConfig.Instance.SaveChanges(broadcast: false);
    }
}
