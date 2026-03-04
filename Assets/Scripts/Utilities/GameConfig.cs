using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameConfig : Singleton<GameConfig>
{
    public static LayerMask enemy_LayerMask = 1 << 9;
    public static LayerMask command_LayerMask = 1 << 10;
    //public static ConfigMissionRecord cfMission;
 
}
