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
public class CrateHit : MonoBehaviour
{
    public int bSuccess;

    public int successCount;

    private bool bBuildCrateItemOnce;

    private int bStartTimer;

    private int bStopTimer;

    private int delayCount;

    public GameObject playerObject;

    public int bHasCrateEnabled;

    public int intBallInBound;

    public Vector3 vecBoundMax;

    public Vector3 vecBoundMin;

    private Vector3 vecLevelBoundMax;

    private Vector3 vecLevelBoundMin;

    private GameObject ground;

    public GameObject[] crateItemPrefabObjs;

    public bool isCrateFake;

    public bool isPlayerControlled;

    private int currentCrateItemIdx;

    private GameObject currentCrateItemObj;

    private GameWorld worldScript;

    private int[] crateItemIdxLookUp;

    private bool hasHitGround;

    private AiNPC hitByPlayer;

    private roketScript hitByRoket;

    private GranedScript hitByGraned;

    private airStrike hitByAirStrike;

    public virtual bool isAFakeCrate()
    {
        return isCrateFake;
    }

    public virtual void buildCrateItem()
    {
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        ground = worldScript.getLevelGround();
        if ((bool)ground)
        {
            vecLevelBoundMax = ground.transform.Find("boder").GetComponent<Collider>().bounds.max;
            vecLevelBoundMin = ground.transform.Find("boder").GetComponent<Collider>().bounds.min;
        }

        //currentCrateItemIdx = UnityEngine.Random.Range(0, Extensions[(Array)crateItemPrefabObjs]);
        currentCrateItemIdx = UnityEngine.Random.Range(0, crateItemPrefabObjs.Length);
        switch (worldScript.GetCurrentLevelScript().getLevelId())
        {
            case 1:
                if (currentCrateItemIdx > 0)
                {
                    currentCrateItemIdx = 0;
                }

                break;
            case 2:
                if (currentCrateItemIdx > 1)
                {
                    currentCrateItemIdx = 1;
                }

                break;
            case 3:
                if (currentCrateItemIdx > 2)
                {
                    currentCrateItemIdx = 2;
                }

                break;
        }

        if (currentCrateItemIdx != 2)
        {
            crateItemPrefabObjs[currentCrateItemIdx].active = true;
            foreach (Transform child in crateItemPrefabObjs[currentCrateItemIdx].transform)
            {
                child.gameObject.active = true;
            }

            currentCrateItemObj = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)crateItemPrefabObjs[currentCrateItemIdx], this.transform.position, Quaternion.identity);
            currentCrateItemObj.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            switch (currentCrateItemIdx)
            {
                case 1:
                    currentCrateItemObj.transform.localScale = currentCrateItemObj.transform.localScale * 0.5f;
                    break;
                case 3:
                    currentCrateItemObj.transform.localScale = currentCrateItemObj.transform.localScale * 0.5f;
                    break;
            }

            crateItemPrefabObjs[currentCrateItemIdx].active = false;
            crateItemPrefabObjs[currentCrateItemIdx].active = false;
            foreach (Transform child in crateItemPrefabObjs[currentCrateItemIdx].transform)
            {
                child.gameObject.active = false;
            }

            if ((bool)currentCrateItemObj.GetComponent<Rigidbody>())
            {
                currentCrateItemObj.GetComponent<Rigidbody>().isKinematic = true;
                currentCrateItemObj.GetComponent<Rigidbody>().useGravity = false;
            }

