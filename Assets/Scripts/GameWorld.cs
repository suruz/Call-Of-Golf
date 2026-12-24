#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
//using Boo.Lang.Runtime;
using UnityEngine;
//using UnityScript.Lang;

[Serializable]
public class GameWorld : MonoBehaviour
{
    public Texture2D[] texPlayerRankIcons;

    public mnuMain menuMain;

    public GameObject menuScore;

    public rotateAroundCam menuInGame;

    public mnuSelectLevel menuLevelSel;

    public mnuMultiPlayer menuMultiplayer;

    public CreditScript menuCredit;

    private int gameMode;

    private bool bGameRunning;

    private bool bIsGameOver;

    private int showingInGameMenu;

    private GameObject currentSelectedMenu;

    public rotateAroundCam GameEngine;

    public shadowProjector projector;

    private Vector3 gLevelBoundMax;

    private Vector3 gLevelBoundMin;

    private GameObject currentGameLevel;

    private rotateAroundCam currentGameEngine;

    private rotateAroundCam currentAiGameEngine;

    private float countDown;

    private int roundRobinCount;

    private int playerCount;

    private Projector projector01;

    private Projector projector02;

    private Projector projector03;

    private Projector projector04;

    private Projector projector05;

    private Projector projector06;

    public GameObject playerBallPrefab;

    private rotateAroundCam player1;

    private rotateAroundCam player2;

    private rotateAroundCam player3;

    private rotateAroundCam player4;

    private rotateAroundCam player5;

    private rotateAroundCam player6;

    private rotateAroundCam engine1;

    private rotateAroundCam engine2;

    private rotateAroundCam engine3;

    private rotateAroundCam engine4;

    private rotateAroundCam engine5;

    private rotateAroundCam engine6;

    private string playerName1;

    private string playerName2;

    private string playerName3;

    private string playerName4;

    private string playerName5;

    private string playerName6;

    public GameObject gLevel01Prefab;

    public GameObject gLevel02Prefab;

    public GameObject gLevel03Prefab;

    public GameObject gLevel04Prefab;

    public GameObject gLevel05Prefab;

    private GameObject gLevel01;

    private GameObject gLevel02;

    private GameObject gLevel03;

    private GameObject gLevel04;

    private GameObject gLevel05;

    private int gLevel01HighScore;

    private int gLevel02HighScore;

    private int gLevel03HighScore;

    private int gLevel04HighScore;

    private int gLevel05HighScore;

    private int gLevel01CurrentScore;

    private int gLevel02CurrentScore;

    private int gLevel03CurrentScore;

    private int gLevel04CurrentScore;

    private int gLevel05CurrentScore;

    private int bcurLevelDisabled;

    private bool bLevelDone;

    private GameObject gskybox;

    private GameObject dlight;

    private GameObject ground;

    private GameObject ball01;

    private GameObject ball02;

    private GameObject ball03;

    private GameObject ball04;

    private GameObject ball05;

    private GameObject ball06;

    private TextMesh tm;

    private Projector shadowpoj;

    private GameObject mycamobj;

    private GameObject camtarget;

    private float targetdistance;

    private int minSfxFrameSkip;

    private int maxSfxFrameSkip;

    private int curSfxIdx;

    private int prevSfxIdx;

    private int curFrameSkip;

    private int frameSkipCountDown;

    private int repeatedSfxCount;

    private AudioSource curLevelAudioSrc;

    public AudioClip audioClipUISelection;

    public AudioClip audioClipUIError;

    public AudioClip audioClipWaterSplash;

    public AudioClip audioClipWoodFire;

    public AudioClip audioClipExplod;

    public AudioClip audioClipPullBack;

    public AudioClip[] audioClipEfect;

    public AudioClip[] audioClipVoice;

    public AudioClip audioClipMachineGun;

    public AudioClip audioClipShotGun;

    public AudioClip audioClipWindChime;

    public AudioClip audioClipHoopFire;

    public AudioClip audioClipWaterStream;

    public AudioClip audioClipOK;

    public AudioClip audioClipFail;

    public AudioClip audioClipDisable;

    public AudioClip audioClipBoxOpen;

    public AudioClip audioClipBoxSpawn;

    public AudioClip audioClip321Go;

    private int highScore;

    private int highRank;

    public PlayerScoreRecord[] aiPlayerScoreRecords;

    private bool bScoreBoardEnabled;

    private Vector2 scrollPosition;

    public CTutorial tutorial;

    private string retName;

    private string retScore;

    public int printc;

    public virtual void setLevelDone(bool bDone)
    {
        bLevelDone = bDone;
    }

    public virtual bool hasLevelDone()
    {
        return bLevelDone;
    }

    public virtual void enableScoreBoard()
    {
        disableGUI();
        bScoreBoardEnabled = true;
    }

    public virtual void clearScoreBoard()
    {
        enableGUI();
        bScoreBoardEnabled = false;
    }

    public virtual bool hasScoreBoardEnabled()
    {
        return bScoreBoardEnabled;
    }

    public virtual void setPlayerHighScoreInAllLevel(int hscore, int playerId)
    {
        aiPlayerScoreRecords[playerId].setPlayerHighScore(hscore);
    }

    public virtual int getPlayerHighScoreInAllLevel(int playerId)
    {
        return aiPlayerScoreRecords[1].getPlayerHighScore();
    }

    public virtual void setPlayerHighScoreByLevelId(int highscore, int levelId, int playerId)
    {
        aiPlayerScoreRecords[playerId].setPlayerHighScoreInLevel(highscore, levelId);
    }

    public virtual int getPlayerHighScoreByLevelId(int levelId, int playerId)
    {
        return aiPlayerScoreRecords[playerId].getPlayerHighScoreInLevel(levelId);
    }

    public virtual void setLocalPlayerRank(int hrank)
    {
        aiPlayerScoreRecords[1].setPlayerRank(hrank);
    }

    public virtual int getLocalPlayerRank()
    {
        aiPlayerScoreRecords[1].getPlayerRank();
        return 0;
    }

