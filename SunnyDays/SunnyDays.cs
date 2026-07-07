using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ConsoleLib.Console;
using Qud.UI;
using XRL.UI;
using XRL.UI.Framework;
using XRL.World;
using XRL.World.Capabilities;
using UnityEngine;


namespace XRL.Core
{
    [CoreUIPlugin]
    public class CattlesquatSunnyDaysCore : ICoreUIPlugin
    {
        public static readonly string MOD_ID = "SunnyDays";

        public override bool PlayerCommand(ref string Command)
        {
            if (Command == "CmdWaitUntilMorning")
            {
                if (CattlesquatSunnyDaysActionManager.IsSunny())
                {
                    Popup.ShowFail("It is already sunny.");
                }
                else if (!AutoAct.ShouldHostilesInterrupt("z", popSpot: true))
                {
                    AutoAct.Setting = "z";
                    SoundManager.PlayUISound("sfx_wait", Volume: 0.1f, Interface: true);
                    The.Player.PassTurn();

                    int turns = CattlesquatSunnyDaysActionManager.TurnsUntilSunny();
                    Loading.SetLoadingStatus("Resting until sunny... (" + turns + " turn" + ((turns != 1) ? "s" : "") + ")");
                }

                Command = "CmdUnknown";
            }

            return true;
        }
    }

    [ActionManagerPlugin]
    public class CattlesquatSunnyDaysActionManager : IActionManagerPlugin
    {
        public static readonly string MOD_ID = "SunnyDays";
        
        // Using these instead of the original IsDay() and TurnsUntilDay() in Calendar.cs, so that "Sunny" always means the sun is "fully up" (in base game, IsDay begins returning true at "first light")
        public static bool IsSunny() => Calendar.CurrentDaySegment >= Calendar.StartOfDay && Calendar.CurrentDaySegment < Calendar.StartOfNight - 800; // Sun is fully up at "StartOfDay", but fully set at "StartofNight". Sunrise/sunset take 80 turns (ish).
        public static int TurnsUntilSunny()
        {
            if (IsSunny()) return 0;
            if (Calendar.CurrentDaySegment < Calendar.StartOfDay) return (Calendar.StartOfDay - Calendar.CurrentDaySegment)/10;  
            return (Calendar.StartOfDay + Calendar.TurnsPerDay * 10 - Calendar.CurrentDaySegment) / 10;
        }

        public override bool ProcessAutoAct(ref char Ctl, ref string Action)
        {
            if (Ctl == 'z')
            {
                if (IsSunny())
                {
                    Loading.SetLoadingStatus("Done resting.");
                    AutoAct.Interrupt();
                }
                else
                {
                    The.ActionManager.Actor.PassTurn();

                    int turns = TurnsUntilSunny();

                    Loading.SetLoadingStatus(
                        "Resting until sunny... (" + turns + " turn" + ((turns == 1) ? "" : "s") + ")");
                    
                    if ((++The.ActionManager.RestingUntilHealedCount % 10) == 0)
                    {
                        XRLCore.TenPlayerTurnsPassed();
                        The.Core.RenderBase(UpdateSidebar: false, DuringRestOkay: true);
                    }
                }

                return false;
            }

            return true;
        }
    }

}

