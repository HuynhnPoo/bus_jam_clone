using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Constans
{
    // ===========system ==============
    public static string colorURPRenderer = "_BaseColor";
    public static string colorBuiltInRenderer = "_Color";
    //============= playerfref key ===============
    public const string newGameKey = "NewGame_Key";
    public const string changeColorKey = "ChangeColor_key";
    public const string undoKey = "Undo_key";
    public static string coinSaveKey = "CoinSave";

    public const string PREF_CLAIMED_COUNT = "CheckIn_ClaimedCount"; // Số ngày đã nhận (0 -> 7)
    public const string PREF_LAST_DATE = "CheckIn_LastDate";         // Ngày cuối cùng bấm nhận (yyyy-MM-dd)
    public const string PREF_NO_ADS = "No_Ads";

    //==============Key==============
    public static string coinKeyPool = "CoinPool";
    public static string gameOverKey = "Game Over!";
    public static string gameWonKey = "Win";

    // =============== sound=======

    public static string win_SFX = "Win_SFX";
    public static string lose_SFX = "Lose_SFX";
    public static string click_SFX = "Click_SFX";


}