    public virtual void setPlayerCurrentScoreByLevelId(int currentscore, int levelId, int playerId)
    {
        aiPlayerScoreRecords[playerId].setPlayerCurrentScoreInLevel(currentscore, levelId);
    }

    public virtual int getPlayerCurrentScoreByLevelId(int levelId, int playerId)
    {
        return aiPlayerScoreRecords[playerId].getPlayerCurrentScoreInLevel(levelId);
    }

    public virtual bool isGameOver()
    {
        return bIsGameOver;
    }

    public virtual void setGameOver(bool bGameOver)
    {
        bIsGameOver = bGameOver;
    }

    public virtual bool hasGameRunning()
    {
        return bGameRunning;
    }

    public virtual void setGameRunning(bool bRunning)
    {
        bGameRunning = bRunning;
    }

    public virtual void doEffects()
    {
        if (frameSkipCountDown == 0)
        {
            if ((bool)GetComponent<AudioSource>())
            {
                curSfxIdx = UnityEngine.Random.Range(0, audioClipEfect.Length);
                if (curSfxIdx == prevSfxIdx)
                {
                    repeatedSfxCount++;
                    curFrameSkip = minSfxFrameSkip + repeatedSfxCount * 500;
                }
                else
                {
                    playAudio(audioClipEfect[curSfxIdx]);
                    repeatedSfxCount = 0;
                    curFrameSkip = minSfxFrameSkip;
                }

                prevSfxIdx = curSfxIdx;
                curFrameSkip = Mathf.Clamp(curFrameSkip, minSfxFrameSkip, maxSfxFrameSkip);
                frameSkipCountDown = curFrameSkip;
            }
        }
        else
        {
            frameSkipCountDown--;
        }
    }

    public virtual void setCurrentLevelAudioSrc(AudioSource asrc)
    {
        curLevelAudioSrc = asrc;
    }

    public virtual AudioSource getCurrentLevelAudioSrc()
    {
        return curLevelAudioSrc;
    }

    public virtual void playAudioAtPoint(AudioClip audioclip, Vector3 pos)
    {
        curLevelAudioSrc.Stop();
        curLevelAudioSrc.clip = audioclip;
        curLevelAudioSrc.Play();
    }

    public virtual void playAudio(AudioClip audioclip)
    {
        GetComponent<AudioSource>().Stop();
        GetComponent<AudioSource>().clip = audioclip;
        GetComponent<AudioSource>().Play();
    }

    public virtual AudioSource getAudioSource()
    {
        return GetComponent<AudioSource>();
    }

    public virtual void enableAudionSource(bool bEnable)
    {
        GetComponent<AudioSource>().enabled = bEnable;
    }

    public virtual void setGameMode(int gamemode)
    {
        gameMode = gamemode;
    }

    public virtual int getGameMode()
    {
        return gameMode;
    }

    public virtual GameObject getLevelGround()
    {
        return ground;
    }

    public virtual GameObject getLevelLight()
    {
        return dlight;
    }

    public virtual GameObject getLevelSkyBox()
    {
        return gskybox;
    }

    public virtual GameObject getLevelBall(int playerId)
    {
        GameObject gameObject = null;
		
		switch (playerId)
		{
			case 1: return ball01;
			case 2: return ball02;
			case 3: return ball03;
			case 4: return ball04;
			case 5: return ball05;
			case 6: return ball06;
			default: return ball01;
			
		};
			
		
    }

    public virtual Projector getShadowProj(int playerId)
    {
        Projector projector = null;
		
		switch(playerId)
		{
			case 1: return projector01;
			case 2: return projector02;
			case 3: return projector03;
			case 4: return projector04;
			case 5: return projector05;
			case 6: return projector06;
			default: return projector01;
			
		}
		
    }

    public virtual GameObject getLevelCamera()
    {
        return mycamobj;
    }

    public virtual CameraScript getLevelCameraScript()
    {
        return (CameraScript)mycamobj.GetComponent(typeof(CameraScript));
    }

    public virtual void disableCurLevel()
    {
        shadowpoj.enabled = false;
        if ((bool)currentGameLevel)
        {
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
            generelLevelScript.deactivateLevel();
        }

        bcurLevelDisabled = 1;
    }

    public virtual void enableCurLevel()
    {
        shadowpoj.enabled = true;
        if ((bool)currentGameLevel)
        {
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
            generelLevelScript.activateLevel();
        }

        bcurLevelDisabled = 0;
    }

    public virtual int isCurLevelDisabled()
    {
        return bcurLevelDisabled;
    }

    public virtual void OnEnable()
    {
        currentGameLevel = GameObject.Find("level01");
    }

    public virtual void OnDisable()
    {
    }

    public virtual void Awake()
    {
        playerBallPrefab.SetActiveRecursively(state: false);
        gLevel01Prefab.SetActiveRecursively(state: false);
        gLevel02Prefab.SetActiveRecursively(state: false);
        gLevel03Prefab.SetActiveRecursively(state: false);
        gLevel04Prefab.SetActiveRecursively(state: false);
        gLevel05Prefab.SetActiveRecursively(state: false);
        int num = inAppInterface.isProductDPurchasedIntCs();
        int num2 = inAppInterface.isProductDPurchasedIntCs();
        int num3 = inAppInterface.isProductDPurchasedIntCs();
        int num4 = inAppInterface.isProductDPurchasedIntCs();
        if (inAppInterface.ISWiFiReachableCs() && (num == 0 || num2 == 0 || num3 == 0 || num4 == 0))
        {
            inAppInterface.initInAppManagerCs();
        }
    }

