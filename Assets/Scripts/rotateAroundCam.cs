#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
using System.Collections;
//using Boo.Lang.Runtime;
using UnityEngine;
//using UnityScript.Lang;

[Serializable]
public class rotateAroundCam : MonoBehaviour
{
    public CEnergyLevel energyBar;

    public GameObject arrowPrefab;

    public GameObject idPrefab;

    public Texture2D texUserMessage;

    private Rect posUserMessage;

    public GUIStyle uiStyleUserMessage;

    private Rect posLevelSelectionMenuItemPlayAgain;

    private Rect posLevelSelectionMenuItemGotoMain;

    private Rect posLevelSelectionMenuItemGotoLevelSelect;

    public Texture2D texLevelSelectionMenuItemPlayAgain;

    public GUIStyle uiStyleLevelSelectionMenuItemPlayAgain;

    public Texture2D texLevelSelectionMenuItemGotoMain;

    public GUIStyle uiStyleLevelSelectionMenuItemGotoMain;

    public Texture2D texLevelSelectionMenuItemGotoLevelSelect;

    public GUIStyle uiStyleLevelSelectionMenuItemGotoLevelSelect;

    public Texture2D texEnergyBarScroll;

    private Rect posEnergyBarScorll;

    public Texture2D texEnergyBarDefault;

    private Rect posEnergyBar;

    public Texture2D texEnentoryBg;

    private Rect posEnventoryBg;

    public Texture2D texEnentoryItem1;

    public Texture2D texEnentoryItem2;

    public Texture2D texEnentoryItem3;

    public Texture2D texEnentoryItem4;

    public Texture2D texEnentoryItem5;

    public Texture2D texEnentoryItem6;

    private Rect posEnventoryItem1;

    private Rect posEnventoryItem2;

    private Rect posEnventoryItem3;

    private Rect posEnventoryItem4;

    private Rect posEnventoryItem5;

    private Rect posEnventoryItem6;

    public Texture2D texPlayerIcon;

    private Rect posPlayerIcon;

    public GUIStyle uiStylePlayerIcon;

    public Texture2D texInGameMenuIcon;

    private Rect posInGameMenuIcon;

    public GUIStyle uiStyleInGameMenuIcon;

    public GUIStyle uiStyleText;

    public GUIStyle uiStyleEnergyBarDefault;

    public GUIStyle uiStyleEnergyBarScroll;

    public GUIStyle uiStyleEnventoryBg;

    public GUIStyle uiStyleEnventoryItem;

    public GUIStyle guiStyleScoreStatisticDesc;

    public GUIStyle guiStyleScoreStatistic;

    public GUIStyle guiStyleScoreList;

    public int ringscoredata;

    public int scoredata;

    public int crateScoreData;

    public Texture2D lightmaptex;

    private float scoreFlipInterval;

    private float scoreFlipTimeOut;

    private bool bIsWinner;

    private int gfirstLoad;

    public int glevelLoaded;

    private int gbMainMenu;

    public float doneWithMenu;

    private int scrollPos;

    public float countDown;

    private float speed;

    private Matrix4x4 originalProjection;

    private Vector3 offset;

    private int thetaX;

    private int thetaY;

    private Vector3 camOffset;

    private Vector3 touchPointInScreen;

    private Vector3 touchRay;

    private bool touchMoved;

    private bool touchBegan;

    private bool touchEnded;

    private float ballTouchMinX;

    private float ballTouchMaxX;

    private float ballTouchMinY;

    private float ballTouchMaxY;

    private float cx;

    private float cy;

    private float ballTouchWidth;

    private float ballTouchHeight;

    private Rect ballTouchRect;

    private int bBallTouchRecorded;

    private float power;

    private float maxpower;

    private float powerRatio;

    private int intBallInBound;

    private Vector3 vecBoundMax;

    private Vector3 vecBoundMin;

    private GameObject arrow;

    private GameObject ground;

    private GenerelLevelScript groundScript;

    private GameObject ball;

    private GameObject idText;

    private TextMesh tm;

    private Projector shadowpoj;

    private LineRenderer lineShootDirIndicator;

    private float lineLength;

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

    public GUIStyle uiStyleRankIcon;

    public CameraScript mycamscript;

    private GameObject mycamobj;

    private GameObject camtarget;

    private float xSpeed;

    private float ySpeed;

    private int yMinLimit;

    private int yMaxLimit;

    private int xMinLimit;

    private int xMaxLimit;

    private float camRotx;

    private float camRoty;

    private float camMaxDistance;

    private float camMinDistance;

    private float camTrainerMinDistance;

    private float camTrainerMaxDistance;

    private Quaternion camrotation;

    private Vector3 camposition;

    private bool bTrainerRotXRecorded;

    private float trainerRotX;

    public CrateHit prefabBoxAnim;

    private CrateHit[] boxAnim;

    public int playerID;

    public string playerName;

    private Vector3 lastSavedPos;

    private Vector3 lastSavedForward;

    private Vector3 lastSavedVelocity;

    private int hasGameStateSaved;

    private GameWorld worldScript;

    private bool bEnableOneShotFire;

    private int grandeCount;

    private int shotGunCount;

    private int airStrikeCount;

    private int machineGunCount;

    private int rokateLuncherCount;

    public GameObject[] inventoryItemPrefabObjs;

    public int intTotalPowerUps;

    public explotion explotionPrefab;

    public AiNPC aiPlayerScript;

    private int bHasEngineInitialsied;

    private bool bIsEngineAi;

    private float engineCountDown;

    private float velocityDecay;

    public airStrike airStrikePrefab;

    public Texture2D[] texGUIText;

    public Rect posGUIText;

    public GUIStyle uiStyleGUIText;

    public GUIStyle uiStyleGUIScoreText;

    private GUIText guiScoreText;

    private GUIText guiRingScoreText;

    private int GUI_INSTRUCTION_GO_THROUGH_HOOP;

    private int GUI_INSTRUCTION_GO_FOR_HOLE;

    private int GUI_INSTRUCTION_YOU_ARE_LOSING;

    private int GUI_INSTRUCTION_YOU_WON;

    private int GUI_INSTRUCTION_UNLOCKED_HOLE;

    private bool bEnableGUIInstruction;

    private bool bShowGUIInstruction;

    private int curInstructionId;

    private int guiInstructionTimeOutMax;

    private int guiInstructionTimeOut;

    public ClassDigitAnim[] animDigits;

    private int currentDigitIdx;

    public Texture2D texEmpty;

    public GUIStyle uiStyleCountDown;

    private Texture2D curTexCountDown;

    private float timeElaspe;

    private float timeInterval;

    private bool bIssueInstruction;

    private bool bEnabledPlayerControl;

    private MeshFilter toonMesh;

    private Color[] toonTable;

    private Vector3[] toonNormals;

    private Color[] toonColors;

    private Vector3[] toonVertices;

    private Vector2[] toonUV;

    private Vector3[] tmpToonNormals;

    private float raycastStartRange;

    private float raycastEndRange;

    private Vector3 debugpos;

    private int touchedInventoryItem;

    private int idxInventoryItemSelected;

    private bool bPlayerReadyToPerformedMove;

    private bool bPlayerPerformedMove;

    private bool bPlayerUsedInventory;

    public int tst;

    public virtual void resetCountDown()
    {
        currentDigitIdx = 2;
        timeElaspe = timeInterval;
        bIssueInstruction = true;
    }

    public virtual void debugReayCountDown()
    {
        if (currentDigitIdx > -1)
        {
            if (!(timeElaspe >= 0f))
            {
                animDigits[currentDigitIdx].resetCountDown();
                currentDigitIdx--;
                timeElaspe = timeInterval;
            }
            else
            {
                MonoBehaviour.print("currentDigitIdx" + (object)currentDigitIdx);
                curTexCountDown = animDigits[currentDigitIdx].anim();
                timeElaspe -= Time.deltaTime;
            }
        }
    }

