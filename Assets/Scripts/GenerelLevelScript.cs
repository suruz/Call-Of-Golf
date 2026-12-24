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
public class GenerelLevelScript : MonoBehaviour
{
    public FireAnimScript fireAnimPrefab;

    public cursorAnimScript scoreIndicatorPrefav;

    public ParticleEmitter PerticleSystemPrefab;

    public ParticleEmitter PerticleSystemFinalPrefab;

    public GUIStyle guiStyleScoreList;

    private FireAnimScript[] fireAnimScript;

    private int fireAnimScriptSize;

    private bool fireAnimScriptCreated;

    private int fireAnimCount;

    private cursorAnimScript[] scoreIndicatorScript;

    private int scoreIndicatorScriptSize;

    private bool scoreIndicatorScriptCreated;

    private int scoreIndicatorCount;

    private bool hasInitOnce;

    private bool hasInitialised;

    private GameWorld worldScript;

    private float scoreIndicatorHight;

    private CrateHit[] boxAnim;

    private int boxAnimCount;

    private Projector shadowpoj;

    private TextMesh successText;

    private Color ringEnableColor;

    private int maxSearchItem;

    private Transform[] playerPositionList;

    private Transform[] spawnPadPositionList;

    private bool[] bSpawnPositionPadUsed;

    private int UsedPadCount;

    private int levelId;

    private GameObject gskybox;

    private GameObject gTextPlyerId;

    private bool bHasLevelParchased;

    private AudioSource asrc;

    public WaterTouch waterScript;

    public virtual void setLevelParchsed(bool bParchased)
    {
        bHasLevelParchased = bParchased;
    }

    public virtual bool hasLevelParchsed()
    {
        return bHasLevelParchased;
    }

    public virtual void setLevelSkyBox(GameObject sky)
    {
        gskybox = sky;
    }

    public virtual void setLevelId(int id)
    {
        levelId = id;
    }

    public virtual int getLevelId()
    {
        return levelId;
    }

    public virtual void Awake()
    {
        enabled = false;
    }

    public virtual void Start()
    {
    }

    public virtual void activateLevel()
    {
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        enabled = true;
        gameObject.active = true;
        foreach (Transform child in transform)
        {

            child.gameObject.active = true;
        }

        gskybox = worldScript.getLevelSkyBox();
        if ((bool)gskybox)
        {
            gskybox.SetActiveRecursively(state: true);
        }

        gameObject.AddComponent(typeof(AudioSource));
        asrc = (AudioSource)GetComponent(typeof(AudioSource));
        asrc.clip = null;
        asrc.loop = false;
        asrc.volume = 10f;
        asrc.ignoreListenerVolume = true;
        worldScript.setCurrentLevelAudioSrc(asrc);
        if ((bool)waterScript)
        {
            waterScript.enabled = true;
        }
    }

    public virtual void deactivateLevel()
    {
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        enabled = false;
        gameObject.active = false;

        foreach (Transform child  in transform)
        {

            child.gameObject.active = false;
        }

        gskybox = worldScript.getLevelSkyBox();
        if ((bool)gskybox)
        {
            gskybox.SetActiveRecursively(state: false);
        }
    }

    public virtual void OnEnable()
    {
        if (hasInitialised)
        {
            gskybox = worldScript.getLevelSkyBox();
            if ((bool)gskybox)
            {
                gskybox.SetActiveRecursively(state: true);
            }

            if ((bool)gTextPlyerId)
            {
                gTextPlyerId.SetActiveRecursively(state: true);
            }
        }
    }

    public virtual void OnDisable()
    {
        if (hasInitialised)
        {
            gskybox = worldScript.getLevelSkyBox();
            if ((bool)gskybox)
            {
                gskybox.SetActiveRecursively(state: false);
            }

            if ((bool)gTextPlyerId)
            {
                gTextPlyerId.SetActiveRecursively(state: false);
            }
        }
    }