    public virtual void Start()
    {
        GetComponent<AudioSource>().ignoreListenerVolume = true;
        GetComponent<AudioSource>().volume = 1f;
        GameObject gameObject = GameObject.Find("playerId");
        shadowpoj = (Projector)GameObject.Find("shadowProjector").GetComponent(typeof(Projector));
        mycamobj = GameObject.Find("myCamera");
        dlight = GameObject.Find("Dirlight");
        GameObject gameObject2 = GameObject.Find("myArrow");
        gskybox = GameObject.Find("bg_box");
        if ((bool)gskybox)
        {
            gskybox.SetActiveRecursively(state: false);
        }

        if ((bool)gameObject)
        {
            gameObject.SetActiveRecursively(state: false);
        }

        for (int i = 0; i < aiPlayerScoreRecords.Length; i++)
        {
            aiPlayerScoreRecords[i].CreatePlayerScoreRecord();
        }

        tutorial.setGameWorld(this);
        showMenuMain();
    }

    public virtual void showCurrentPlayerScoreBoard()
    {
        if ((bool)currentGameLevel && (bool)currentGameLevel.transform)
        {
            Transform transform = currentGameLevel.transform.Find("hole_trigg");
            GoalCollision goalCollision = (GoalCollision)transform.GetComponent(typeof(GoalCollision));
            goalCollision.enableScoreBoard();
        }
    }

    public virtual void hideCurrentPlayerScoreBoard()
    {
        if ((bool)currentGameLevel && (bool)currentGameLevel.transform)
        {
            Transform transform = currentGameLevel.transform.Find("hole_trigg");
            GoalCollision goalCollision = (GoalCollision)transform.GetComponent(typeof(GoalCollision));
            goalCollision.clearScoreBoard();
        }
    }

    public virtual void disselectTrainerInventory()
    {
        currentGameEngine.disselectTrainerInventoryItem();
    }

    public virtual void updateCurrentPlayerInventory(int id)
    {
        switch (id)
        {
            case 0:
                currentGameEngine.incInventory(0);
                break;
            case 1:
                currentGameEngine.incInventory(1);
                break;
            case 2:
                currentGameEngine.incInventory(2);
                break;
            case 3:
                currentGameEngine.incInventory(3);
                break;
            case 4:
                currentGameEngine.incInventory(4);
                break;
            case 5:
                currentGameEngine.incInventory(5);
                break;
        }
    }

    public virtual void updatePlayerInventoryWithId(int playerid, int inventoryid)
    {
        rotateAroundCam gameEngine = getGameEngine(playerid);
        switch (inventoryid)
        {
            case 0:
                gameEngine.incInventory(0);
                break;
            case 1:
                gameEngine.incInventory(1);
                break;
            case 2:
                gameEngine.incInventory(2);
                break;
            case 3:
                gameEngine.incInventory(3);
                break;
        }
    }

    public virtual void getBallShadowProjector()
    {
    }

