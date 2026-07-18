using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ConsoleLib.Console;
using Qud.UI;
using XRL;
using XRL.UI;
using XRL.World;
using XRL.World.Parts;

namespace CattlesquatOldVersions
{
    [HasCallAfterGameLoaded]
    public class OldVersions : IPlayerPart
    {
        public static readonly string MOD_ID = "SunnyDays";
        
        [CallAfterGameLoaded]
        public static void LoadGameCallback()
        {
            XRL.UI.Popup.ShowFail("The Sunny Days mod presently only works on the experimental branch. Eventually when experimental ships to beta and eventually stable branches, it will begin working here too. you go to the Caves of Qud page in your Steam library, click the gear icon for 'Manage', then click 'Properties...' and then click on the 'Game Versions and Betas' tab on the left and you can select 'lang-experimental'. But remember, it's 'experimental' for a reason hohohohoho...");
        }
    }
    
    [PlayerMutator]
    public class MyPlayerMutator : IPlayerMutator
    {
        public void mutate(GameObject player)
        {
            XRL.UI.Popup.ShowFail("The Sunny Days mod presently only works on the experimental branch. Eventually when experimental ships to beta and eventually stable branches, it will begin working here too. you go to the Caves of Qud page in your Steam library, click the gear icon for 'Manage', then click 'Properties...' and then click on the 'Game Versions and Betas' tab on the left and you can select 'lang-experimental'. But remember, it's 'experimental' for a reason hohohohoho...");
        }
    }
}