    public virtual bool hasGoalEnabled()
    {
        bool result = false;
        foreach (Transform ring  in transform)
        {
            var isRingTrig = ring.GetComponent<RingHit>();
            if (isRingTrig)
            {
                //var camDir: Vector3;
                //camDir = Camera.main.transform.forward; 
                //camDir.y = 0;
                //camDir.z = -camDir.z;
                //camDir.x = camDir.x;
                //print(isRingTrig.gameObject+ " hasSuccessCount"+ isRingTrig.getSucess());

                if (isRingTrig.getSucess())
                {
                    result = true;
                }
                else
                {
                    result = false;
                    break;
                }


                //success = success && isRingTrig.getSucess();
            }
        }

        return result;
    }

    public virtual void clearRingScore()
    {
        foreach (Transform ring   in transform)
        {
            var isRingTrig  = ring.GetComponent<RingHit>();
            if (isRingTrig)
            {
                isRingTrig.enabled = true;
                isRingTrig.bHasRingEnabled = 1;
                isRingTrig.setSucessCount(0);

                isRingTrig.enableRing();
                isRingTrig.enableRignFire();
                isRingTrig.enableScoreIndicator();

                //print("[triger:]"+ ring.name);
            }
        }
    }

    public virtual Transform getSpawnPadForPlayerWithId(int id)
    {
        Transform result = transform;
        switch (id)
        {
            case 1:
                result = transform.Find("ballPositionPad01").transform;
                break;
            case 2:
                result = transform.Find("ballPositionPad02").transform;
                break;
            case 3:
                result = transform.Find("ballPositionPad03").transform;
                break;
            case 4:
                result = transform.Find("ballPositionPad04").transform;
                break;
            case 5:
                result = transform.Find("ballPositionPad05").transform;
                break;
            case 6:
                result = transform.Find("ballPositionPad06").transform;
                break;
        }

        return result;
    }

    public virtual Transform selectUnusedPadRecursively()
    {
        return transform;
    }

    public virtual void initSpawnPadForPlayers()
    {
        for (int i = 1; i <= 6; i++)
        {
            spawnPadPositionList[i] = getSpawnPadForPlayerWithId(i);
            bSpawnPositionPadUsed[i] = false;
            BallPadScript ballPadScript = (BallPadScript)spawnPadPositionList[i].GetComponent(typeof(BallPadScript));
            ballPadScript.setPadId(i);
        }

        for (int i = 1; i <= 6; i++)
        {
            if (worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                int num = UnityEngine.Random.Range(1, 7);
                while (bSpawnPositionPadUsed[num])
                {
                    MonoBehaviour.print("seclecting random pad");
                    num = UnityEngine.Random.Range(1, 7);
                }

                playerPositionList[i] = spawnPadPositionList[num];
                playerPositionList[i].rotation = Quaternion.LookRotation(Vector3.up * 45f * UnityEngine.Random.Range(0, 6));
                bSpawnPositionPadUsed[num] = true;
            }
            else
            {
                MonoBehaviour.print("padid:" + (object)i);
                playerPositionList[i] = spawnPadPositionList[i];
                bSpawnPositionPadUsed[i] = true;
            }
        }
    }