            if ((bool)currentCrateItemObj.GetComponent<Collider>())
            {
                currentCrateItemObj.GetComponent<Collider>().isTrigger = true;
            }
        }
        else if ((bool)currentCrateItemObj)
        {
            UnityEngine.Object.Destroy(currentCrateItemObj);
        }
    }

    public virtual int getCurrentCrateItemIdx()
    {
        return currentCrateItemIdx;
    }

    public virtual void Start()
    {
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        vecBoundMax = GetComponent<Collider>().bounds.max;
        vecBoundMin = GetComponent<Collider>().bounds.min;
        if ((bool)GetComponent<Animation>())
        {
            GetComponent<Animation>().playAutomatically = false;
            GetComponent<Animation>().Stop();
        }

        ground = worldScript.getLevelGround();
        if ((bool)ground)
        {
            vecLevelBoundMax = ground.transform.Find("boder").GetComponent<Collider>().bounds.max;
            vecLevelBoundMin = ground.transform.Find("boder").GetComponent<Collider>().bounds.min;
        }

   
        var ignorRingLayer = 30;
        gameObject.layer = ignorRingLayer;

        foreach (Transform boxChild in transform)
        {
            boxChild.gameObject.GetComponent< Renderer> ().enabled = true;
            boxChild.gameObject.layer = ignorRingLayer;

            var boxRenderer  = boxChild.gameObject.GetComponent<Renderer> ();

            if (boxRenderer)
            {
                if (boxRenderer.material)
                {
                    // Set glossy shader so that specular color is used
                    boxRenderer.material.shader = Shader.Find("iPhone/Vertex Colored");
                    var emmColor = boxRenderer.material.GetColor("_Color");
                    boxRenderer.material.SetColor("_Emission", new Color(1, 1, 1, 0) * emmColor * 0.55f);
                    boxRenderer.material.SetColor("_SpecColor", new Color(1, 1, 1, 0) * 0.10f);
                    boxRenderer.material.SetFloat("_Shininess", 0.05f);
                }
            }

        }

        for (var idx = 0; idx < crateItemPrefabObjs.Length; idx++)
        {

            crateItemPrefabObjs[idx].active = false;
            foreach (Transform child  in crateItemPrefabObjs[idx].transform)
            {
                child.gameObject.active = false;
            }
        }
    }

    public virtual void OnExplotionShockWaveHit(GameObject hitBy)
    {
        bSuccess = 1;
        AiNPC aiNPC = (AiNPC)hitBy.GetComponent(typeof(AiNPC));
        if ((bool)aiNPC)
        {
            hitByPlayer = aiNPC;
        }
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        if (this.transform.position.y > 2f || !(this.transform.position.y >= 0f))
        {
            UnityEngine.Object.Destroy(gameObject);
            return;
        }

        if (!(collision.relativeVelocity.magnitude <= 2f))
        {
        }

        int i = 0;
        foreach (ContactPoint contact  in collision.contacts)
        {
            //print(contact.thisCollider.name + " hit " + contact.otherCollider.name);
            // Visualize the contact point

            GeneralCollision generalColliderScript  = contact.otherCollider.gameObject.GetComponent<GeneralCollision>();
            GeneralPlaneCollision planeColliderScript  = contact.otherCollider.gameObject.GetComponent<GeneralPlaneCollision>();
            WaterTouch waterPlane  = contact.otherCollider.gameObject.GetComponent<WaterTouch>();

            if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                if (isPlayerControlled)
                {
                    if (worldScript.tutorial.m_instructions[21].m_bHasInstructionAvilable) //has authorised to perform instruction?
                    {
                        worldScript.tutorial.m_instructions[21].m_bHasInstructionCarriedOut = true;
                    }
                    else
                    {
                        worldScript.tutorial.m_instructions[worldScript.tutorial.m_curInstructionId].m_tringToPerformInstructionId = 12;
                        print("Crate instruction not avilable");
                    }

                    worldScript.tutorial.changeState();
                }
            }


            if (planeColliderScript)
            {

                foreach (Transform boxChild  in transform)
                {
                    boxChild.gameObject.GetComponent<Renderer>().enabled = true;
                }

                var rb = GetComponent<Rigidbody>();
                if (rb)
                {
                    //rigidbody.velocity = Vector3(0,0,0);
                    rb.isKinematic = true;
                    rb.useGravity = false;
                    // Turns the attached to collider into a trigger.
                    GetComponent<Collider>().isTrigger = true;
                    hasHitGround = true;

                    break;
                }
            }
            else if (waterPlane)
            {
                GameObject.Destroy(gameObject);

            }
            else if (generalColliderScript)
            {
                GameObject.Destroy(gameObject);
            }
            else
            {
                //GameObject.Destroy(gameObject);
            }

        }
    }

    public virtual void OnCollisionStay(Collision collision)
    {
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        ColliderScript colliderScript = (ColliderScript)other.gameObject.GetComponent(typeof(ColliderScript));
        GameObject gameObject = other.gameObject;
        AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));
        roketScript roketScript2 = (roketScript)other.gameObject.GetComponent(typeof(roketScript));
        GranedScript granedScript = (GranedScript)other.gameObject.GetComponent(typeof(GranedScript));
        airStrike airStrike2 = (airStrike)other.gameObject.GetComponent(typeof(airStrike));
        WaterTouch waterTouch = (WaterTouch)other.gameObject.GetComponent(typeof(WaterTouch));
        if ((bool)aiNPC)
        {
            hitByPlayer = aiNPC;
            bSuccess = 1;
            Vector3 position = transform.position;
            GameWorld gameWorld = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
            if ((bool)gameWorld.audioClipBoxOpen)
            {
                gameWorld.playAudioAtPoint(gameWorld.audioClipBoxOpen, position);
            }
        }
        else if ((bool)roketScript2)
        {
            hitByRoket = roketScript2;
            hitByRoket.createExplotion(transform.position);
            bSuccess = 1;
        }
        else if ((bool)granedScript)
        {
            hitByGraned = granedScript;
            hitByGraned.detonetGraned();
            bSuccess = 1;
        }
        else if ((bool)airStrike2)
        {
            hitByAirStrike = airStrike2;
            bSuccess = 1;
        }
        else if ((bool)waterTouch)
        {
            UnityEngine.Object.Destroy(this.gameObject);
        }
        else
        {
            bSuccess = 0;
        }
    }

    public virtual void hideAnimation()
    {
        MonoBehaviour.print("hiding animation");
    }

    public virtual bool isInLevelBound(Vector3 touch)
    {
        bool result = false;
        GameObject currentLevel = worldScript.GetCurrentLevel();
        if (!(touch.x <= currentLevel.transform.position.x - 50f) && !(touch.x >= currentLevel.transform.position.x + 50f) && !(touch.z <= currentLevel.transform.position.z - 50f) && !(touch.z >= currentLevel.transform.position.z + 50f) && !(touch.y <= currentLevel.transform.position.y - 5f) && !(touch.y >= currentLevel.transform.position.y + 5f))
        {
            result = true;
        }

        return result;
    }

    public virtual void Update()
    {
        GameObject currentLevel = worldScript.GetCurrentLevel();
        if ((bool)currentLevel && !(transform.position.y >= currentLevel.transform.position.y - 5f))
        {
            UnityEngine.Object.Destroy(gameObject);
        }

        if (bSuccess != 0 && bHasCrateEnabled != 0)
        {
            if (!isCrateFake && bBuildCrateItemOnce)
            {
                buildCrateItem();
                bBuildCrateItemOnce = false;
                if ((bool)hitByPlayer)
                {
                    worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                    worldScript.setPlayerScoreWithId(hitByPlayer.playerID, 10f);
                    worldScript.updatePlayerInventoryWithId(hitByPlayer.playerID, currentCrateItemIdx);
                    worldScript.setPlayerCrateScoreWithId(hitByPlayer.playerID, 1f);
                }
                else if ((bool)hitByRoket)
                {
                    worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                    worldScript.setPlayerScoreWithId(hitByRoket.getSpawnedByPlayer(), 50f);
                    worldScript.updatePlayerInventoryWithId(hitByRoket.getSpawnedByPlayer(), currentCrateItemIdx);
                }
            }
            else if ((bool)hitByPlayer)
            {
                worldScript.setPlayerCrateScoreWithId(hitByPlayer.playerID, 1f);
            }

            bSuccess = 0;
            successCount++;
            bHasCrateEnabled = 0;
            if (!isCrateFake)
            {
                if ((bool)currentCrateItemObj)
                {
                    if ((bool)currentCrateItemObj.GetComponent<Renderer>())
                    {
                        currentCrateItemObj.GetComponent<Renderer>().enabled = true;
                    }

                    currentCrateItemObj.transform.parent = transform;
                }

                if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && worldScript.tutorial.m_instructions[12].m_bHasInstructionAvilable)
                {
                    worldScript.tutorial.m_instructions[12].m_bHasInstructionCarriedOut = true;
                    switch (currentCrateItemIdx)
                    {
                        case 0:
                            worldScript.tutorial.m_instructions[12].m_strResponse = worldScript.tutorial.m_instructions[12].m_strGranedResponse;
                            break;
                        case 1:
                            worldScript.tutorial.m_instructions[12].m_strResponse = worldScript.tutorial.m_instructions[12].m_strShotGunResponse;
                            break;
                        case 2:
                            worldScript.tutorial.m_instructions[12].m_strResponse = worldScript.tutorial.m_instructions[12].m_strAirRaiderResponse;
                            break;
                        case 4:
                            worldScript.tutorial.m_instructions[12].m_strResponse = worldScript.tutorial.m_instructions[12].m_strRoketLuncherResponse;
                            break;
                    }

                    worldScript.tutorial.m_instructions[12].m_powerTypeColleted = currentCrateItemIdx + 2;
                    worldScript.tutorial.changeState();
                }
            }

            GetComponent<Animation>().enabled = true;
            GetComponent<Animation>().Play();
            bStartTimer = 1;
            delayCount = 100;
        }

        if (bStartTimer != 0)
        {
            delayCount--;
            if (delayCount < 0)
            {
                bStartTimer = 0;
                transform.localScale = new Vector3(0f, 0f, 0f);
                enabled = false;
                UnityEngine.Object.Destroy(gameObject);
            }
        }
    }

    public virtual void Main()
    {
    }

    public CrateHit()
    {
        bBuildCrateItemOnce = true;
        bStopTimer = 1;
        bHasCrateEnabled = 1;
        isCrateFake = true;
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
