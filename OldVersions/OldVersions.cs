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

namespace BrighterWeightsOldVersions
{
    [HasCallStartOfGameSession]
    public class OldVersions : IPlayerPart
    {
        public static readonly string MOD_ID = "SunnyDays";
        
        [CallStartOfGameSession]
        public static void LoadGameCallback()
        {
            XRL.UI.Popup.ShowFail("The Sunny Days mod presently only works on the experimental branch. Eventually when experimental ships to beta and eventually stable branches, it will begin working here too.");
        }
	}
}