    public virtual void initBallSpawanLocation(int playerID)
    {
        Transform transform = playerPositionList[playerID];
        BallPadScript ballPadScript = (BallPadScript)transform.GetComponent(typeof(BallPadScript));
        GameObject levelBall = worldScript.getLevelBall(playerID);
        levelBall.active = true;
        AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));
        if ((bool)levelBall.GetComponent<Rigidbody>())
        {
            levelBall.GetComponent<Rigidbody>().isKinematic = true;
            levelBall.transform.rotation = transform.rotation;
            levelBall.transform.position = transform.position;
            float y = levelBall.transform.position.y + 2.85f;
            Vector3 position = levelBall.transform.position;
            float num = (position.y = y);
            Vector3 vector2 = (levelBall.transform.position = position);
            levelBall.GetComponent<Rigidbody>().isKinematic = false;
            int num2 = 0;
            Vector3 velocity = levelBall.GetComponent<Rigidbody>().velocity;
            float num3 = (velocity.y = num2);
            Vector3 vector4 = (levelBall.GetComponent<Rigidbody>().velocity = velocity);
            int num4 = 0;
            Vector3 velocity2 = levelBall.GetComponent<Rigidbody>().velocity;
            float num5 = (velocity2.z = num4);
            Vector3 vector6 = (levelBall.GetComponent<Rigidbody>().velocity = velocity2);
            int num6 = 0;
            Vector3 velocity3 = levelBall.GetComponent<Rigidbody>().velocity;
            float num7 = (velocity3.x = num6);
            Vector3 vector8 = (levelBall.GetComponent<Rigidbody>().velocity = velocity3);
            levelBall.GetComponent<Rigidbody>().useGravity = true;
        }

        int num8 = 0;
        num8 = ((ballPadScript.getPadId() % 2 == 0) ? 1 : (-1));
        ballPadScript.setCameraDriveDir(num8);
        levelBall.transform.parent = this.transform;
        aiNPC.setSpwanPad(ballPadScript);
        aiNPC.activate();
    }

    public virtual void DestroyIndicators()
    {
        for (int i = 0; i < maxSearchItem; i++)
        {
            if ((bool)scoreIndicatorScript[i] && (bool)scoreIndicatorScript[i].gameObject)
            {
                UnityEngine.Object.Destroy(scoreIndicatorScript[i].gameObject);
            }
        }
    }

    public virtual void DestroyFireAnim()
    {
        for (int i = 0; i < maxSearchItem; i++)
        {
            if ((bool)fireAnimScript[i] && (bool)fireAnimScript[i].gameObject)
            {
                UnityEngine.Object.Destroy(fireAnimScript[i].gameObject);
            }
        }
    }

    public virtual void DestroyShadowProjectors()
    {
        foreach (Transform ball  in transform)
        {
            var isball = ball.GetComponent<AiNPC>();
            if (isball)
            {
                var shadowproj = isball.getShadowProjector();
                if (shadowproj)
                {
                    GameObject.Destroy(shadowproj.gameObject);
                }
            }
        }
    }

    public virtual void DestroyBoxes()
    {
        foreach (Transform PowerUpsBox in transform) 
	{
    	var Box = PowerUpsBox.GetComponent<CrateHit>();
    	GameObject.Destroy(Box.gameObject);
    	
	}
    }

    public virtual void addPowerUpsBoxToLevel(CrateHit PowerUpsBox)
    {
        if ((bool)PowerUpsBox)
        {
            PowerUpsBox.gameObject.transform.parent = transform;
        }
    }

    public virtual void addPowerObjectTolevel(Transform obj)
    {
        if ((bool)obj)
        {
            obj.parent = transform;
        }
    }

    public virtual void removePowerUpsBoxFromLevel()
    {
    }

    public virtual void initLevel(int id)
    {
        setLevelId(id);
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        spawnPadPositionList = new Transform[7];
        playerPositionList = new Transform[7];
        bSpawnPositionPadUsed = new bool[7];
        initSpawnPadForPlayers();
        for (int i = 1; i <= 6; i++)
        {
            initBallSpawanLocation(i);
        }

        if (!hasInitOnce)
        {
            //Moves all transform children
            foreach (Transform hoop  in transform)
            {
                var isRingTrighoop = hoop.GetComponent<RingHit>();
                if (isRingTrighoop)
                {
                    scoreIndicatorScriptSize++;
                }
            }

            maxSearchItem = scoreIndicatorScriptSize + 1;
            scoreIndicatorScript = new cursorAnimScript[maxSearchItem];
            fireAnimScript = new FireAnimScript[maxSearchItem];
            foreach (Transform ring in transform)
            {
                var isRingTrig = ring.GetComponent<RingHit>();
                if (isRingTrig)
                {
                    for (var i = 0; i < maxSearchItem; i++)
                    {
                        string itemName = "";

                        if (i < 10)
                        {
                            itemName = "RingTrig" + "0" + i;
                        }
                        else
                        {
                            itemName = "RingTrig" + i;
                        }


                        if (isRingTrig.name == itemName) //determine i from name
                        {
                            //isFireAnim.renderer.material = fireAnimScript[i].gameObject.renderer.material;


                            Transform fireAnim;
                            if (i < 10)
                            {
                                fireAnim = transform.Find("fire" + "0" + i);
                            }
                            else
                            {
                                fireAnim = transform.Find("fire" + i);
                            }


                            Transform ringBody;
                            if (i < 10)
                            {
                                ringBody = transform.Find("Line" + "0" + i);
                            }
                            else
                            {
                                ringBody = transform.Find("Line" + i);
                            }

                            ring.position = fireAnim.position;
                            isRingTrig.setRingMesh(ringBody);




                            if (fireAnimPrefab)
                            {
                                fireAnimScript[i] = Instantiate(fireAnimPrefab, fireAnim.position, Quaternion.identity) as FireAnimScript;
                                if (i < 10)
                                {
                                    fireAnimScript[i].gameObject.name = "fireAnim" + "0" + i;
                                }
                                else
                                {
                                    fireAnimScript[i].gameObject.name = "fireAnim" + i;
                                }
                                //fireAnimScript[i].transform.parent = transform;
                            }



                            isRingTrig.setFireAnimMesh(fireAnim);
                            isRingTrig.setFireAnimScript(fireAnimScript[i]);

                            //isRingTrig.setScoreTergetIndicator(scoreIndicatorScript[i]);
                            //isRingTrig.scoreIndicatorId = i;



                            break;

                        }


                    }

                }
            }
        }

        clearRingScore();
        Transform transform5 = this.transform.Find("cap");
        GoalCapCollision goalCapCollision = (GoalCapCollision)transform5.GetComponent(typeof(GoalCapCollision));
        goalCapCollision.enabled = true;
        goalCapCollision.GetComponent<Renderer>().enabled = true;
        goalCapCollision.GetComponent<Collider>().isTrigger = false;
        goalCapCollision.bHasCapEnabled = true;
        GoalCollision goalCollision = (GoalCollision)this.transform.Find("hole_trigg").GetComponent(typeof(GoalCollision));
        goalCollision.enabled = false;
        goalCollision.bHasGoalEnabled = false;
        if ((bool)PerticleSystemFinalPrefab)
        {
            goalCollision.setPerticleSystemPrefab(PerticleSystemFinalPrefab);
            PerticleSystemFinalPrefab.gameObject.active = false;
        }

        if ((bool)PerticleSystemPrefab)
        {
            PerticleSystemPrefab.gameObject.active = false;
        }

        goalCollision.hasInitialised = true;
        this.transform.Find("Plane02").GetComponent<Renderer>().enabled = true;
        enabled = true;
        hasInitialised = true;
        hasInitOnce = true;
        worldScript.setGameRunning(bRunning: true);
        worldScript.setLevelDone(bDone: false);
    }

    public virtual void displayPlayerList()
    {
        GUI.color = new Color(1f, 1f, 1f, 0.75f);
        GUI.backgroundColor = Color.clear;
        guiStyleScoreList.normal.textColor = new Color(1f, 1f, 1f, 1f);
        Rect position = new Rect(130f, 0f, 307f, 20f);
        Rect position2 = new Rect(20f, 0f, 100f, 20f);
        Rect rect = new Rect(300f, 0f, 100f, 20f);
        int num = 0;
        for (num = 1; num <= 6; num++)
        {
            int playerScoreInt = worldScript.getPlayerScoreInt(num);
            GUI.Label(position2, worldScript.getPlayerName(num), guiStyleScoreList);
            GUI.Label(position, worldScript.getPlayerScore(num), guiStyleScoreList);
            position.y += 16f;
            position2.y += 16f;
            rect.y += 16f;
        }
    }

    public virtual void showOnScreenScore()
    {
        GUI.backgroundColor = Color.white;
        GUI.color = Color.white;
        GUI.BeginGroup(new Rect(0f, 100f, 390f, 150f));
        displayPlayerList();
        GUI.EndGroup();
    }

    public virtual void OnGUI()
    {
        if (hasInitOnce && worldScript.getGameMode() != CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && worldScript.isShowingInGameMenu() == 0 && !worldScript.hasScoreBoardEnabled())
        {
            showOnScreenScore();
        }
    }

    public virtual void Update()
    {
    }

    public virtual void Main()
    {
    }

    public GenerelLevelScript()
    {
        scoreIndicatorHight = 0.5f;
        ringEnableColor = new Color(1f, 1f, 1f, 1f);
        maxSearchItem = 20;
        levelId = -1;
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
