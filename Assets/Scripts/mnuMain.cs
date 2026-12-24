#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
using UnityEngine;
//using static System.Net.Mime.MediaTypeNames;

[Serializable]
public class mnuMain : MonoBehaviour
{
    public Texture2D guiTexRank;

    public Rect guiPosRank;

    public GUIStyle guiStyleRank;

    private Rect guiPosRankLabel;

    public GUIContent guiContentRankLabel;

    public GUIStyle guiStyleRankLabel;

    private Rect guiPosRankScoreLabel;

    public GUIContent guiContentScoreLabel;

    public GUIStyle guiStyleScoreLabel;

    private int PLAYER_RANK_PRIVATE;

    private int PLAYER_RANK_PRIVATE_FIRST;

    private int PLAYER_RANK_LANCE_CORPORAL;

    private int PLAYER_RANK_CORPORAL;

    private int PLAYER_RANK_SEARGENT;

    private int PLAYER_RANK_GUNNERY_SEARGENT;

    private int PLAYER_RANK_FIRST_LEUTENANT;

    private int PLAYER_RANK_MAJOR;

    private int PLAYER_RANK_COLONEL;

    private int PLAYER_RANK_BRIGADIER_GENERAL;

    private int playerCurrentRank;

    private int locaPlayerHighScore;

    private string strHighScore;

    private bool hasSystemInitialised;

    private string strSystemInit;

    private int systemInitDelayCount;

    public Texture2D mnuTexSinglePlayer;

    public Rect posButtonSinglePlayer;

    public GUIContent guiContentSinglePlayer;

    public Texture2D mnuTexOpenFientLogo;

    public GUIStyle uiStyleOpenFientLogo;

    public Rect posButtonOpenFientLogo;

    public GUIContent guiContentOpenFientLogo;

    public Texture2D mnuTexHelp;

    public Rect posButtonHelp;

    public GUIStyle uiStyleButtonHelp;

    public GUIContent guiContentButtonHelp;

    public Texture2D mnuTexBg;

    public GUIStyle uiStyleBg;

    public Rect posButtonBg;

    public GUIContent guiContentBg;

    public string strTextRank;

    public string strTextScore;

    public float doneWithMenu;

    private GameWorld worldScript;

    private bool bHasMenuInitialsed;

    private int LOCAL_PLAYER;

    public int disPlayDotId;

    private float elaspeTime;

    private float interval;

    public GUIStyle guiStyleLabel;

    private int testdata;

    public virtual void initGUIElement()
    {
        guiPosRankLabel = new Rect(0f, 0f, 120f, 32f);
        guiPosRankScoreLabel = new Rect(0f, 0f, 320f, 32f);
        guiPosRankLabel.x = guiPosRank.x;
        guiPosRankLabel.y = guiPosRank.y;
        guiPosRankLabel.x -= guiPosRankLabel.width;
        guiPosRankScoreLabel.x = guiPosRankLabel.x;
        guiPosRankScoreLabel.y = guiPosRank.y - guiPosRank.height * 0.75f;
    }

    public virtual void OnEnable()
    {
        transform.position = new Vector3(0f, 0f, -100f);
        if ((bool)GetComponent<GUITexture>())
        {
            GetComponent<GUITexture>().enabled = true;
        }
    }

    public virtual void OnDisable()
    {
        transform.position = new Vector3(0f, 0f, -100f);
        if ((bool)GetComponent<GUITexture>())
        {
            GetComponent<GUITexture>().enabled = false;
        }
    }

    public virtual void myFeintApprovalScreenClosed()
    {
        bool flag = true;
    }

    public virtual void myUserSentChallenges()
    {
    }

    public virtual void myFeintSendChallengeScreenClosed()
    {
        bool flag = true;
    }

    public virtual void myFollowingResultDelegate(bool success, bool isFollowingAnyone)
    {
        if (!isFollowingAnyone)
        {
        }
    }

    public virtual void myDeferredResultEventHandlerOnScoreSubmitted(bool result)
    {
        if (!result)
        {
        }
    }

