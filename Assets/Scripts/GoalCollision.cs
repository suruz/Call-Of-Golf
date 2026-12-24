#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
using UnityEngine;

[Serializable]
public class GoalCollision : MonoBehaviour
{
    private ParticleEmitter PerticleSystemPrefab;

    private ParticleEmitter goalPerticleSystem;

    private bool bSuccess;

    public int successCount;

    public int bStartTimer;

    public int bStopTimer;

    public int delayCount;

    private GameObject playerObject;

    public bool bHasGoalEnabled;

    private GameWorld worldScript;

    private GameObject ground;

    private Projector shadowpoj;

    public bool hasInitialised;

    private int GUI_INSTRUCTION_GO_THROUGH_HOOP;

    private int GUI_INSTRUCTION_GO_FOR_HOLE;

    private int GUI_INSTRUCTION_YOU_ARE_LOSING;

    private int GUI_INSTRUCTION_YOU_WON;

    private AiNPC hitByPlayer;

    private float systemClearTimeOut;

    public virtual void setPerticleSystemPrefab(ParticleEmitter Prefab)
    {
        PerticleSystemPrefab = Prefab;
    }

    public virtual void resetPlayerPosition()
    {
        GameObject currentLevel = worldScript.GetCurrentLevel();
        if ((bool)playerObject.GetComponent<Rigidbody>())
        {
            playerObject.GetComponent<Rigidbody>().isKinematic = true;
        }

        playerObject.transform.position = currentLevel.transform.position;
        float y = 0.5f;
        Vector3 position = playerObject.transform.position;
        float num = (position.y = y);
        Vector3 vector2 = (playerObject.transform.position = position);
        if ((bool)playerObject.GetComponent<Rigidbody>())
        {
            playerObject.GetComponent<Rigidbody>().isKinematic = false;
        }

        int num2 = 0;
        Vector3 velocity = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;
        float num3 = (velocity.y = num2);
        Vector3 vector4 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity);
        int num4 = 0;
        Vector3 velocity2 = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;
        float num5 = (velocity2.z = num4);
        Vector3 vector6 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity2);
        int num6 = 0;
        Vector3 velocity3 = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;
        float num7 = (velocity3.x = num6);
        Vector3 vector8 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity3);
    }

    public virtual void OnDisable()
    {
    }

    public virtual void OnEnable()
    {
    }

    public virtual void Awake()
    {
        int layer = 2;
        gameObject.layer = layer;
        if ((bool)GetComponent<Rigidbody>())
        {
            GetComponent<Rigidbody>().isKinematic = true;
            GetComponent<Rigidbody>().useGravity = false;
        }

        if ((bool)GetComponent<Collider>())
        {
            GetComponent<Collider>().isTrigger = false;
            Bounds bounds = GetComponent<Collider>().bounds;
            bounds.center = new Vector3(0f, 0f, 0f);
        }

        if ((bool)GetComponent<Renderer>())
        {
            GetComponent<Renderer>().enabled = false;
        }

        float x = 0.25f;
        Vector3 localScale = transform.localScale;
        float num = (localScale.x = x);
        Vector3 vector2 = (transform.localScale = localScale);
        float y = 0.02f;
        Vector3 localScale2 = transform.localScale;
        float num2 = (localScale2.y = y);
        Vector3 vector4 = (transform.localScale = localScale2);
        float z = 0.25f;
        Vector3 localScale3 = transform.localScale;
        float num3 = (localScale3.z = z);
        Vector3 vector6 = (transform.localScale = localScale3);
        bHasGoalEnabled = false;
        enabled = false;
    }

    public virtual void enableScoreBoard()
    {
        int num = 1;
    }

    public virtual void clearScoreBoard()
    {
        int num = 0;
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        if (!bHasGoalEnabled)
        {
            return;
        }

        GameObject gameObject = other.gameObject;
        AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));
        if (!aiNPC || bSuccess)
        {
            return;
        }

        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        if (worldScript.getPlayerRingScoreInt(aiNPC.playerID) != 0)
        {
            playerObject = other.gameObject;
            if ((bool)playerObject)
            {
                bSuccess = true;
                hitByPlayer = aiNPC;
                hitByPlayer.setPlayerWinner(bWinner: true);
            }

            if ((bool)playerObject.GetComponent<Rigidbody>())
            {
                playerObject.GetComponent<Rigidbody>().isKinematic = true;
                playerObject.transform.position = transform.position;
            }

            if ((bool)worldScript.audioClipWindChime)
            {
                worldScript.playAudioAtPoint(worldScript.audioClipWindChime, transform.position);
            }
        }
        else
        {
            playerObject = other.gameObject;
            if ((bool)worldScript.audioClipExplod)
            {
                worldScript.playAudioAtPoint(worldScript.audioClipExplod, transform.position);
            }

            if ((bool)playerObject.GetComponent<Rigidbody>())
            {
                playerObject.GetComponent<Rigidbody>().AddForce(new Vector3(1f, 1f, 1f) * 1000f);
            }

            worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
            worldScript.setPlayerScoreWithId(aiNPC.playerID, -250f);
        }
    }

    public virtual void Update()
    {
        if (bSuccess && bHasGoalEnabled)
        {
            if ((bool)hitByPlayer)
            {
                worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                worldScript.setPlayerScoreWithId(hitByPlayer.playerID, 500f);
                worldScript.setPlayerWinnerWithId(hitByPlayer.playerID, hitByPlayer.isWinner());
            }

            bHasGoalEnabled = false;
            worldScript.enableScoreBoard();
            AiNPC aiNPC = (AiNPC)playerObject.GetComponent(typeof(AiNPC));
            shadowpoj = worldScript.getShadowProj(aiNPC.getPlayerID());
            shadowpoj.enabled = false;
            AiNPC aiNPC2 = (AiNPC)playerObject.GetComponent(typeof(AiNPC));
            if ((bool)aiNPC2)
            {
                aiNPC2.enabled = false;
            }

            if (aiNPC2.hasAiInitialsied() == 0)
            {
                worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                worldScript.setPlayerInstructionIdWithPlayerId(aiNPC2.playerID, GUI_INSTRUCTION_YOU_WON);
            }
            else
            {
                worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                worldScript.disableGUI();
            }

            PerticleSystemPrefab.gameObject.active = true;
            goalPerticleSystem = (ParticleEmitter)UnityEngine.Object.Instantiate((UnityEngine.Object)PerticleSystemPrefab, transform.position, Quaternion.identity);
            PerticleSystemPrefab.gameObject.active = false;
            goalPerticleSystem.transform.parent = transform.parent;
            if ((bool)goalPerticleSystem)
            {
                goalPerticleSystem.emit = true;
                ParticleRenderer particleRenderer = (ParticleRenderer)goalPerticleSystem.GetComponent(typeof(ParticleRenderer));
                ParticleAnimator particleAnimator = (ParticleAnimator)goalPerticleSystem.GetComponent(typeof(ParticleAnimator));
                Color[] colorAnimation = particleAnimator.colorAnimation;
                if ((bool)playerObject)
                {
                    Color reference = colorAnimation[0];
                    reference = playerObject.GetComponent<Renderer>().material.color;
                    Color reference2 = colorAnimation[2];
                    reference2 = playerObject.GetComponent<Renderer>().material.color;
                    Color reference3 = colorAnimation[4];
                    reference3 = playerObject.GetComponent<Renderer>().material.color;
                }

                particleAnimator.colorAnimation = colorAnimation;
            }

            CameraScript levelCameraScript = worldScript.getLevelCameraScript();
            levelCameraScript.setTarget(gameObject);
            levelCameraScript.setTargetDistance(15f);
            Quaternion tergetCameraRotation = Quaternion.Euler(45f, 45f, 0f);
            levelCameraScript.setTergetCameraRotation(tergetCameraRotation);
            levelCameraScript.StartCameraEaseIn();
            bStartTimer = 1;
            delayCount = 1050;
            systemClearTimeOut = 10f;
        }

        if (!bSuccess)
        {
            return;
        }

        if (!(systemClearTimeOut >= 0f))
        {
            if ((bool)goalPerticleSystem)
            {
                UnityEngine.Object.Destroy(goalPerticleSystem.gameObject);
            }

            worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
            worldScript.clearScoreBoard();
            worldScript.showMenuInGame();
            worldScript.setLevelDone(bDone: true);
            UnityEngine.Object.Destroy(playerObject);
        }
        else
        {
            systemClearTimeOut -= Time.deltaTime;
        }
    }

    public virtual void Main()
    {
    }

    public GoalCollision()
    {
        bStopTimer = 1;
        GUI_INSTRUCTION_GO_THROUGH_HOOP = 1;
        GUI_INSTRUCTION_GO_FOR_HOLE = 2;
        GUI_INSTRUCTION_YOU_ARE_LOSING = 3;
        GUI_INSTRUCTION_YOU_WON = 4;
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