    public virtual void setCurrentGameLevel(GameObject level, int id)
    {
        currentGameLevel = level;
        ground = currentGameLevel;
        playerBallPrefab.SetActiveRecursively(state: true);
        ball01 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball01.name = "ball01";
        ball02 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball02.name = "ball02";
        ball03 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball03.name = "ball03";
        ball04 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball04.name = "ball04";
        ball05 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball05.name = "ball05";
        ball06 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)playerBallPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        ball06.name = "ball06";
        playerBallPrefab.SetActiveRecursively(state: false);
        enableCurLevel();
        if ((bool)gskybox)
        {
            gskybox.SetActiveRecursively(state: true);
        }

        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        generelLevelScript.setLevelSkyBox(gskybox);
        generelLevelScript.initLevel(id);
        gLevelBoundMax = currentGameLevel.transform.Find("boder").GetComponent<Collider>().bounds.max;
        gLevelBoundMin = currentGameLevel.transform.Find("boder").GetComponent<Collider>().bounds.min;
    }

    public virtual void loadLevel(int levelId)
    {
        GoalCapCollision goalCapCollision = null;
        hideCurrentPlayerScoreBoard();
        GameObject gameObject = GameObject.Find("GoalText");
        GenerelLevelScript generelLevelScript = null;
        gLevel01Prefab.SetActiveRecursively(state: false);
        gLevel02Prefab.SetActiveRecursively(state: false);
        gLevel03Prefab.SetActiveRecursively(state: false);
        gLevel04Prefab.SetActiveRecursively(state: false);
        gLevel05Prefab.SetActiveRecursively(state: false);
        switch (levelId)
        {
            case 1:
                {
                    gLevel01Prefab.SetActiveRecursively(state: true);
                    gLevel01 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gLevel01Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
                    setCurrentGameLevel(gLevel01, levelId);
                    gLevel01Prefab.SetActiveRecursively(state: false);
                    gskybox.transform.position = gLevel01.transform.position;
                    int num9 = 3;
                    Vector3 position5 = gskybox.transform.position;
                    float num10 = (position5.y = num9);
                    Vector3 vector10 = (gskybox.transform.position = position5);
                    break;
                }
            case 2:
                {
                    gLevel02Prefab.SetActiveRecursively(state: true);
                    gLevel02 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gLevel02Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
                    setCurrentGameLevel(gLevel02, levelId);
                    gLevel02Prefab.SetActiveRecursively(state: false);
                    gskybox.active = true;
                    gskybox.transform.position = gLevel02.transform.position;
                    int num7 = 3;
                    Vector3 position4 = gskybox.transform.position;
                    float num8 = (position4.y = num7);
                    Vector3 vector8 = (gskybox.transform.position = position4);
                    break;
                }
            case 3:
                {
                    gLevel03Prefab.SetActiveRecursively(state: true);
                    gLevel03 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gLevel03Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
                    setCurrentGameLevel(gLevel03, levelId);
                    gLevel03Prefab.SetActiveRecursively(state: false);
                    gskybox.active = true;
                    gskybox.transform.position = gLevel03.transform.position;
                    int num5 = 3;
                    Vector3 position3 = gskybox.transform.position;
                    float num6 = (position3.y = num5);
                    Vector3 vector6 = (gskybox.transform.position = position3);
                    break;
                }
            case 4:
                {
                    gLevel04Prefab.SetActiveRecursively(state: true);
                    gLevel04 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gLevel04Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
                    setCurrentGameLevel(gLevel04, levelId);
                    gLevel04Prefab.SetActiveRecursively(state: false);
                    gskybox.active = true;
                    gskybox.transform.position = gLevel04.transform.position;
                    int num3 = 3;
                    Vector3 position2 = gskybox.transform.position;
                    float num4 = (position2.y = num3);
                    Vector3 vector4 = (gskybox.transform.position = position2);
                    break;
                }
            case 5:
                {
                    gLevel05Prefab.SetActiveRecursively(state: true);
                    gLevel05 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gLevel05Prefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
                    setCurrentGameLevel(gLevel05, levelId);
                    gLevel05Prefab.SetActiveRecursively(state: false);
                    gskybox.active = true;
                    gskybox.transform.position = gLevel05.transform.position;
                    int num = 3;
                    Vector3 position = gskybox.transform.position;
                    float num2 = (position.y = num);
                    Vector3 vector2 = (gskybox.transform.position = position);
                    break;
                }
        }

        dlight.transform.position = new Vector3(100f, 10f, 100f);
        dlight.transform.forward = -new Vector3(35f, 10f, 35f);
        setLevelDone(bDone: false);
    }

    public virtual GameObject GetCurrentLevel()
    {
        return currentGameLevel;
    }

    public virtual GenerelLevelScript GetCurrentLevelScript()
    {
        GenerelLevelScript result = null;
        if ((bool)currentGameLevel)
        {
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentGameLevel.GetComponent(typeof(GenerelLevelScript));
            if ((bool)generelLevelScript)
            {
                result = generelLevelScript;
            }
        }

        return result;
    }

    public virtual void showMenuMultiplayer()
    {
        setGameRunning(bRunning: false);
        if ((bool)menuMultiplayer)
        {
            menuMultiplayer.showMenu();
        }

        hideMenuMain();
        hideMenuInGame();
        hideMenuLevelSelect();
        hideMenuCredit();
    }

    public virtual void hideMenuMultiplayer()
    {
        if ((bool)menuMultiplayer)
        {
            menuMultiplayer.hideMenu();
        }
    }

    public virtual void enableGUI()
    {
        if ((bool)engine1)
        {
            engine1.enableGuiInstruction(benabled: true);
        }

        if ((bool)engine2)
        {
            engine2.enableGuiInstruction(benabled: true);
        }

        if ((bool)engine3)
        {
            engine3.enableGuiInstruction(benabled: true);
        }

        if ((bool)engine4)
        {
            engine4.enableGuiInstruction(benabled: true);
        }

        if ((bool)engine5)
        {
            engine5.enableGuiInstruction(benabled: true);
        }

        if ((bool)engine6)
        {
            engine6.enableGuiInstruction(benabled: true);
        }
    }

    public virtual void disableGUI()
    {
        if ((bool)engine1)
        {
            engine1.enableGuiInstruction(benabled: false);
        }

        if ((bool)engine2)
        {
            engine2.enableGuiInstruction(benabled: false);
        }

        if ((bool)engine3)
        {
            engine3.enableGuiInstruction(benabled: false);
        }

        if ((bool)engine4)
        {
            engine4.enableGuiInstruction(benabled: false);
        }

        if ((bool)engine5)
        {
            engine5.enableGuiInstruction(benabled: false);
        }

        if ((bool)engine6)
        {
            engine6.enableGuiInstruction(benabled: false);
        }
    }

    public virtual void showMenuInGame()
    {
        disableGUI();
        showingInGameMenu = 1;
    }

    public virtual void hideMenuInGame()
    {
        enableGUI();
        showingInGameMenu = 0;
    }

    public virtual int isShowingInGameMenu()
    {
        return showingInGameMenu;
    }

    public virtual void showMenuCredit()
    {
        if ((bool)menuCredit)
        {
            disableAllGameEngine();
            menuCredit.showPresentation();
        }

        hideMenuMain();
        hideMenuInGame();
        hideMenuMultiplayer();
        hideMenuLevelSelect();
    }

    public virtual void hideMenuCredit()
    {
        if ((bool)menuCredit)
        {
            menuCredit.hidePresention();
        }
    }

    public virtual void showMenuLevelSelect()
    {
        setGameRunning(bRunning: false);
        if ((bool)menuLevelSel)
        {
            disableAllGameEngine();
            menuLevelSel.showMenu();
        }

        hideMenuMain();
        hideMenuInGame();
        hideMenuMultiplayer();
        hideMenuCredit();
    }

    public virtual void hideMenuLevelSelect()
    {
        if ((bool)menuLevelSel)
        {
            menuLevelSel.hideMenu();
        }
    }

    public virtual void showMenuMain()
    {
        setGameRunning(bRunning: false);
        if ((bool)currentSelectedMenu)
        {
        }

        if ((bool)menuMain)
        {
            disableAllGameEngine();
            menuMain.showMenu();
        }

        hideMenuLevelSelect();
        hideMenuInGame();
        hideMenuMultiplayer();
        hideMenuCredit();
    }

    public virtual void hideMenuMain()
    {
        if ((bool)menuMain)
        {
            mnuMain mnuMain2 = menuMain;
            mnuMain2.hideMenu();
        }
    }

    public virtual void showMenuScore()
    {
        setGameRunning(bRunning: false);
    }

    public virtual void showInGameLevelSelectionMenu()
    {
        currentGameEngine.showInGameLevelSelectionMenu();
    }

    public virtual Texture2D getPlayerRankIcon(int rankId)
    {
        return texPlayerRankIcons[rankId];
    }

    public virtual void setPlayerCrateScoreWithId(int playerId, float val)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.crateScoreData = (int)((float)gameEngine.crateScoreData + val);
        }
    }

    public virtual string getPlayerCrateScore(int id)
    {
        switch (id)
        {
            case 1:
                if ((bool)engine1)
                {
                    retName = " " + (object)engine1.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 2:
                if ((bool)engine2)
                {
                    retName = " " + (object)engine2.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 3:
                if ((bool)engine3)
                {
                    retName = " " + (object)engine3.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 4:
                if ((bool)engine4)
                {
                    retName = " " + (object)engine4.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 5:
                if ((bool)engine5)
                {
                    retName = " " + (object)engine5.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 6:
                if ((bool)engine6)
                {
                    retName = " " + (object)engine6.crateScoreData;
                }
                else
                {
                    retName = " ";
                }

                break;
        }

        return retName;
    }

    public virtual string getPlayerName(int id)
    {
        switch (id)
        {
            case 1:
                retName = playerName1;
                break;
            case 2:
                retName = playerName2;
                break;
            case 3:
                retName = playerName3;
                break;
            case 4:
                retName = playerName4;
                break;
            case 5:
                retName = playerName5;
                break;
            case 6:
                retName = playerName6;
                break;
        }

        return retName;
    }

    public virtual string getPlayerScore(int id)
    {
        switch (id)
        {
            case 1:
                if ((bool)engine1)
                {
                    retName = " " + (object)engine1.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 2:
                if ((bool)engine2)
                {
                    retName = " " + (object)engine2.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 3:
                if ((bool)engine3)
                {
                    retName = " " + (object)engine3.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 4:
                if ((bool)engine4)
                {
                    retName = " " + (object)engine4.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 5:
                if ((bool)engine5)
                {
                    retName = " " + (object)engine5.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 6:
                if ((bool)engine6)
                {
                    retName = " " + (object)engine6.scoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
        }

        return retName;
    }

    public virtual string getPlayerRingScore(int id)
    {
        switch (id)
        {
            case 1:
                if ((bool)engine1)
                {
                    retName = " " + (object)engine1.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 2:
                if ((bool)engine2)
                {
                    retName = " " + (object)engine2.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 3:
                if ((bool)engine3)
                {
                    retName = " " + (object)engine3.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 4:
                if ((bool)engine4)
                {
                    retName = " " + (object)engine4.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 5:
                if ((bool)engine5)
                {
                    retName = " " + (object)engine5.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
            case 6:
                if ((bool)engine6)
                {
                    retName = " " + (object)engine6.ringscoredata;
                }
                else
                {
                    retName = " ";
                }

                break;
        }

        return retName;
    }

    public virtual int getPlayerRingScoreInt(int id)
    {
        int result = 0;
        switch (id)
        {
            case 1:
                result = (engine1 ? engine1.ringscoredata : 0);
                break;
            case 2:
                result = (engine2 ? engine2.ringscoredata : 0);
                break;
            case 3:
                result = (engine3 ? engine3.ringscoredata : 0);
                break;
            case 4:
                result = (engine4 ? engine4.ringscoredata : 0);
                break;
            case 5:
                result = (engine5 ? engine5.ringscoredata : 0);
                break;
            case 6:
                result = (engine6 ? engine6.ringscoredata : 0);
                break;
        }

        return result;
    }

    public virtual int getPlayerScoreInt(int id)
    {
        int result = 0;
        switch (id)
        {
            case 1:
                result = (engine1 ? engine1.scoredata : 0);
                break;
            case 2:
                result = (engine2 ? engine2.scoredata : 0);
                break;
            case 3:
                result = (engine3 ? engine3.scoredata : 0);
                break;
            case 4:
                result = (engine4 ? engine4.scoredata : 0);
                break;
            case 5:
                result = (engine5 ? engine5.scoredata : 0);
                break;
            case 6:
                result = (engine6 ? engine6.scoredata : 0);
                break;
        }

        return result;
    }

    public virtual void setPlayerWinnerWithId(int id, bool bwinner)
    {
        rotateAroundCam gameEngine = getGameEngine(id);
        if ((bool)gameEngine)
        {
            gameEngine.setPlayerWinner(bwinner);
        }
    }

    public virtual bool isPlayerWinner(int id)
    {
        bool flag = false;
        rotateAroundCam gameEngine = getGameEngine(id);
        return gameEngine.isWinner();
    }

    public virtual void DestroyAllEngines()
    {
        if ((bool)player1)
        {
            UnityEngine.Object.Destroy(player1.gameObject);
            if ((bool)ball01)
            {
                UnityEngine.Object.Destroy(ball01);
            }
        }

        if ((bool)player2)
        {
            UnityEngine.Object.Destroy(player2.gameObject);
            if ((bool)ball02)
            {
                UnityEngine.Object.Destroy(ball02);
            }
        }

        if ((bool)player3)
        {
            UnityEngine.Object.Destroy(player3.gameObject);
            if ((bool)ball03)
            {
                UnityEngine.Object.Destroy(ball03);
            }
        }

        if ((bool)player4)
        {
            UnityEngine.Object.Destroy(player4.gameObject);
            if ((bool)ball04)
            {
                UnityEngine.Object.Destroy(ball04);
            }
        }

        if ((bool)player5)
        {
            UnityEngine.Object.Destroy(player5.gameObject);
            if ((bool)ball05)
            {
                UnityEngine.Object.Destroy(ball05);
            }
        }

        if ((bool)player6)
        {
            UnityEngine.Object.Destroy(player6.gameObject);
            if ((bool)ball06)
            {
                UnityEngine.Object.Destroy(ball06);
            }
        }
    }

    public virtual void DestroyLevel()
    {
        DestroyAllEngines();
        if ((bool)currentGameLevel)
        {
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentGameLevel.GetComponent(typeof(GenerelLevelScript));
            if ((bool)generelLevelScript)
            {
                generelLevelScript.DestroyIndicators();
                generelLevelScript.DestroyShadowProjectors();
                generelLevelScript.DestroyBoxes();
            }
        }

        MonoBehaviour.print("DestroyLevel1");
        MonoBehaviour.print("DestroyLevel2");
        MonoBehaviour.print("DestroyLevel3");
        MonoBehaviour.print("DestroyLevel4");
        MonoBehaviour.print("DestroyLevel5");
        MonoBehaviour.print("DestroyLevel6");
        MonoBehaviour.print("DestroyLevel7");
        UnityEngine.Object.Destroy(currentGameLevel);
    }

    public virtual void disableAllGameEngine()
    {
        if ((bool)player1)
        {
            engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine1)
            {
                engine1.enabled = false;
            }
        }

        if ((bool)player2)
        {
            engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine2)
            {
                engine2.enabled = false;
            }
        }

        if ((bool)player3)
        {
            engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine3)
            {
                engine3.enabled = false;
            }
        }

        if ((bool)player4)
        {
            engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine4)
            {
                engine4.enabled = false;
            }
        }

        if ((bool)player5)
        {
            engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine5)
            {
                engine5.enabled = false;
            }
        }

        if ((bool)player6)
        {
            engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));
            if ((bool)engine6)
            {
                engine6.enabled = false;
            }
        }
    }

    public virtual void disableAiGameEngines()
    {
        for (int i = playerCount + 1; i <= 6; i++)
        {
            switch (i)
            {
                case 1:
                    engine1.enabled = false;
                    break;
                case 2:
                    engine2.enabled = false;
                    break;
                case 3:
                    engine3.enabled = false;
                    break;
                case 4:
                    engine4.enabled = false;
                    break;
                case 5:
                    engine5.enabled = false;
                    break;
                case 6:
                    engine6.enabled = false;
                    break;
            }
        }
    }

    public virtual void addPlayerName(string playerName)
    {
        if (playerCount < 6)
        {
            switch (playerCount + 1)
            {
                case 1:
                    playerName1 = playerName;
                    break;
                case 2:
                    playerName2 = playerName;
                    break;
                case 3:
                    playerName3 = playerName;
                    break;
                case 4:
                    playerName4 = playerName;
                    break;
                case 5:
                    playerName5 = playerName;
                    break;
                case 6:
                    playerName6 = playerName;
                    break;
            }

            playerCount++;
        }
    }

    public virtual void updatePlayerProfileWithId(int playerId)
    {
        getGameEngine(playerId).updatePlayerProfile();
    }

    public virtual void resetPlayerAi(int playerId)
    {
        GameObject gameObject = currentGameLevel;
        MonoBehaviour.print("setup player");
        GameObject levelBall = getLevelBall(playerId);
        AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));
        aiNPC.deactivate();
    }

    public virtual void setupPlayerAi(int playerId)
    {
        GameObject gameObject = currentGameLevel;
        GameObject levelBall = getLevelBall(playerId);
        AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));
        aiNPC.initAi();
    }

    public virtual void setupPlayerPosition(int playerId)
    {
        GameObject gameObject = currentGameLevel;
        GameObject levelBall = getLevelBall(playerId);
        AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));
        aiNPC.setPlayerID(playerId);
        aiNPC.initPlayer();
        aiNPC.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
        aiNPC.enabled = true;
        projector.gameObject.active = true;
        shadowProjector shadowProjector2 = (shadowProjector)UnityEngine.Object.Instantiate((UnityEngine.Object)projector, new Vector3(0f, 0f, 0f), Quaternion.identity);
        shadowProjector2.setTerget(levelBall.transform);
        projector.gameObject.active = false;
        shadowProjector2.gameObject.transform.parent = currentGameLevel.transform;
        switch (playerId)
        {
            case 1:
                levelBall.GetComponent<Renderer>().material.color = Color.white;
                projector01 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector01.enabled = true;
                aiNPC.setShadowProjector(projector01);
                break;
            case 2:
                levelBall.GetComponent<Renderer>().material.color = Color.red;
                projector02 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector02.enabled = true;
                aiNPC.setShadowProjector(projector02);
                break;
            case 3:
                levelBall.GetComponent<Renderer>().material.color = Color.green;
                projector03 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector03.enabled = true;
                aiNPC.setShadowProjector(projector03);
                break;
            case 4:
                levelBall.GetComponent<Renderer>().material.color = Color.blue;
                projector04 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector04.enabled = true;
                aiNPC.setShadowProjector(projector04);
                break;
            case 5:
                levelBall.GetComponent<Renderer>().material.color = Color.yellow;
                projector05 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector05.enabled = true;
                aiNPC.setShadowProjector(projector05);
                break;
            case 6:
                levelBall.GetComponent<Renderer>().material.color = Color.magenta * 0.5f;
                projector06 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));
                projector06.enabled = true;
                aiNPC.setShadowProjector(projector06);
                break;
        }
    }

    public virtual int getPlayerCount()
    {
        return playerCount;
    }

    public virtual void setPlayerCount(int count)
    {
        playerCount = count;
    }

    public virtual rotateAroundCam getGameEngine(int playerId)
    {
        rotateAroundCam retval = null;
        switch (playerId)
        {
            case 1: retval = engine1; break;
            case 2: retval = engine2; break;
            case 3: retval = engine3; break;
            case 4: retval = engine4; break;
            case 5: retval = engine5; break;
            case 6: retval = engine6; break;
            default: retval = engine1; break;
        }

        return retval;
    }

    public virtual rotateAroundCam getCurrentGameEngine()
    {
        return currentGameEngine;
    }

    public virtual int createGameEngine()
    {
        int result = 0;
        GameEngine.gameObject.active = true;
        disableAllGameEngine();
        for (int i = 1; i <= playerCount; i++)
        {
            switch (i)
            {
                case 1:
                    player1 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(5f, 0f, 3f), Quaternion.identity);
                    player1.glevelLoaded = 1;
                    player1.doneWithMenu = 0f;
                    engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));
                    engine1.playerID = 1;
                    engine1.playerName = playerName1;
                    engine1.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine1.initEngine();
                    engine1.enabled = true;
                    setCurrentGameEngine(engine1);
                    result = 1;
                    break;
                case 2:
                    player2 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(3f, 0f, 5f), Quaternion.identity);
                    player2.glevelLoaded = 1;
                    player2.doneWithMenu = 0f;
                    engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));
                    engine2.playerID = 2;
                    engine2.playerName = playerName2;
                    engine2.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine2.initEngine();
                    engine2.enabled = true;
                    setCurrentGameEngine(engine2);
                    result = 2;
                    break;
                case 3:
                    player3 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 5f), Quaternion.identity);
                    player3.glevelLoaded = 1;
                    player3.doneWithMenu = 0f;
                    engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));
                    engine3.playerID = 3;
                    engine3.playerName = playerName3;
                    engine3.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine3.initEngine();
                    engine3.enabled = true;
                    setCurrentGameEngine(engine3);
                    result = 3;
                    break;
                case 4:
                    player4 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(3f, 1f, 0f), Quaternion.identity);
                    player4.glevelLoaded = 1;
                    player4.doneWithMenu = 0f;
                    engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));
                    engine4.playerID = 4;
                    engine4.playerName = playerName4;
                    engine4.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine4.initEngine();
                    engine4.enabled = true;
                    setCurrentGameEngine(engine4);
                    result = 4;
                    break;
                case 5:
                    player5 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 0f), Quaternion.identity);
                    player5.glevelLoaded = 1;
                    player5.doneWithMenu = 0f;
                    engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));
                    engine5.playerID = 5;
                    engine5.playerName = playerName5;
                    engine5.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine5.initEngine();
                    engine5.enabled = true;
                    setCurrentGameEngine(engine5);
                    result = 5;
                    break;
                case 6:
                    player6 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 4f), Quaternion.identity);
                    player6.glevelLoaded = 1;
                    player6.doneWithMenu = 0f;
                    engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));
                    engine6.playerID = 6;
                    engine6.playerName = playerName6;
                    engine6.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine6.initEngine();
                    engine6.enabled = true;
                    setCurrentGameEngine(engine6);
                    result = 6;
                    break;
            }

            setupPlayerPosition(i);
            currentGameEngine.setCountDown(10f);
            countDown = currentGameEngine.getCountDown();
        }

        if (gameMode == CGameMode.GAME_MODE_SIGLEPLAYER)
        {
            createAIGameEngine();
            roundRobinCount = playerCount + 1;
            setCurrentGameEngineById(roundRobinCount);
        }

        currentGameEngine.enabled = true;
        GameEngine.gameObject.active = false;
        return result;
    }

    public virtual int createAIGameEngine()
    {
        int result = 0;
        for (int i = playerCount + 1; i <= 6; i++)
        {
            setupPlayerAi(i);
        }

        for (int i = playerCount + 1; i <= 6; i++)
        {
            setupPlayerPosition(i);
            switch (i)
            {
                case 1:
                    player1 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(5f, 0f, 3f), Quaternion.identity);
                    player1.glevelLoaded = 1;
                    player1.doneWithMenu = 0f;
                    engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));
                    engine1.playerID = 1;
                    engine1.playerName = playerName1;
                    engine1.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine1.initEngine();
                    engine1.enabled = true;
                    setCurrentGameEngine(engine1);
                    result = 1;
                    break;
                case 2:
                    player2 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(3f, 0f, 5f), Quaternion.identity);
                    player2.glevelLoaded = 1;
                    player2.doneWithMenu = 0f;
                    engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));
                    engine2.playerID = 2;
                    engine2.playerName = playerName2;
                    engine2.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine2.initEngine();
                    engine2.enabled = true;
                    setCurrentGameEngine(engine2);
                    result = 2;
                    break;
                case 3:
                    player3 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 5f), Quaternion.identity);
                    player3.glevelLoaded = 1;
                    player3.doneWithMenu = 0f;
                    engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));
                    engine3.playerID = 3;
                    engine3.playerName = playerName3;
                    engine3.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine3.initEngine();
                    engine3.enabled = true;
                    setCurrentGameEngine(engine3);
                    result = 3;
                    break;
                case 4:
                    player4 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(3f, 1f, 0f), Quaternion.identity);
                    player4.glevelLoaded = 1;
                    player4.doneWithMenu = 0f;
                    engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));
                    engine4.playerID = 4;
                    engine4.playerName = playerName4;
                    engine4.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine4.initEngine();
                    engine4.enabled = true;
                    setCurrentGameEngine(engine4);
                    result = 4;
                    break;
                case 5:
                    player5 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 0f), Quaternion.identity);
                    player5.glevelLoaded = 1;
                    player5.doneWithMenu = 0f;
                    engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));
                    engine5.playerID = 5;
                    engine5.playerName = playerName5;
                    engine5.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine5.initEngine();
                    engine5.enabled = true;
                    setCurrentGameEngine(engine5);
                    result = 5;
                    break;
                case 6:
                    player6 = (rotateAroundCam)UnityEngine.Object.Instantiate((UnityEngine.Object)GameEngine, new Vector3(0f, 1f, 4f), Quaternion.identity);
                    player6.glevelLoaded = 1;
                    player6.doneWithMenu = 0f;
                    engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));
                    engine6.playerID = 6;
                    engine6.playerName = playerName6;
                    engine6.setLevelBounds(gLevelBoundMax, gLevelBoundMin);
                    engine6.initEngine();
                    engine6.enabled = true;
                    setCurrentGameEngine(engine6);
                    result = 6;
                    break;
            }

            currentGameEngine.setCountDown(2f);
            countDown = currentGameEngine.getCountDown();
        }

        return result;
    }

    public virtual void doRoundRobin()
    {
        if (gameMode != CGameMode.GAME_MODE_SIGLEPLAYER)
        {
            disableAllGameEngine();
        }
        else
        {
            disableAiGameEngines();
        }

        switch (roundRobinCount)
        {
            case 1:
                if ((bool)engine1)
                {
                    setCurrentGameEngine(engine1);
                    engine1.enabled = true;
                }

                break;
            case 2:
                if ((bool)engine2)
                {
                    setCurrentGameEngine(engine2);
                    engine2.enabled = true;
                }

                break;
            case 3:
                if ((bool)engine3)
                {
                    setCurrentGameEngine(engine3);
                    engine3.enabled = true;
                }

                break;
            case 4:
                if ((bool)engine4)
                {
                    setCurrentGameEngine(engine4);
                    engine4.enabled = true;
                }

                break;
            case 5:
                if ((bool)engine5)
                {
                    setCurrentGameEngine(engine5);
                    engine5.enabled = true;
                }

                break;
            case 6:
                if ((bool)engine6)
                {
                    setCurrentGameEngine(engine6);
                    engine6.enabled = true;
                }

                break;
        }

        currentGameEngine.resetPlayerTurn();
        currentGameEngine.enabled = true;
        roundRobinCount++;
        if (gameMode != CGameMode.GAME_MODE_SIGLEPLAYER)
        {
            if (roundRobinCount > 6)
            {
                roundRobinCount = 0;
            }
        }
        else if (roundRobinCount > 6)
        {
            roundRobinCount = playerCount + 1;
        }
    }

    public virtual void setCurrentGameEngineById(int id)
    {
        switch (id)
        {
            case 1:
                setCurrentGameEngine(engine1);
                break;
            case 2:
                setCurrentGameEngine(engine2);
                break;
            case 3:
                setCurrentGameEngine(engine3);
                break;
            case 4:
                setCurrentGameEngine(engine4);
                break;
            case 5:
                setCurrentGameEngine(engine5);
                break;
            case 6:
                setCurrentGameEngine(engine6);
                break;
        }
    }

    public virtual void setCurrentGameEngine(rotateAroundCam engine)
    {
        currentGameEngine = engine;
    }

    public virtual void setPlayerScoreWithId(int playerId, float val)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.scoredata = (int)((float)gameEngine.scoredata + val);
            if (gameEngine.scoredata < 0)
            {
                gameEngine.scoredata = 0;
            }
        }
    }

    public virtual void setPlayerRingScoreWithId(int playerId, float val)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.ringscoredata = (int)((float)gameEngine.ringscoredata + val);
        }
    }

    public virtual int getPlayerScoreWithId(int playerId)
    {
        int result = 0;
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            result = gameEngine.scoredata;
        }

        return result;
    }

    public virtual int getPlayerRingScoreWithId(int playerId)
    {
        int result = 0;
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            result = gameEngine.ringscoredata;
        }

        return result;
    }

    public virtual void setPlayerScore(float val)
    {
        if ((bool)currentGameEngine)
        {
            currentGameEngine.scoredata = (int)((float)currentGameEngine.scoredata + val);
        }
    }

    public virtual void setPlayerInstructionIdWithPlayerId(int playerId)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.setGuiInstruction();
        }
    }

    public virtual void setPlayerInstructionIdWithPlayerId(int playerId, int id)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.setGuiInstructionWithId(id);
        }
    }

    public virtual void setPlayerInstructionIdOnlyWithPlayerId(int playerId, int id)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.setInstructionIdOnly(id);
        }
    }

    public virtual void enablePlayerInstruction(int playerId, bool benabled)
    {
        rotateAroundCam gameEngine = getGameEngine(playerId);
        if ((bool)gameEngine)
        {
            gameEngine.enableGuiInstruction(benabled);
        }
    }

    public virtual int resetLevel()
    {
        int result = 0;
        for (int i = 1; i <= playerCount; i++)
        {
            switch (i)
            {
                case 1:
                    if ((bool)engine1)
                    {
                        engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));
                        engine1.playerID = 1;
                        engine1.playerName = playerName1;
                        engine1.initEngine();
                        result = 1;
                    }

                    break;
                case 2:
                    if ((bool)engine2)
                    {
                        engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));
                        engine2.playerID = 2;
                        engine2.playerName = playerName2;
                        engine2.initEngine();
                        result = 2;
                    }

                    break;
                case 3:
                    if ((bool)engine3)
                    {
                        engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));
                        engine3.playerID = 3;
                        engine3.playerName = playerName3;
                        engine3.initEngine();
                        result = 3;
                    }

                    break;
                case 4:
                    if ((bool)engine4)
                    {
                        engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));
                        engine4.playerID = 4;
                        engine4.playerName = playerName4;
                        engine4.initEngine();
                        result = 4;
                    }

                    break;
                case 5:
                    if ((bool)engine5)
                    {
                        engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));
                        engine5.playerID = 5;
                        engine5.playerName = playerName5;
                        engine5.initEngine();
                        result = 5;
                    }

                    break;
                case 6:
                    if ((bool)engine6)
                    {
                        engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));
                        engine6.playerID = 6;
                        engine6.playerName = playerName6;
                        engine6.initEngine();
                        result = 6;
                    }

                    break;
            }
        }

        createAIGameEngine();
        disableAllGameEngine();
        roundRobinCount = playerCount + 1;
        setCurrentGameEngineById(roundRobinCount);
        currentGameEngine.enabled = true;
        return result;
    }

    public virtual void changePlayerTurn()
    {
        doRoundRobin();
    }

    public virtual void Update()
    {
        if (bGameRunning)
        {
            doEffects();
        }
    }

    public virtual void Main()
    {
    }

    public GameWorld()
    {
        gameMode = CGameMode.GAME_MODE_SIGLEPLAYER;
        playerName1 = "Local Player ";
        playerName2 = "Robo Ball    ";
        playerName3 = "Crusher      ";
        playerName4 = "Rolly Molly  ";
        playerName5 = "Golf King    ";
        playerName6 = "Death Bringer";
        bcurLevelDisabled = 1;
        targetdistance = 4f;
        minSfxFrameSkip = 1000;
        maxSfxFrameSkip = 3000;
        prevSfxIdx = 255;
        curFrameSkip = minSfxFrameSkip;
        frameSkipCountDown = curFrameSkip;
        highRank = 1;
        scrollPosition = Vector2.zero;
        retName = " ";
        retScore = " ";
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