    public virtual void displayLocalPlayerHighScore()
    {
        if (locaPlayerHighScore >= 0 && locaPlayerHighScore < 500)
        {
            playerCurrentRank = PLAYER_RANK_PRIVATE;
            strTextRank = "Private";
        }
        else if (locaPlayerHighScore >= 500 && locaPlayerHighScore < 1500)
        {
            playerCurrentRank = PLAYER_RANK_PRIVATE_FIRST;
            strTextRank = "Private";
        }
        else if (locaPlayerHighScore >= 1500 && locaPlayerHighScore < 3500)
        {
            playerCurrentRank = PLAYER_RANK_CORPORAL;
            strTextRank = "Corporal";
        }
        else if (locaPlayerHighScore >= 3500 && locaPlayerHighScore < 5000)
        {
            playerCurrentRank = PLAYER_RANK_CORPORAL;
            strTextRank = "Corporal";
        }
        else if (locaPlayerHighScore >= 5000 && locaPlayerHighScore < 10000)
        {
            playerCurrentRank = PLAYER_RANK_SEARGENT;
            strTextRank = "Seargent";
        }
        else if (locaPlayerHighScore >= 10000 && locaPlayerHighScore < 20000)
        {
            playerCurrentRank = PLAYER_RANK_SEARGENT;
            strTextRank = "Seargent";
        }
        else if (locaPlayerHighScore >= 20000 && locaPlayerHighScore < 35000)
        {
            playerCurrentRank = PLAYER_RANK_FIRST_LEUTENANT;
            strTextRank = "Leutenant";
        }
        else if (locaPlayerHighScore >= 35000 && locaPlayerHighScore < 50000)
        {
            playerCurrentRank = PLAYER_RANK_MAJOR;
            strTextRank = "Major";
        }
        else if (locaPlayerHighScore >= 50000 && locaPlayerHighScore < 100000)
        {
            playerCurrentRank = PLAYER_RANK_COLONEL;
            strTextRank = "Colonel";
        }
        else if (locaPlayerHighScore >= 100000)
        {
            playerCurrentRank = PLAYER_RANK_BRIGADIER_GENERAL;
            strTextRank = "General";
        }

        if (locaPlayerHighScore < 10)
        {
            strHighScore = "High Score " + "00000" + (object)locaPlayerHighScore;
        }
        else if (locaPlayerHighScore > 10 && locaPlayerHighScore < 100)
        {
            strHighScore = "High Score " + "0000" + (object)locaPlayerHighScore;
        }
        else if (locaPlayerHighScore > 100 && locaPlayerHighScore < 1000)
        {
            strHighScore = "High Score " + "000" + (object)locaPlayerHighScore;
        }
        else if (locaPlayerHighScore > 1000 && locaPlayerHighScore < 10000)
        {
            strHighScore = "High Score " + "00" + (object)locaPlayerHighScore;
        }
        else if (locaPlayerHighScore > 10000 && locaPlayerHighScore < 100000)
        {
            strHighScore = "High Score " + "0" + (object)locaPlayerHighScore;
        }

        strTextScore = string.Empty + strHighScore;
    }