    public virtual void doReadyCountDown()
    {
        if (bEnableGUIInstruction)
        {
            if (currentDigitIdx > -1)
            {
                if (!(timeElaspe >= 0f))
                {
                    animDigits[currentDigitIdx].resetCountDown();
                    currentDigitIdx--;
                    timeElaspe = timeInterval;
                }
                else
                {
                    curTexCountDown = animDigits[currentDigitIdx].anim();
                    timeElaspe -= Time.deltaTime;
                }

                return;
            }

            if (bIssueInstruction)
            {
                setGuiInstructionWithId(curInstructionId);
                bIssueInstruction = false;
                resetPlayerTurn();
                if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && !bIsEngineAi)
                {
                    worldScript.updatePlayerProfileWithId(playerID);
                }

                setPlayerControl(enable: true);
                aiPlayerScript.enablePlayer(1);
            }

            curTexCountDown = texEmpty;
        }
        else
        {
            curTexCountDown = texEmpty;
        }
    }

    public virtual void setPlayerControl(bool enable)
    {
        bEnabledPlayerControl = enable;
    }

    public virtual void setCountDown(float count)
    {
        engineCountDown = count;
    }

    public virtual float getCountDown()
    {
        return engineCountDown;
    }

    public virtual GameObject getPlayerBall()
    {
        return ball;
    }

    public virtual Vector3 getPlayerForward()
    {
        if (!ball)
        {
            MonoBehaviour.print("ball:null refference exception:" + (object)playerID);
        }

        return ball.transform.forward;
    }

    public virtual void incInventory(int id)
    {
        switch (id)
        {
            case 0:
                grandeCount++;
                break;
            case 1:
                shotGunCount++;
                break;
            case 2:
                airStrikeCount++;
                break;
            case 3:
                rokateLuncherCount++;
                break;
        }

        intTotalPowerUps++;
    }

    public virtual void createExplotion(Vector3 pos3d)
    {
        explotion explotion2 = (explotion)UnityEngine.Object.Instantiate((UnityEngine.Object)explotionPrefab, pos3d, Quaternion.identity);
        explotion2.enabled = true;
        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
    }

    public virtual Collider getNearestCollider(object pos3d)
    {
        Collider result = null;
        Collider[] array = Physics.OverlapSphere((Vector3)pos3d, 1f);
        int i = 0;
        Collider[] array2 = array;
        for (int length = array2.Length; i < length; i++)
        {
            if ((bool)array2[i])
            {
                result = array2[i];
                break;
            }
        }

        return result;
    }

    public virtual void refillTrainerInventory()
    {
        grandeCount = 10;
        shotGunCount = 10;
        airStrikeCount = 10;
        machineGunCount = 0;
        rokateLuncherCount = 10;
    }

    public virtual void emptyTrainerInventory()
    {
        grandeCount = 0;
        shotGunCount = 0;
        airStrikeCount = 0;
        machineGunCount = 0;
        rokateLuncherCount = 0;
    }

    public virtual void useInventory(int id, Vector3 pos3d)
    {
        switch (id)
        {
            case 0:
                if (grandeCount != 0)
                {
                    aiPlayerScript.throwGranedAt(pos3d);
                    grandeCount--;
                }

                if (grandeCount < 0)
                {
                    grandeCount = 0;
                }

                bPlayerUsedInventory = true;
                break;
            case 1:
                if (shotGunCount != 0)
                {
                    worldScript.playAudioAtPoint(worldScript.audioClipExplod, ball.transform.position);
                    aiPlayerScript.shotFireAt(pos3d);
                    shotGunCount--;
                }

                if (shotGunCount < 0)
                {
                    shotGunCount = 0;
                }

                bPlayerUsedInventory = true;
                break;
            case 2:
                if (airStrikeCount != 0)
                {
                    aiPlayerScript.performAirRaid(pos3d);
                    airStrikeCount--;
                }

                if (airStrikeCount < 0)
                {
                    airStrikeCount = 0;
                }

                bPlayerUsedInventory = true;
                break;
            case 3:
                if (rokateLuncherCount != 0)
                {
                    aiPlayerScript.lunchRoketAt(pos3d);
                    rokateLuncherCount--;
                }

                if (rokateLuncherCount < 0)
                {
                    rokateLuncherCount = 0;
                }

                bPlayerUsedInventory = true;
                break;
        }
    }

    public virtual void savePlayerState(GameObject playerObject)
    {
        if ((bool)playerObject.GetComponent<Rigidbody>())
        {
            playerObject.GetComponent<Rigidbody>().isKinematic = false;
            lastSavedVelocity = playerObject.GetComponent<Rigidbody>().velocity;
            playerObject.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);
            playerObject.GetComponent<Rigidbody>().isKinematic = true;
        }

        lastSavedPos = playerObject.transform.position;
        lastSavedForward = playerObject.transform.forward;
        int num = 1;
    }

    public virtual void loadPlayerState(GameObject playerObject)
    {
        if ((bool)playerObject.GetComponent<Rigidbody>())
        {
            playerObject.GetComponent<Rigidbody>().isKinematic = true;
        }

        playerObject.transform.position = lastSavedPos;
        playerObject.transform.forward = lastSavedForward;
        if ((bool)playerObject.GetComponent<Rigidbody>())
        {
            playerObject.GetComponent<Rigidbody>().isKinematic = false;
            playerObject.GetComponent<Rigidbody>().velocity = lastSavedVelocity;
        }

        int num = 0;
    }

    public virtual void OnEnable()
    {
        if (!ball || hasGameStateSaved != 0)
        {
        }

        if (!bIsEngineAi && (bool)mycamscript)
        {
            mycamscript.setTarget(ball);
        }
    }

    public virtual void OnDisable()
    {
        if ((bool)ball)
        {
        }

        guiInstructionTimeOut = 0;
    }

    public static Matrix4x4 PerspectiveOffCenter(float left, float right, float bottom, float top, float near, float far)
    {
        float value = 2f * near / (right - left);
        float value2 = 2f * near / (top - bottom);
        float value3 = (right + left) / (right - left);
        float value4 = (top + bottom) / (top - bottom);
        float value5 = (0f - (far + near)) / (far - near);
        float value6 = (0f - 2f * far * near) / (far - near);
        float value7 = -1f;
        Matrix4x4 result = default(Matrix4x4);
        result[0, 0] = value;
        result[0, 1] = 0f;
        result[0, 2] = value3;
        result[0, 3] = 0f;
        result[1, 0] = 0f;
        result[1, 1] = value2;
        result[1, 2] = value4;
        result[1, 3] = 0f;
        result[2, 0] = 0f;
        result[2, 1] = 0f;
        result[2, 2] = value5;
        result[2, 3] = value6;
        result[3, 0] = 0f;
        result[3, 1] = 0f;
        result[3, 2] = value7;
        result[3, 3] = 0f;
        return result;
    }

    public virtual void initToonTable()
    {
        toonTable = new Color[20];
        for (int i = 0; i < 10; i++)
        {
            Color reference =  toonTable[i];
            reference = Color.Lerp(Color.white, Color.yellow, i / 9);
            Color reference2 = toonTable[i + 10];
            reference2 = Color.Lerp(Color.yellow, Color.red, i / 9);
        }
    }

    public virtual Color lookupToonTable(float lightIntensity)
    {
        int num = (int)(lightIntensity * 19f);
        if (num < 0)
        {
            num = 0;
        }

        return toonTable[num];
    }

    public virtual float calculateColorIntensity(Vector3 vecNormal, Vector3 vecLight)
    {
        return Vector3.Dot(vecNormal, vecLight.normalized);
    }

    public static float ClampCamAngle(float angle, float min, float max)
    {
        if (!(angle >= -360f))
        {
            angle += 360f;
        }

        if (!(angle <= 360f))
        {
            angle -= 360f;
        }

        return Mathf.Clamp(angle, min, max);
    }

    public virtual void debug()
    {
        Debug.DrawRay(new Vector3(debugpos.x, raycastStartRange, debugpos.z), -Vector3.up * 10f);
    }

    public virtual void CreateBoxAnim(Vector3 pos, bool bFake, bool isPlayerControlled)
    {
        debugpos = pos;
        RaycastHit hitInfo = default(RaycastHit);
        int num = 2;
        int layerMask = ~(1 << num);
        Collider[] array = null;
        if (Physics.Raycast(new Vector3(pos.x, ground.transform.position.y + 50f, pos.z), -Vector3.up * 1000f, out hitInfo, float.PositiveInfinity, layerMask))
        {
            pos = hitInfo.point + Vector3.up * 0.25f;
            GeneralBoarderCollision generalBoarderCollision = (GeneralBoarderCollision)hitInfo.collider.gameObject.GetComponent(typeof(GeneralBoarderCollision));
            FireAnimScript fireAnimScript = (FireAnimScript)hitInfo.collider.gameObject.GetComponent(typeof(FireAnimScript));
            WaterTouch waterTouch = (WaterTouch)hitInfo.collider.gameObject.GetComponent(typeof(WaterTouch));
            if ((bool)generalBoarderCollision || (bool)fireAnimScript || (bool)waterTouch)
            {
                return;
            }

            prefabBoxAnim.gameObject.active = true;
            foreach (Transform child in prefabBoxAnim.transform)
            {
                child.gameObject.active = true;
            }

            CrateHit crateHit = (CrateHit)UnityEngine.Object.Instantiate((UnityEngine.Object)prefabBoxAnim, pos, Quaternion.identity);
            crateHit.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            crateHit.gameObject.GetComponent<Rigidbody>().useGravity = true;
            crateHit.enabled = true;
            crateHit.isCrateFake = bFake;
            crateHit.isPlayerControlled = isPlayerControlled;
            crateHit.transform.rotation = Quaternion.Euler(270f, 0f, 0f);
            crateHit.transform.localScale = new Vector3(3f, 3f, 3f);
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
            if (bFake && isPlayerControlled && (bool)worldScript.audioClipBoxSpawn && (bool)worldScript.audioClipBoxSpawn)
            {
                worldScript.playAudioAtPoint(worldScript.audioClipBoxSpawn, pos);
            }

            if ((bool)crateHit)
            {
                generelLevelScript.addPowerUpsBoxToLevel(crateHit);
            }

            prefabBoxAnim.gameObject.active = false;
            foreach (Transform child_ in prefabBoxAnim.transform)
            {
                child_.gameObject.active = false;
            }
        }
        else
        {
            Vector3 vector = default(Vector3);
            Transform transform3 = ground.transform.Find("Line01");
            pos.y = ground.transform.position.y + 2f;
        }
    }

    public virtual void Awake()
    {
    }

    public virtual void Start()
    {
    }

    public virtual void initPowerUpsSpawnLocation()
    {
        GameObject currentLevel = worldScript.GetCurrentLevel();
        foreach (Transform ring  in ground.transform)
        {
            var isRingTrig = ring.GetComponent<RingHit>();
            if (isRingTrig)
            {

                var rot = Quaternion.Euler(5,  UnityEngine.Random.value * 360, 0);
                var rotedUnitVector = rot * new Vector3(0.0f, 0.0f, 20f);

                var vec = ring.position + (rotedUnitVector * UnityEngine.Random.value); // world points of line one

                var fuzzyFake = UnityEngine.Random.value;

                if (fuzzyFake > 0.5)
                {
                    CreateBoxAnim(vec, false, false);
                }
                else
                {
                    CreateBoxAnim(vec, true, false);
                }


            }
        }
    }

    public virtual void setLevelBounds(Vector3 maxBound, Vector3 minBound)
    {
        vecBoundMax = vecBoundMax;
        vecBoundMin = minBound;
    }

    public virtual void initEngine()
    {
        scoreFlipTimeOut = scoreFlipInterval;
        intBallInBound = 0;
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        GameObject levelLight = worldScript.getLevelLight();
        ground = worldScript.getLevelGround();
        groundScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        posUserMessage = new Rect(100f, 80f, 320f, 100f);
        posLevelSelectionMenuItemPlayAgain = new Rect(68f, 200f, 32f, 32f);
        posLevelSelectionMenuItemGotoMain = new Rect(160f, 200f, 32f, 32f);
        posLevelSelectionMenuItemGotoLevelSelect = new Rect(252f, 200f, 32f, 32f);
        posEnventoryItem1 = new Rect(0f, 0f, 46f, 48f);
        posEnventoryItem2 = new Rect(47f, 0f, 46f, 48f);
        posEnventoryItem3 = new Rect(93f, 0f, 46f, 48f);
        posEnventoryItem4 = new Rect(139f, 0f, 46f, 48f);
        posEnventoryItem5 = new Rect(185f, 0f, 46f, 48f);
        posEnventoryItem6 = new Rect(231f, 0f, 46f, 48f);
        posPlayerIcon = new Rect(345f, 265f, 128f, 40f);
        posInGameMenuIcon = new Rect(0f, 0f, 32f, 32f);
        posEnventoryBg = new Rect(0f, 0f, 480f, 320f);
        posGUIText = new Rect(10f, 50f, 210f, 40f);
        ball = worldScript.getLevelBall(playerID);
        aiPlayerScript = (AiNPC)ball.GetComponent(typeof(AiNPC));
        if ((bool)aiPlayerScript)
        {
            aiPlayerScript.activate();
        }

        worldScript.hideMenuInGame();
        if (aiPlayerScript.hasAiInitialsied() == 0)
        {
            cx = (float)mycamscript.GetComponent<Camera>().pixelWidth / 2f;
            cy = (float)mycamscript.GetComponent<Camera>().pixelHeight / 2f;
            ballTouchMinX = cx - ballTouchWidth / 2f;
            ballTouchMaxX = cx + ballTouchWidth / 2f;
            ballTouchMinY = cy - ballTouchHeight / 2f;
            ballTouchMaxY = cy + ballTouchHeight / 2f;
            ballTouchRect = new Rect(ballTouchMinX, ballTouchMinY, ballTouchWidth, ballTouchHeight);
            ball.layer = 0;
            camtarget = ball;
            mycamscript.setTarget(ball);
            mycamobj = mycamscript.gameObject;
            if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                mycamscript.setTargetDistance(camTrainerMinDistance);
            }
            else
            {
                mycamscript.setTargetDistance(camMinDistance);
            }

            mycamobj.transform.rotation = ball.transform.rotation;
            Vector3 eulerAngles = mycamobj.transform.eulerAngles;
            camRoty = 10f;
            camRotx = eulerAngles.x;
            camRoty = ClampCamAngle(camRoty, yMinLimit, yMaxLimit);
            camRotx = ClampCamAngle(camRotx, xMinLimit, xMaxLimit);
            camrotation = Quaternion.Euler(camRoty, camRotx, 0f);
            mycamscript.setDefaultTergetCameraRotation(camrotation);
            mycamscript.setCurrentCameraRotation(camrotation);
            mycamscript.setCameraRay(camrotation * new Vector3(0f, 0f, -1f));
            BallPadScript spwanPad = aiPlayerScript.getSpwanPad();
            int cameraDriveDir = spwanPad.getCameraDriveDir();
            mycamscript.setCameraSideWayRotDir(cameraDriveDir);
            mycamscript.StartCameraEaseIn();
            bIsEngineAi = false;
        }
        else
        {
            bIsEngineAi = true;
        }

        arrow = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)arrowPrefab, Vector3.zero, Quaternion.identity);
        idText = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)idPrefab, Vector3.zero, Quaternion.identity);
        if (!bIsEngineAi)
        {
            curInstructionId = GUI_INSTRUCTION_GO_THROUGH_HOOP;
            bEnableGUIInstruction = true;
            arrow.GetComponent<Renderer>().enabled = true;
            idText.GetComponent<Renderer>().enabled = true;
            energyBar.Init();
            energyBar.gainEnergyPercent(0f);
        }
        else
        {
            arrow.GetComponent<Renderer>().enabled = false;
            idText.GetComponent<Renderer>().enabled = false;
        }

        tm = (TextMesh)idText.transform.GetComponent(typeof(TextMesh));
        shadowpoj = worldScript.getShadowProj(playerID);
        initToonTable();
        initLevelScoreData();
        initPowerUpsSpawnLocation();
        bHasEngineInitialsied = 1;
        if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            worldScript.tutorial.setInstructorEngine(this, tm);
        }

        prefabBoxAnim.gameObject.GetComponent<Animation>().Rewind();
        prefabBoxAnim.gameObject.GetComponent<Animation>().Stop();
    }

    public virtual void updatePlayerProfile()
    {
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            tm.text = playerName;
        }
    }

    public virtual bool IsEngineAi()
    {
        return bIsEngineAi;
    }

    public virtual void OnGUI()
    {
        if (glevelLoaded != 0 && bHasEngineInitialsied != 0)
        {
            GUI.depth = 90;
            if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER)
            {
                doLevelUISinglePlayer();
            }
            else if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                doLevelUISinglePlayerTraining();
            }
            else if (worldScript.getGameMode() == CGameMode.GAME_MODE_MULTYPLAYER)
            {
                doLevelUIDeviceMultiplayerPlayer();
            }
        }
    }

    public virtual void Update()
    {
        if (bHasEngineInitialsied != 0 && bEnableGUIInstruction)
        {
            doLevel1();
        }

        Vector3 position = ball.transform.position;
        Vector3 vector = -mycamscript.getCameraRay();
        if (bIsEngineAi)
        {
            return;
        }

        idText.transform.forward = vector;
        float x = position.x;
        Vector3 position2 = idText.transform.position;
        float num = (position2.x = x);
        Vector3 vector3 = (idText.transform.position = position2);
        float y = position.y + 0.5f;
        Vector3 position3 = idText.transform.position;
        float num2 = (position3.y = y);
        Vector3 vector5 = (idText.transform.position = position3);
        float z = position.z;
        Vector3 position4 = idText.transform.position;
        float num3 = (position4.z = z);
        Vector3 vector7 = (idText.transform.position = position4);
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            if (bBallTouchRecorded == 0)
            {
                arrow.transform.GetComponent<Renderer>().enabled = false;
                return;
            }

            arrow.transform.up = vector;
            int num4 = 0;
            Vector3 up = arrow.transform.up;
            float num5 = (up.y = num4);
            Vector3 vector9 = (arrow.transform.up = up);
            arrow.transform.position = position + vector * 2f;
            float y2 = position.y + 0.2f;
            Vector3 position5 = arrow.transform.position;
            float num6 = (position5.y = y2);
            Vector3 vector11 = (arrow.transform.position = position5);
            arrow.transform.GetComponent<Renderer>().enabled = true;
            arrow.transform.GetComponent<Renderer>().material.color = lookupToonTable(powerRatio);
        }
        else if (bBallTouchRecorded == 0)
        {
            arrow.transform.GetComponent<Renderer>().enabled = false;
        }
        else
        {
            arrow.transform.up = vector;
            int num7 = 0;
            Vector3 up2 = arrow.transform.up;
            float num8 = (up2.y = num7);
            Vector3 vector13 = (arrow.transform.up = up2);
            arrow.transform.position = position + vector * 2f;
            float y3 = position.y + 0.2f;
            Vector3 position6 = arrow.transform.position;
            float num9 = (position6.y = y3);
            Vector3 vector15 = (arrow.transform.position = position6);
            arrow.transform.GetComponent<Renderer>().enabled = true;
            arrow.transform.GetComponent<Renderer>().material.color = lookupToonTable(powerRatio);
        }
    }

    public virtual void disselectTrainerInventoryItem()
    {
        idxInventoryItemSelected = 0;
    }

    public virtual void toggleInventory(int idx)
    {
        if (idxInventoryItemSelected != 0)
        {
            idxInventoryItemSelected = 0;
        }
        else
        {
            idxInventoryItemSelected = idx;
            if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                switch (idx)
                {
                    case 1:
                        if (worldScript.tutorial.m_instructions[20].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[20].m_bHasFinishedPromp)
                        {
                            worldScript.tutorial.m_instructions[20].m_bHasInstructionCarriedOut = true;
                            worldScript.tutorial.changeState();
                        }

                        break;
                    case 2:
                        if (worldScript.tutorial.m_instructions[23].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[23].m_bHasFinishedPromp)
                        {
                            worldScript.tutorial.m_instructions[23].m_bHasInstructionCarriedOut = true;
                            worldScript.tutorial.changeState();
                        }

                        break;
                    case 3:
                        if (worldScript.tutorial.m_instructions[29].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[29].m_bHasFinishedPromp)
                        {
                            worldScript.tutorial.m_instructions[29].m_bHasInstructionCarriedOut = true;
                            worldScript.tutorial.changeState();
                        }

                        break;
                    case 4:
                        if (worldScript.tutorial.m_instructions[26].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[26].m_bHasFinishedPromp)
                        {
                            worldScript.tutorial.m_instructions[26].m_bHasInstructionCarriedOut = true;
                            worldScript.tutorial.changeState();
                        }

                        break;
                    case 5:
                        if (worldScript.tutorial.m_instructions[32].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[32].m_bHasFinishedPromp)
                        {
                            worldScript.tutorial.m_instructions[32].m_bHasInstructionCarriedOut = true;
                            worldScript.tutorial.changeState();
                        }

                        break;
                }
            }
        }

        touchedInventoryItem = 1;
        bEnableOneShotFire = false;
    }

    public virtual int isTouchOnInventory(int touchx, int touchy)
    {
        int result = 0;
        Vector2 guiPoint = new Vector2(9f, 256f);
        Vector2 guiPoint2 = new Vector2(480f, 300f);
        Vector2 vector = GUIUtility.GUIToScreenPoint(guiPoint);
        Vector2 vector2 = GUIUtility.GUIToScreenPoint(guiPoint2);
        if (!((float)touchx <= vector.x) && !((float)touchx >= vector2.x) && !((float)touchy <= vector.y) && !((float)touchy >= vector2.y))
        {
            result = 1;
        }

        return result;
    }

    public virtual void showMenu()
    {
        doneWithMenu = 0f;
        enabled = true;
    }

    public virtual void hideMenu()
    {
        doneWithMenu = 1f;
        enabled = false;
    }

    public virtual void enableGuiInstruction(bool benabled)
    {
        bEnableGUIInstruction = benabled;
    }

    public virtual void setInstructionIdOnly(int id)
    {
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && bEnableGUIInstruction)
        {
            curInstructionId = id;
        }
    }

    public virtual void setGuiInstructionWithId(int id)
    {
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && bEnableGUIInstruction)
        {
            bShowGUIInstruction = true;
            curInstructionId = id;
            guiInstructionTimeOut = guiInstructionTimeOutMax;
            if ((bool)worldScript.audioClipVoice[curInstructionId] && !bIsEngineAi)
            {
                worldScript.playAudio(worldScript.audioClipVoice[curInstructionId]);
            }
        }
    }

    public virtual void setGuiInstruction()
    {
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && bEnableGUIInstruction)
        {
            bShowGUIInstruction = true;
            guiInstructionTimeOut = guiInstructionTimeOutMax;
            if ((bool)worldScript.audioClipVoice[curInstructionId] && !bIsEngineAi)
            {
                worldScript.playAudio(worldScript.audioClipVoice[curInstructionId]);
            }
        }
    }

    public virtual void showGUIInstructionWithId()
    {
        if (bEnableGUIInstruction && bShowGUIInstruction && curInstructionId != 0)
        {
            GUI.Box(posGUIText, texGUIText[curInstructionId], uiStyleGUIText);
        }
    }

    public virtual void doGUIInstructionTimeOut()
    {
        if (bEnableGUIInstruction)
        {
            if (guiInstructionTimeOut > 0)
            {
                guiInstructionTimeOut--;
            }
            else
            {
                bShowGUIInstruction = false;
            }
        }
    }

    public virtual void showInGameLevelSelectionMenu()
    {
        worldScript.showMenuInGame();
    }

    public virtual void doLevelUIDeviceMultiplayerPlayer()
    {
    }

    public virtual void initLevelScoreData()
    {
        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            int playerHighScoreByLevelId = worldScript.getPlayerHighScoreByLevelId(groundScript.getLevelId(), playerID);
            scoredata += playerHighScoreByLevelId;
        }
        else
        {
            scoredata = 0;
        }
    }

    public virtual void updatePlayerScore()
    {
        int playerHighScoreByLevelId = worldScript.getPlayerHighScoreByLevelId(groundScript.getLevelId(), playerID);
        if (scoredata > worldScript.getPlayerHighScoreInAllLevel(playerID))
        {
            worldScript.setPlayerHighScoreInAllLevel(scoredata, playerID);
        }

        if (scoredata > playerHighScoreByLevelId)
        {
            worldScript.setPlayerHighScoreByLevelId(scoredata, groundScript.getLevelId(), playerID);
        }

        worldScript.setPlayerCurrentScoreByLevelId(scoredata, groundScript.getLevelId(), playerID);
        if (scoredata < 0)
        {
            scoredata = 0;
        }
    }

    public virtual void setPlayerWinner(bool bWinner)
    {
        bIsWinner = bWinner;
    }

    public virtual bool isWinner()
    {
        return bIsWinner;
    }

    public virtual void displayScoreBoardPlayerList()
    {
        Rect position = new Rect(130f, 0f, 307f, 20f);
        Rect position2 = new Rect(20f, 0f, 84f, 20f);
        Rect position3 = new Rect(280f, 0f, 84f, 20f);
        Rect rect = new Rect(200f, 0f, 84f, 20f);
        Rect position4 = new Rect(330f, 0f, 84f, 20f);
        uiStyleRankIcon.fixedWidth = 32f;
        uiStyleRankIcon.fixedHeight = 32f;
        GUI.backgroundColor = Color.white;
        GUI.color = Color.white;
        GUI.Box(new Rect(40f, 60f, 390f, 230f), " ");
        GUI.BeginGroup(new Rect(40f, 60f, 390f, 230f));
        GUI.enabled = false;
        GUI.Button(new Rect(0f, 0f, 390f, 32f), string.Empty);
        GUI.enabled = true;
        GUI.Label(position2, "Name", guiStyleScoreList);
        GUI.Label(position, "Score", guiStyleScoreList);
        GUI.Label(position3, "Rank", guiStyleScoreList);
        GUI.Label(rect, "Hoop", guiStyleScoreList);
        int num = 0;
        for (num = 1; num <= 6; num++)
        {
            position.y += 32f;
            position2.y += 32f;
            position3.y += 32f;
            rect.y += 32f;
            position4.y += 32f;
            int playerScoreInt = worldScript.getPlayerScoreInt(num);
            GUI.Label(position2, worldScript.getPlayerName(num), guiStyleScoreList);
            GUI.Label(position, worldScript.getPlayerScore(num), guiStyleScoreList);
            if (playerScoreInt >= 0 && playerScoreInt < 500)
            {
                playerCurrentRank = PLAYER_RANK_PRIVATE;
            }
            else if (playerScoreInt >= 500 && playerScoreInt < 1500)
            {
                playerCurrentRank = PLAYER_RANK_PRIVATE_FIRST;
            }
            else if (playerScoreInt >= 1500 && playerScoreInt < 3500)
            {
                playerCurrentRank = PLAYER_RANK_CORPORAL;
            }
            else if (playerScoreInt >= 3500 && playerScoreInt < 5000)
            {
                playerCurrentRank = PLAYER_RANK_CORPORAL;
            }
            else if (playerScoreInt >= 5000 && playerScoreInt < 10000)
            {
                playerCurrentRank = PLAYER_RANK_SEARGENT;
            }
            else if (playerScoreInt >= 10000 && playerScoreInt < 20000)
            {
                playerCurrentRank = PLAYER_RANK_SEARGENT;
            }
            else if (playerScoreInt >= 20000 && playerScoreInt < 35000)
            {
                playerCurrentRank = PLAYER_RANK_FIRST_LEUTENANT;
            }
            else if (playerScoreInt >= 35000 && playerScoreInt < 50000)
            {
                playerCurrentRank = PLAYER_RANK_MAJOR;
            }
            else if (playerScoreInt >= 50000 && playerScoreInt < 100000)
            {
                playerCurrentRank = PLAYER_RANK_COLONEL;
            }
            else if (playerScoreInt >= 100000)
            {
                playerCurrentRank = PLAYER_RANK_BRIGADIER_GENERAL;
            }

            GUI.Label(position3, worldScript.getPlayerRankIcon(playerCurrentRank), uiStyleRankIcon);
            Rect position5 = rect;
            position5.x += 10f;
            GUI.Label(position5, worldScript.getPlayerRingScore(num), guiStyleScoreList);
            if (worldScript.isPlayerWinner(num))
            {
                GUI.Label(position4, "Winner", guiStyleScoreList);
            }
        }

        GUI.EndGroup();
    }

    public virtual void displayPlayerStatistic()
    {
        GUI.backgroundColor = Color.white;
        GUI.color = Color.white;
        GUI.Box(new Rect(40f, 60f, 390f, 224f), " ");
        GUI.BeginGroup(new Rect(40f, 60f, 390f, 224f));
        GUI.enabled = false;
        GUI.Button(new Rect(0f, 0f, 390f, 32f), string.Empty);
        GUI.enabled = true;
        if (bIsWinner)
        {
            GUI.Label(new Rect(150f, 5f, 390f, 32f), worldScript.getPlayerName(playerID) + "(*Winner)", guiStyleScoreStatistic);
        }
        else
        {
            GUI.Label(new Rect(150f, 5f, 390f, 32f), worldScript.getPlayerName(playerID), guiStyleScoreStatistic);
        }

        GUI.Label(new Rect(20f, 32f, 307f, 32f), "Score in this level:", guiStyleScoreStatistic);
        GUI.Label(new Rect(250f, 32f, 307f, 32f), string.Empty + worldScript.getPlayerScore(playerID), guiStyleScoreStatisticDesc);
        GUI.Label(new Rect(20f, 64f, 307f, 32f), "Hoop passed:", guiStyleScoreStatistic);
        GUI.Label(new Rect(250f, 64f, 307f, 32f), string.Empty + worldScript.getPlayerRingScore(playerID), guiStyleScoreStatisticDesc);
        GUI.Label(new Rect(20f, 96f, 307f, 32f), "Pass through crate:", guiStyleScoreStatistic);
        GUI.Label(new Rect(250f, 96f, 307f, 32f), string.Empty + worldScript.getPlayerCrateScore(playerID), guiStyleScoreStatisticDesc);
        GUI.Label(new Rect(20f, 128f, 307f, 32f), "Power Ups gain:", guiStyleScoreStatistic);
        GUI.Label(new Rect(250f, 128f, 307f, 32f), " " + (object)intTotalPowerUps, guiStyleScoreStatisticDesc);
        GUI.EndGroup();
    }

    public virtual void showScoreBoard()
    {
        if (!(scoreFlipTimeOut >= 0f))
        {
            displayPlayerStatistic();
            return;
        }

        displayScoreBoardPlayerList();
        scoreFlipTimeOut -= Time.deltaTime;
    }

    public virtual void showEnergyBar()
    {
        GUI.BeginGroup(new Rect(480f - energyBar.rectMaskBar.width - 2f, 2f, energyBar.rectMaskBar.width, energyBar.rectMaskBar.height));
        GUI.Box(energyBar.rectEnergyBar, energyBar.powerLED, energyBar.uiStyle);
        GUI.EndGroup();
    }

    public virtual void dimBackground()
    {
        GUI.color = Color.white;
        GUI.Box(new Rect(-5f, -5f, 490f, 330f), string.Empty);
    }

    public virtual void doLevelUISinglePlayer()
    {
        if (!bIsEngineAi)
        {
            if (worldScript.isShowingInGameMenu() != 0)
            {
                dimBackground();
                GUI.BeginGroup(new Rect(50f, 35f, 480f, 320f));
                GUI.color = Color.white;
                if (worldScript.hasLevelDone())
                {
                    GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
                    if (!generelLevelScript.hasLevelParchsed() && generelLevelScript.getLevelId() == 1)
                    {
                        GUI.Label(posUserMessage, "More power ups:\nShot Gun,Roket Laucher,\nAir Strike are avilable in next levels.Have fun!", uiStyleUserMessage);
                    }
                }

                if (worldScript.hasLevelDone())
                {
                    GUI.enabled = false;
                }

                if (GUI.Button(posLevelSelectionMenuItemPlayAgain, texLevelSelectionMenuItemPlayAgain, uiStyleLevelSelectionMenuItemPlayAgain))
                {
                    MonoBehaviour.print("You clicked the posLevelSelectionMenuItemPlayAgain 1!");
                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.setGameRunning(bRunning: true);
                }

                GUI.enabled = true;
                if (GUI.Button(posLevelSelectionMenuItemGotoMain, texLevelSelectionMenuItemGotoMain, uiStyleLevelSelectionMenuItemGotoMain))
                {
                    MonoBehaviour.print("You clicked the posLevelSelectionMenuItemGotoMain 1!");
                    if ((bool)aiPlayerScript.getShadowProjector())
                    {
                        UnityEngine.Object.Destroy(aiPlayerScript.getShadowProjector().gameObject);
                    }

                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.DestroyLevel();
                    worldScript.setPlayerCount(0);
                    worldScript.showMenuMain();
                    UnityEngine.Object.Destroy(gameObject);
                }

                if (GUI.Button(posLevelSelectionMenuItemGotoLevelSelect, texLevelSelectionMenuItemGotoLevelSelect, uiStyleLevelSelectionMenuItemGotoLevelSelect))
                {
                    if ((bool)aiPlayerScript.getShadowProjector())
                    {
                        UnityEngine.Object.Destroy(aiPlayerScript.getShadowProjector().gameObject);
                    }

                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.DestroyLevel();
                    worldScript.setPlayerCount(0);
                    worldScript.showMenuLevelSelect();
                    UnityEngine.Object.Destroy(gameObject);
                }

                GUI.EndGroup();
                return;
            }

            showEnergyBar();
            if (GUI.Button(posInGameMenuIcon, texInGameMenuIcon, uiStyleInGameMenuIcon))
            {
                worldScript.showMenuInGame();
                worldScript.setGameRunning(bRunning: false);
            }

            GUI.color = new Color(1f, 1f, 1f, 1f);
            GUI.backgroundColor = Color.clear;
            GUI.Label(new Rect(416f, 0f, 86f, 150f), curTexCountDown, uiStyleCountDown);
            updatePlayerScore();
            GUI.Label(new Rect(100f, 10f, 200f, 64f), "Hoop Passed" + " " + (object)ringscoredata, uiStyleGUIScoreText);
            GUI.Label(new Rect(300f, 10f, 320f, 64f), "Score" + " " + (object)scoredata, uiStyleGUIScoreText);
            showGUIInstructionWithId();
            GUI.Box(posEnventoryBg, texEnentoryBg, uiStyleEnventoryBg);
            int num = 8;
            int num2 = 7;
            GUI.BeginGroup(new Rect(9f, 264f, 480f, 47f));
            if (idxInventoryItemSelected == 1)
            {
                GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                GUI.Box(posEnventoryItem1, string.Empty);
            }
            else
            {
                GUI.backgroundColor = Color.clear;
            }

            if (GUI.Button(new Rect(posEnventoryItem1.x + (float)num, posEnventoryItem1.y + (float)num2, 46f, 48f), texEnentoryItem1, uiStyleEnventoryItem))
            {
                MonoBehaviour.print("You clicked the button 1!");
                toggleInventory(1);
            }

            if (grandeCount > 0)
            {
                GUI.color = new Color(1f, 1f, 1f, 1f);
                if (idxInventoryItemSelected == 2)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem2, string.Empty);
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                }

                if (GUI.Button(new Rect(posEnventoryItem2.x + (float)num, posEnventoryItem2.y + (float)num2, 46f, 48f), new GUIContent(string.Empty + (object)grandeCount, texEnentoryItem2), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 2!");
                    toggleInventory(2);
                }
            }
            else
            {
                GUI.color = new Color(1f, 1f, 1f, 0.25f);
                GUI.Button(new Rect(posEnventoryItem2.x + (float)num, posEnventoryItem2.y + (float)num2, 46f, 48f), new GUIContent(string.Empty + (object)grandeCount, texEnentoryItem2), uiStyleEnventoryItem);
            }

            if (shotGunCount > 0)
            {
                GUI.color = new Color(1f, 1f, 1f, 1f);
                if (idxInventoryItemSelected == 3)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem3, string.Empty);
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.showGunIcon();
                    }
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.hideGunIcon();
                    }
                }

                if (GUI.Button(new Rect(posEnventoryItem3.x + (float)num, posEnventoryItem3.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem3), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 3!");
                    toggleInventory(3);
                }
            }
            else
            {
                if ((bool)aiPlayerScript)
                {
                    aiPlayerScript.hideGunIcon();
                }

                GUI.color = new Color(1f, 1f, 1f, 0.25f);
                GUI.Button(new Rect(posEnventoryItem3.x + (float)num, posEnventoryItem3.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem3), uiStyleEnventoryItem);
            }

            if (airStrikeCount > 0)
            {
                GUI.color = new Color(1f, 1f, 1f, 1f);
                if (idxInventoryItemSelected == 4)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem4, string.Empty);
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                }

                if (GUI.Button(new Rect(posEnventoryItem4.x + (float)num, posEnventoryItem4.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem4), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 4!");
                    toggleInventory(4);
                }
            }
            else
            {
                GUI.color = new Color(1f, 1f, 1f, 0.25f);
                GUI.Button(new Rect(posEnventoryItem4.x + (float)num, posEnventoryItem4.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem4), uiStyleEnventoryItem);
            }

            if (rokateLuncherCount > 0)
            {
                GUI.color = new Color(1f, 1f, 1f, 1f);
                if (idxInventoryItemSelected == 5)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem5, string.Empty);
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.showRoketLuncherIcon();
                    }
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.hideRoketLuncherIcon();
                    }
                }

                if (GUI.Button(new Rect(posEnventoryItem5.x + (float)num, posEnventoryItem5.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem5), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 5!");
                    toggleInventory(5);
                }
            }
            else
            {
                if ((bool)aiPlayerScript)
                {
                    aiPlayerScript.hideRoketLuncherIcon();
                }

                GUI.color = new Color(1f, 1f, 1f, 0.25f);
                GUI.Button(new Rect(posEnventoryItem5.x + (float)num, posEnventoryItem5.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem5), uiStyleEnventoryItem);
            }

            GUI.EndGroup();
            if (GUI.Button(posEnventoryBg, string.Empty, uiStyleEnventoryBg))
            {
                mycamscript.StopCameraEaseIn();
                touchedInventoryItem = 0;
                MonoBehaviour.print("touchedInventoryItem" + (object)touchedInventoryItem);
                bEnableOneShotFire = true;
            }

            if (worldScript.hasScoreBoardEnabled())
            {
                GUI.enabled = true;
                showScoreBoard();
            }
        }
        else
        {
            updatePlayerScore();
        }
    }

    public virtual void doLevelUISinglePlayerTraining()
    {
        if (!bIsEngineAi)
        {
            if (worldScript.isShowingInGameMenu() != 0)
            {
                dimBackground();
                GUI.BeginGroup(new Rect(50f, 35f, 480f, 320f));
                GUI.color = Color.white;
                if (worldScript.hasLevelDone())
                {
                    GUI.enabled = false;
                }

                if (GUI.Button(posLevelSelectionMenuItemPlayAgain, texLevelSelectionMenuItemPlayAgain, uiStyleLevelSelectionMenuItemPlayAgain))
                {
                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.setGameRunning(bRunning: true);
                }

                GUI.enabled = true;
                if (GUI.Button(posLevelSelectionMenuItemGotoMain, texLevelSelectionMenuItemGotoMain, uiStyleLevelSelectionMenuItemGotoMain))
                {
                    MonoBehaviour.print("You clicked the posLevelSelectionMenuItemGotoMain 1!");
                    if ((bool)aiPlayerScript.getShadowProjector())
                    {
                        UnityEngine.Object.Destroy(aiPlayerScript.getShadowProjector().gameObject);
                    }

                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.DestroyLevel();
                    worldScript.setPlayerCount(0);
                    worldScript.showMenuMain();
                    UnityEngine.Object.Destroy(gameObject);
                }

                if (GUI.Button(posLevelSelectionMenuItemGotoLevelSelect, texLevelSelectionMenuItemGotoLevelSelect, uiStyleLevelSelectionMenuItemGotoLevelSelect))
                {
                    if ((bool)aiPlayerScript.getShadowProjector())
                    {
                        UnityEngine.Object.Destroy(aiPlayerScript.getShadowProjector().gameObject);
                    }

                    worldScript.clearScoreBoard();
                    worldScript.hideMenuInGame();
                    worldScript.DestroyLevel();
                    worldScript.setPlayerCount(0);
                    worldScript.showMenuLevelSelect();
                    UnityEngine.Object.Destroy(gameObject);
                }

                GUI.EndGroup();
                return;
            }

            if (GUI.Button(posInGameMenuIcon, texInGameMenuIcon, uiStyleInGameMenuIcon))
            {
                worldScript.setGameRunning(bRunning: false);
                worldScript.showMenuInGame();
            }

            GUI.color = new Color(1f, 1f, 1f, 1f);
            GUI.backgroundColor = Color.clear;
            GUI.Label(new Rect(416f, 5f, 86f, 150f), curTexCountDown, uiStyleCountDown);
            updatePlayerScore();
            GUI.Label(new Rect(100f, 10f, 200f, 64f), "Hoop Passed" + " " + (object)ringscoredata, uiStyleGUIScoreText);
            GUI.Label(new Rect(300f, 10f, 320f, 64f), "Score" + " " + (object)scoredata, uiStyleGUIScoreText);
            showGUIInstructionWithId();
            GUI.Box(posEnventoryBg, texEnentoryBg, uiStyleEnventoryBg);
            int num = 8;
            int num2 = 7;
            GUI.BeginGroup(new Rect(9f, 264f, 480f, 47f));
            if (idxInventoryItemSelected == 1)
            {
                GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                GUI.Box(posEnventoryItem1, string.Empty);
            }
            else
            {
                GUI.backgroundColor = Color.clear;
            }

            if (GUI.Button(new Rect(posEnventoryItem1.x + (float)num, posEnventoryItem1.y + (float)num2, 46f, 48f), texEnentoryItem1, uiStyleEnventoryItem))
            {
                MonoBehaviour.print("You clicked the button 1!");
                toggleInventory(1);
            }

            if (grandeCount > 0)
            {
                if (idxInventoryItemSelected == 2)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem2, string.Empty);
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                }

                if (GUI.Button(new Rect(posEnventoryItem2.x + (float)num, posEnventoryItem2.y + (float)num2, 46f, 48f), new GUIContent(string.Empty + (object)grandeCount, texEnentoryItem2), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 2!");
                    toggleInventory(2);
                }
            }
            else
            {
                GUI.Button(new Rect(posEnventoryItem2.x + (float)num, posEnventoryItem2.y + (float)num2, 46f, 48f), string.Empty, uiStyleEnventoryItem);
            }

            if (shotGunCount > 0)
            {
                if (idxInventoryItemSelected == 3)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem3, string.Empty);
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.showGunIcon();
                    }
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.hideGunIcon();
                    }
                }

                if (GUI.Button(new Rect(posEnventoryItem3.x + (float)num, posEnventoryItem3.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem3), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 3!");
                    toggleInventory(3);
                }
            }
            else
            {
                if ((bool)aiPlayerScript)
                {
                    aiPlayerScript.hideGunIcon();
                }

                GUI.Button(new Rect(posEnventoryItem3.x + (float)num, posEnventoryItem3.y + (float)num2, 46f, 48f), string.Empty, uiStyleEnventoryItem);
            }

            if (airStrikeCount > 0)
            {
                if (idxInventoryItemSelected == 4)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem4, string.Empty);
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                }

                if (GUI.Button(new Rect(posEnventoryItem4.x + (float)num, posEnventoryItem4.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem4), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 4!");
                    toggleInventory(4);
                }
            }
            else
            {
                GUI.Button(new Rect(posEnventoryItem4.x + (float)num, posEnventoryItem4.y + (float)num2, 46f, 48f), string.Empty, uiStyleEnventoryItem);
            }

            if (rokateLuncherCount > 0)
            {
                if (idxInventoryItemSelected == 5)
                {
                    GUI.backgroundColor = new Color(0f, 1f, 0f, 1f);
                    GUI.Box(posEnventoryItem5, string.Empty);
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.showRoketLuncherIcon();
                    }
                }
                else
                {
                    GUI.backgroundColor = Color.clear;
                    if ((bool)aiPlayerScript)
                    {
                        aiPlayerScript.hideRoketLuncherIcon();
                    }
                }

                if (GUI.Button(new Rect(posEnventoryItem5.x + (float)num, posEnventoryItem5.y + (float)num2, 46f, 48f), new GUIContent(string.Empty, texEnentoryItem5), uiStyleEnventoryItem))
                {
                    MonoBehaviour.print("You clicked the button 5!");
                    toggleInventory(5);
                }
            }
            else
            {
                if ((bool)aiPlayerScript)
                {
                    aiPlayerScript.hideRoketLuncherIcon();
                }

                GUI.Button(new Rect(posEnventoryItem5.x + (float)num, posEnventoryItem6.y + (float)num2, 46f, 48f), string.Empty, uiStyleEnventoryItem);
            }

            GUI.EndGroup();
            if (GUI.Button(posEnventoryBg, string.Empty, uiStyleEnventoryBg))
            {
                if (worldScript.tutorial.hasFinishedPrompt())
                {
                    worldScript.tutorial.setIntrrupt(bHasIntrrupt: true);
                }

                mycamscript.StopCameraEaseIn();
                touchedInventoryItem = 0;
                bEnableOneShotFire = true;
            }

            if (worldScript.hasScoreBoardEnabled())
            {
                GUI.enabled = true;
                showScoreBoard();
            }
        }
        else
        {
            updatePlayerScore();
        }
    }

    public virtual void setPlayerMove(bool bPerformMove)
    {
        aiPlayerScript.setMinStopTime(Time.time + 0.5f);
        bPlayerPerformedMove = bPerformMove;
    }

    public virtual void setPlayerUsedInventory(bool bUsedInventory)
    {
        bPlayerUsedInventory = bUsedInventory;
    }

    public virtual bool getPlayerMove()
    {
        return bPlayerPerformedMove;
    }

    public virtual bool getPlayerUsedInventory()
    {
        return bPlayerUsedInventory;
    }

    public virtual bool hasPlayerTookATurn()
    {
        return bPlayerPerformedMove;
    }

    public virtual void resetPlayerTurn()
    {
        bPlayerPerformedMove = false;
        bPlayerUsedInventory = false;
    }

    public virtual bool touchInLevelBound(Vector3 touch)
    {
        bool result = false;
        if (!(touch.x <= vecBoundMin.x) && !(touch.x >= vecBoundMax.x) && !(touch.z <= vecBoundMin.z) && !(touch.z >= vecBoundMax.z))
        {
            result = true;
        }

        return result;
    }

    public virtual void doPlayerControl()
    {
    }

    public virtual void doLevel1()
    {
        if ((bool)ball)
        {
            if (aiPlayerScript.isPlayerAi() == 0)
            {
                doPlayerControl();
            }
            else
            {
                aiPlayerScript.updateAi();
            }
        }
    }

    public virtual void playerControlEditor()
    {
        if (bBallTouchRecorded != 0)
        {
            bEnableOneShotFire = false;
            idxInventoryItemSelected = 0;
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo = default(RaycastHit);
        if (Physics.Raycast(ray, out hitInfo, 100000f))
        {
            Debug.DrawLine(ray.origin, hitInfo.point);
        }

        if (idxInventoryItemSelected == 1 && bEnableOneShotFire)
        {
            CreateBoxAnim(new Vector3(hitInfo.point.x, 0f, hitInfo.point.z), bFake: true, isPlayerControlled: true);
        }
        else if (idxInventoryItemSelected == 2 && bEnableOneShotFire)
        {
            useInventory(0, hitInfo.point);
        }
        else if (idxInventoryItemSelected == 3 && bEnableOneShotFire)
        {
            useInventory(1, hitInfo.point);
        }
        else if (idxInventoryItemSelected == 4 && bEnableOneShotFire)
        {
            useInventory(2, hitInfo.point);
        }
        else if (idxInventoryItemSelected == 5 && bEnableOneShotFire)
        {
            useInventory(3, hitInfo.point);
        }

        bEnableOneShotFire = false;
        Input.ResetInputAxes();
    }

    public virtual void playerControl(Vector3 ScreenPos)
    {
        if (bBallTouchRecorded != 0)
        {
            bEnableOneShotFire = false;
            idxInventoryItemSelected = 0;
            return;
        }

        if (touchMoved)
        {
            bEnableOneShotFire = false;
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(ScreenPos);
        RaycastHit hitInfo = default(RaycastHit);
        if (Physics.Raycast(ray, out hitInfo, 100000f))
        {
        }

        if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            if (idxInventoryItemSelected == 1 && bEnableOneShotFire)
            {
                CreateBoxAnim(new Vector3(hitInfo.point.x, 0f, hitInfo.point.z), bFake: true, isPlayerControlled: true);
            }
            else if (idxInventoryItemSelected == 2 && bEnableOneShotFire)
            {
                useInventory(0, hitInfo.point);
            }
            else if (idxInventoryItemSelected == 3 && bEnableOneShotFire)
            {
                useInventory(1, hitInfo.point);
            }
            else if (idxInventoryItemSelected == 4 && bEnableOneShotFire)
            {
                useInventory(2, hitInfo.point);
            }
            else if (idxInventoryItemSelected == 5 && bEnableOneShotFire)
            {
                useInventory(3, hitInfo.point);
            }
        }
        else if (idxInventoryItemSelected == 1 && bEnableOneShotFire)
        {
            CreateBoxAnim(new Vector3(hitInfo.point.x, 0f, hitInfo.point.z), bFake: true, isPlayerControlled: true);
        }
        else if (idxInventoryItemSelected == 2 && bEnableOneShotFire)
        {
            if (worldScript.tutorial.m_instructions[24].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[24].m_bHasFinishedPromp)
            {
                useInventory(0, hitInfo.point);
            }
        }
        else if (idxInventoryItemSelected == 3 && bEnableOneShotFire)
        {
            if (worldScript.tutorial.m_instructions[30].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[30].m_bHasFinishedPromp)
            {
                useInventory(1, hitInfo.point);
            }
        }
        else if (idxInventoryItemSelected == 4 && bEnableOneShotFire)
        {
            if (worldScript.tutorial.m_instructions[27].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[27].m_bHasFinishedPromp)
            {
                useInventory(2, hitInfo.point);
            }
        }
        else if (idxInventoryItemSelected == 5 && bEnableOneShotFire)
        {
            if (worldScript.tutorial.m_instructions[33].m_bHasInstructionAvilable && worldScript.tutorial.m_instructions[33].m_bHasFinishedPromp)
            {
                useInventory(3, hitInfo.point);
            }
        }
        else if (!bPlayerPerformedMove)
        {
        }

        bEnableOneShotFire = false;
    }

    public virtual void FixedUpdate()
    {
        doReadyCountDown();
        doGUIInstructionTimeOut();
        if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            worldScript.tutorial.FixedUpdate();
        }
    }

    public virtual void LateUpdate()
    {
        if (bEnableGUIInstruction)
        {
            playerControlEditor();
        }
    }

    public virtual void Main()
    {
    }

    public rotateAroundCam()
    {
        scoreFlipInterval = 5f;
        scoreFlipTimeOut = scoreFlipInterval;
        gfirstLoad = 1;
        doneWithMenu = 1f;
        countDown = 20f;
        speed = 10f;
        offset = new Vector3(0f, 1f, 0f);
        camOffset = new Vector3(0f, 0f, 0f);
        touchRay = new Vector3(0f, 0f, 0f);
        touchEnded = true;
        ballTouchWidth = 150f;
        ballTouchHeight = 150f;
        maxpower = 800f;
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
        xSpeed = 250f;
        ySpeed = 120f;
        yMinLimit = 5;
        yMaxLimit = 45;
        xMinLimit = -160;
        xMaxLimit = 160;
        camMaxDistance = 35f;
        camMinDistance = 10f;
        camTrainerMinDistance = 15f;
        camTrainerMaxDistance = 45f;
        camposition = new Vector3(0f, 0f, 0f);
        playerName = " ";
        bEnableOneShotFire = true;
        grandeCount = 100;
        shotGunCount = 10;
        airStrikeCount = 10;
        rokateLuncherCount = 10;
        velocityDecay = 0.99f;
        GUI_INSTRUCTION_GO_THROUGH_HOOP = 1;
        GUI_INSTRUCTION_GO_FOR_HOLE = 2;
        GUI_INSTRUCTION_YOU_ARE_LOSING = 3;
        GUI_INSTRUCTION_YOU_WON = 4;
        GUI_INSTRUCTION_UNLOCKED_HOLE = 5;
        curInstructionId = GUI_INSTRUCTION_GO_THROUGH_HOOP;
        guiInstructionTimeOutMax = 150;
        guiInstructionTimeOut = guiInstructionTimeOutMax;
        currentDigitIdx = 2;
        timeInterval = 1f;
        bEnabledPlayerControl = true;
        raycastStartRange = 5f;
        raycastEndRange = -5f;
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