    public virtual void saveScoreData()
    {
        if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            return;
        }

        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        for (int i = 1; i <= 6; i++)
        {
            int playerHighScoreInAllLevel = worldScript.getPlayerHighScoreInAllLevel(i);
            fileSystem.savePlayerHighScoreInAllLevelByPlayerId(playerHighScoreInAllLevel, i);
            for (int j = 1; j <= 5; j++)
            {
                int playerHighScoreByLevelId = worldScript.getPlayerHighScoreByLevelId(j, i);
                fileSystem.savePlayerHighScoreInLevelByPlayerId(playerHighScoreByLevelId, j, i);
            }
        }
    }

    public virtual void loadScoreData()
    {
        for (int i = 1; i <= 6; i++)
        {
            int hscore = fileSystem.readPlayerHighScoreInAllLevelByPlayerId(i);
            worldScript.setPlayerHighScoreInAllLevel(hscore, i);
            for (int j = 1; j <= 5; j++)
            {
                int highscore = fileSystem.readPlayerHighScoreInLevelByPlayerId(j, i);
                worldScript.setPlayerHighScoreByLevelId(highscore, j, i);
            }
        }
    }

    public virtual void showMenu()
    {
        doneWithMenu = 0f;
        enabled = true;
        if ((bool)GetComponent<GUITexture>())
        {
            GetComponent<GUITexture>().enabled = true;
        }

        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        if (hasSystemInitialised)
        {
            saveScoreData();
            locaPlayerHighScore = worldScript.getPlayerHighScoreInAllLevel(LOCAL_PLAYER);
            displayLocalPlayerHighScore();
            worldScript.setGameRunning(bRunning: false);
        }

        bHasMenuInitialsed = true;
    }

    public virtual void hideMenu()
    {
        doneWithMenu = 1f;
        enabled = false;
        if ((bool)GetComponent<GUITexture>())
        {
            GetComponent<GUITexture>().enabled = false;
        }
    }

    public virtual bool isButtonPlayDown()
    {
        bool result = false;
        if (GUI.RepeatButton(posButtonSinglePlayer, guiContentSinglePlayer))
        {
            if (inAppInterface.hasFeatureRequestCompletedCs() != 0)
            {
                hideMenu();
                worldScript.showMenuLevelSelect();
            }

            result = true;
        }

        return result;
    }

    public virtual void doMenuUI()
    {
        if (GUI.Button(posButtonHelp, string.Empty, uiStyleButtonHelp) && (bool)worldScript)
        {
            worldScript.setGameMode(CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING);
            worldScript.loadLevel(CLevelData.LEVEL_ID_DEMO);
            if (Application.platform == RuntimePlatform.OSXEditor)
            {
                worldScript.addPlayerName("player");
            }

            if (worldScript.createGameEngine() != 0)
            {
                hideMenu();
            }
        }

        if (GUI.RepeatButton(posButtonOpenFientLogo, guiContentOpenFientLogo))
        {
            worldScript.showMenuCredit();
        }

        GUI.BeginGroup(new Rect(0f, 0f, 480f, 320f));
        GUI.backgroundColor = Color.clear;
        if (isButtonPlayDown() && Event.current.type == EventType.MouseMove && (bool)worldScript.audioClipUISelection)
        {
            worldScript.playAudio(worldScript.audioClipUISelection);
        }

        GUI.color = Color.white;
        GUI.backgroundColor = Color.clear;
        guiStyleRankLabel.normal.textColor = Color.white;
        guiStyleScoreLabel.normal.textColor = Color.white;
        guiStyleRank.normal.textColor = Color.white;
        GUI.Box(guiPosRank, worldScript.getPlayerRankIcon(playerCurrentRank), guiStyleRank);
        GUI.Label(guiPosRankLabel, strTextRank, guiStyleRankLabel);
        GUI.Label(guiPosRankScoreLabel, strTextScore, guiStyleScoreLabel);
        GUI.EndGroup();
    }

    public virtual void Awake()
    {
        initGUIElement();
        enabled = false;
        bHasMenuInitialsed = false;
    }

    public virtual void Start()
    {
        elaspeTime = interval;
    }

    public virtual void OnGUI()
    {
        GUI.color = Color.white;
        GUI.backgroundColor = Color.white;
        GUI.Box(new Rect(0f, 0f, 480f, 320f), string.Empty, uiStyleBg);
        if (hasSystemInitialised)
        {
            doMenuUI();
        }
        else
        {
            performSystemInitDisplay();
        }
    }

    public virtual void performSystemInitDisplay()
    {
        if (!(elaspeTime >= 0f))
        {
            switch (disPlayDotId)
            {
                case 0:
                    strSystemInit = "Iinitialising ";
                    break;
                case 1:
                    strSystemInit = "Iinitialising.";
                    break;
                case 2:
                    strSystemInit = "Iinitialising..";
                    break;
                case 3:
                    strSystemInit = "Iinitialising...";
                    break;
                case 4:
                    strSystemInit = "Iinitialising....";
                    break;
            }

            disPlayDotId++;
            if (disPlayDotId > 4)
            {
                disPlayDotId = 0;
            }

            elaspeTime = interval;
        }
        else
        {
            elaspeTime -= Time.deltaTime;
        }

        GUI.Label(new Rect(116f, 265f, 246f, 64f), strSystemInit, guiStyleLabel);
    }

    public virtual void Update()
    {
        if (!hasSystemInitialised && inAppInterface.hasFeatureRequestCompletedCs() != 0)
        {
            hasSystemInitialised = true;
            worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
            loadScoreData();
            locaPlayerHighScore = worldScript.getPlayerHighScoreInAllLevel(LOCAL_PLAYER);
            displayLocalPlayerHighScore();
        }
    }

    public virtual void Main()
    {
    }

    public mnuMain()
    {
        PLAYER_RANK_PRIVATE = 1;
        PLAYER_RANK_PRIVATE_FIRST = 2;
        PLAYER_RANK_LANCE_CORPORAL = 3;
        PLAYER_RANK_CORPORAL = 4;
        PLAYER_RANK_SEARGENT = 5;
        PLAYER_RANK_GUNNERY_SEARGENT = 6;
        PLAYER_RANK_FIRST_LEUTENANT = 7;
        PLAYER_RANK_MAJOR = 8;
        PLAYER_RANK_COLONEL = 9;
        PLAYER_RANK_BRIGADIER_GENERAL = 10;
        playerCurrentRank = PLAYER_RANK_PRIVATE;
        strHighScore = " ";
        strSystemInit = "Iinitialising";
        doneWithMenu = 1f;
        LOCAL_PLAYER = 1;
        interval = 1f;
    }
}
#if false // Decompilation log
'68' items in cache
------------------
Resolve: 'mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
WARN: Version mismatch. Expected: '4.0.0.0', Got: '2.0.0.0'
Load from: 'C:\Windows\Microsoft.NET\Framework64\v2.0.50727\mscorlib.dll'
------------------
Resolve: 'UnityEngine, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.dll'
------------------
Resolve: 'UnityScript.Lang, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null'
Could not find by name: 'UnityScript.Lang, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null'
------------------
Resolve: 'Boo.Lang, Version=2.0.9.5, Culture=neutral, PublicKeyToken=32c39770e9a21a67'
Could not find by name: 'Boo.Lang, Version=2.0.9.5, Culture=neutral, PublicKeyToken=32c39770e9a21a67'
------------------
Resolve: 'mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Found single assembly: 'mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089'
Load from: 'C:\Windows\Microsoft.NET\Framework64\v2.0.50727\mscorlib.dll'
------------------
Resolve: 'Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'Assembly-CSharp-firstpass'
------------------
Resolve: 'UnityEngine.AccessibilityModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.AccessibilityModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.AccessibilityModule.dll'
------------------
Resolve: 'UnityEngine.ParticleSystemModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ParticleSystemModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ParticleSystemModule.dll'
------------------
Resolve: 'UnityEngine.PhysicsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.PhysicsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.PhysicsModule.dll'
------------------
Resolve: 'UnityEngine.VehiclesModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.VehiclesModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.VehiclesModule.dll'
------------------
Resolve: 'UnityEngine.ClothModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ClothModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ClothModule.dll'
------------------
Resolve: 'UnityEngine.AIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.AIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.AIModule.dll'
------------------
Resolve: 'UnityEngine.AnimationModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.AnimationModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.AnimationModule.dll'
------------------
Resolve: 'UnityEngine.TextRenderingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.TextRenderingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.TextRenderingModule.dll'
------------------
Resolve: 'UnityEngine.UIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UIModule.dll'
------------------
Resolve: 'UnityEngine.TerrainPhysicsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.TerrainPhysicsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.TerrainPhysicsModule.dll'
------------------
Resolve: 'UnityEngine.IMGUIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.IMGUIModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.IMGUIModule.dll'
------------------
Resolve: 'UnityEngine.ClusterInputModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ClusterInputModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ClusterInputModule.dll'
------------------
Resolve: 'UnityEngine.ClusterRendererModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ClusterRendererModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ClusterRendererModule.dll'
------------------
Resolve: 'UnityEngine.UNETModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UNETModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UNETModule.dll'
------------------
Resolve: 'UnityEngine.DirectorModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.DirectorModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.DirectorModule.dll'
------------------
Resolve: 'UnityEngine.UnityAnalyticsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityAnalyticsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityAnalyticsModule.dll'
------------------
Resolve: 'UnityEngine.PerformanceReportingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.PerformanceReportingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.PerformanceReportingModule.dll'
------------------
Resolve: 'UnityEngine.UnityConnectModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityConnectModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityConnectModule.dll'
------------------
Resolve: 'UnityEngine.WebModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.WebModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.WebModule.dll'
------------------
Resolve: 'UnityEngine.ARModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ARModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ARModule.dll'
------------------
Resolve: 'UnityEngine.VRModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.VRModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.VRModule.dll'
------------------
Resolve: 'UnityEngine.UIElementsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UIElementsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UIElementsModule.dll'
------------------
Resolve: 'UnityEngine.StyleSheetsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.StyleSheetsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.StyleSheetsModule.dll'
------------------
Resolve: 'UnityEngine.AssetBundleModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.AssetBundleModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.AssetBundleModule.dll'
------------------
Resolve: 'UnityEngine.AudioModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.AudioModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.AudioModule.dll'
------------------
Resolve: 'UnityEngine.CrashReportingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.CrashReportingModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.CrashReportingModule.dll'
------------------
Resolve: 'UnityEngine.GameCenterModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.GameCenterModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.GameCenterModule.dll'
------------------
Resolve: 'UnityEngine.GridModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.GridModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.GridModule.dll'
------------------
Resolve: 'UnityEngine.ImageConversionModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ImageConversionModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ImageConversionModule.dll'
------------------
Resolve: 'UnityEngine.InputModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.InputModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.InputModule.dll'
------------------
Resolve: 'UnityEngine.JSONSerializeModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.JSONSerializeModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.JSONSerializeModule.dll'
------------------
Resolve: 'UnityEngine.ParticlesLegacyModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ParticlesLegacyModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ParticlesLegacyModule.dll'
------------------
Resolve: 'UnityEngine.Physics2DModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.Physics2DModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.Physics2DModule.dll'
------------------
Resolve: 'UnityEngine.ScreenCaptureModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.ScreenCaptureModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.ScreenCaptureModule.dll'
------------------
Resolve: 'UnityEngine.SharedInternalsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.SharedInternalsModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.SharedInternalsModule.dll'
------------------
Resolve: 'UnityEngine.SpriteMaskModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.SpriteMaskModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.SpriteMaskModule.dll'
------------------
Resolve: 'UnityEngine.SpriteShapeModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.SpriteShapeModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.SpriteShapeModule.dll'
------------------
Resolve: 'UnityEngine.TerrainModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.TerrainModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.TerrainModule.dll'
------------------
Resolve: 'UnityEngine.TilemapModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.TilemapModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.TilemapModule.dll'
------------------
Resolve: 'UnityEngine.UnityWebRequestModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityWebRequestModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityWebRequestModule.dll'
------------------
Resolve: 'UnityEngine.UnityWebRequestAudioModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityWebRequestAudioModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityWebRequestAudioModule.dll'
------------------
Resolve: 'UnityEngine.UnityWebRequestTextureModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityWebRequestTextureModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityWebRequestTextureModule.dll'
------------------
Resolve: 'UnityEngine.UnityWebRequestWWWModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.UnityWebRequestWWWModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.UnityWebRequestWWWModule.dll'
------------------
Resolve: 'UnityEngine.VideoModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.VideoModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.VideoModule.dll'
------------------
Resolve: 'UnityEngine.WindModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.WindModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.WindModule.dll'
------------------
Resolve: 'UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Found single assembly: 'UnityEngine.CoreModule, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'
Load from: 'C:\Program Files\Unity\Hub\Editor\2017.4.40f1\Editor\Data\Managed\UnityEngine\UnityEngine.CoreModule.dll'
#endif
