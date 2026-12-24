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
public class AiNPC : MonoBehaviour
{
    private int bHasAiInitialsied;

    private int bHasPlayerEnabled;

    private BallPadScript spawnpad;

    private int curWayPoint;

    private GameWorld worldScript;

    private GameObject arrow;

    private GameObject ground;

    private GameObject ball;

    private GameObject idText;

    private TextMesh tm;

    private Projector shadowpoj;

    private LineRenderer lineShootDirIndicator;

    private float lineLength;

    private Vector3 vecTriggerEntry;

    private Vector3 vecTriggerExit;

    private rotateAroundCam engine1;

    private rotateAroundCam engine2;

    private rotateAroundCam engine3;

    private rotateAroundCam engine4;

    private rotateAroundCam engine5;

    private rotateAroundCam engine6;

    private rotateAroundCam currentEngine;

    public int playerID;

    private int AI_STATE_SCORE;

    private int AI_STATE_ATTACK;

    private int AI_STATE_EVADE;

    private int AI_STATE_POWERUPS;

    private int AI_STATE_IDLE;

    private int curAiState;

    private int AI_THREAT_SAFE;

    private int AI_THREAT_NOT_SAFE;

    private int AI_FROSTRATION_THRESHOLD;

    private int AI_POWER_AVERAGE;

    private int AI_SCORE_AVERAGE;

    private int AI_WANT_THRESHOLD;

    private int AI_HURT_THRESHOLD;

    private int AiOpponentThreatOrientation;

    private int AiFrostrationLevel;

    private int AiPowerLevel;

    private int AiHurtLevel;

    private int AiWantLevel;

    private float speed;

    private int currentWayPoint;

    private bool loop;

    private Vector3 velocity;

    private int tergetClearHitLayers;

    private bool isFinalScoreTerget;

    private int tergetCount;

    private RingHit[] scoreTergetScriptList;

    public Transform[] ScoreTergetList;

    public float[] ScoreTergetDistList;

    public Transform currentScoreActiveTerget;

    public Transform currentScoreAlternateTerget;

    public Transform ScoreTergetFinal;

    private Transform tergetLocked;

    private Vector3 tergetLockedForwardVec;

    private float tergetAcelarationDistance;

    private float tergetLockedDistance;

    private float tergetCurrentDistance;

    private AiNPC[] tergetOpponentScriptList;

    private Transform[] tergetOpponentTransformList;

    private Transform[] tergetOpponentTransformListSorted;

    private float[] tergetOpponentDistListSorted;

    private Transform currentActiveTergetOpponent;

    private AiMovePoint[] tergetWayPointScriptList;

    private AiMovePoint[] tergetWayPointScriptListSorted;

    private AiMovePoint currentActiveWayPointScript;

    private float[] tergetWayPointDistListSorted;

    private Transform currentActiveTergetWayPoint;

    private int tergetWayPointCount;

    private bool bFoundNearest;

    public GameObject shotGunPrefav;

    private GameObject powerShotGun;

    private bool showingGunIcon;

    private Vector3 shotGunForwardVec;

    public GameObject roketLuncherPrefav;

    private GameObject powerRoketLuncher;

    private bool showingRoketLuncherIcon;

    private Vector3 roketLuncherForwardVec;

    public roketScript roketPrefav;

    private roketScript powerRoket;

    private bool showingRoketIcon;

    private Vector3 roketForwardVec;

    public GameObject machineGunPrefav;

    private GameObject powerMachineGun;

    private bool showingMachineGunIcon;

    private Vector3 machineGunForwardVec;

    public GameObject granedPrefav;

    private GameObject powerGraned;

    private bool showingGranedIcon;

    private Vector3 granedForwardVec;

    public airStrike airStrikePrefab;

    private airStrike poweraAirStrike;

    private bool showingAirStrikeIcon;

    private Vector3 airStrikeForwardVec;

    private int intBallInBound;

    private Vector3 vecBoundMax;

    private Vector3 vecBoundMin;

    private float raycastRange;

    private Vector3 gunFireTergetVec;

    private float gunRotateTimeOut;

    private float gunRotateTimeOutCount;

    private float gunRotateDt;

    private bool bGunHasTerget;

    private float removeFlareTimeOut;

    private float removeFlareTimeOutCount;

    private bool bShowGunFlare;

    private Transform[] tergetInViewVolumeList;

    private Transform[] tergetHitList;

    private float[] tergetHitDistList;

    private Transform currentActiveHitTerget;

    private Vector3 ray1;

    private Vector3 ray2;

    private Vector3 hitray;

    private int GUI_INSTRUCTION_GO_THROUGH_HOOP;

    private int GUI_INSTRUCTION_YOU_ARE_LOSING;

    private int GUI_INSTRUCTION_YOU_WON;

    private int GUI_INSTRUCTION_GO_FOR_HOLE;

    private float velocityDecay;

    private int velocityDecayTimerCountMaxVal;

    private int velocityDecayTimerCount;

    private bool velocityDecayEnable;

    private bool startedMoving;

    private float minStopTime;

    private bool hasHitGround;

    private AiNPC hitByPlayer;

    private roketScript hitByRoket;

    private GranedScript hitByGraned;

    private airStrike hitByAirStrike;

    private bool bIsWinner;

    private bool bPerformCameraEaseIn;

    private float radius;

    private float power;

    public int k;

    private float raycastStartRange;

    private float raycastEndRange;

    private Vector3 debugpos;

    private Vector3 debugvec;

    public int p;

    private int testint;

    public virtual void setPlayerWinner(bool bWinner)
    {
        bIsWinner = bWinner;
    }

    public virtual bool isWinner()
    {
        return bIsWinner;
    }

    public virtual void setSpwanPad(BallPadScript pad)
    {
        spawnpad = pad;
    }

    public virtual BallPadScript getSpwanPad()
    {
        return spawnpad;
    }

    public virtual void setMinStopTime(float stime)
    {
        minStopTime = stime;
    }

    public virtual void isHitInViewVolumedebugView()
    {
    }

    public virtual void playerToHitTergetdebugView()
    {
    }

    public virtual void performVelocityDecayTimeOut()
    {
        if (velocityDecayEnable)
        {
            if (velocityDecayTimerCount > 0)
            {
                velocityDecayTimerCount--;
            }
            else
            {
                velocityDecayEnable = false;
            }
        }
    }

    public virtual void performRemoveFlareTimeOut()
    {
        if (bShowGunFlare)
        {
            if (!(removeFlareTimeOutCount <= 0f))
            {
                removeFlareTimeOutCount -= 1f;
                return;
            }

            bShowGunFlare = false;
            showGunFlare(bshow: false);
        }
    }

    public virtual void showGunFlare(bool bshow)
    {
        if (bshow)
        {
            removeFlareTimeOutCount = removeFlareTimeOut;
        }
        else
        {
            removeFlareTimeOutCount = 0f;
        }

        bShowGunFlare = bshow;
        if (showingGunIcon || (bool)powerShotGun)
        {

            foreach (Transform gunFlare  in powerShotGun.transform)
            {
                gunFlare.GetComponent< Renderer > ().enabled = bshow;
            }


        }
        else
        {
            if (!powerRoketLuncher)
            {
                return;
            }

            foreach (Transform roketFlaer  in powerRoketLuncher.transform)
            {
                roketFlaer.gameObject.SetActive(bshow);
            }
        }
    }

    public virtual void enableVelocityDecay(bool bEnable)
    {
        if (bEnable)
        {
            velocityDecayEnable = true;
            velocityDecayTimerCount = velocityDecayTimerCountMaxVal;
        }
        else
        {
            velocityDecayEnable = false;
            velocityDecayTimerCount = 0;
        }
    }

    public virtual void performAirRaid(Vector3 pos3d)
    {
        airStrikePrefab.gameObject.SetActive(true);
        airStrike airStrike2 = (airStrike)UnityEngine.Object.Instantiate((UnityEngine.Object)airStrikePrefab, pos3d, Quaternion.identity);
        airStrike2.enabled = true;
        airStrike2.setSpawnedByPlayer(playerID);
        airStrikePrefab.gameObject.SetActive(false);
        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        airStrike2.transform.parent = generelLevelScript.transform;
    }

    public virtual void throwGranedAt(Vector3 pos3d)
    {
        Vector3 vector = default(Vector3);
        vector = transform.position;
        vector.y += 1f;
        gunFireTergetVec = pos3d - vector;
        granedForwardVec = gunFireTergetVec.normalized;
        gunFireTergetVec.y = 0.15f;
        gunFireTergetVec.x *= 75f;
        gunFireTergetVec.y *= 200f;
        gunFireTergetVec.z *= 75f;
        granedPrefav.SetActive(true);
        powerGraned = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)granedPrefav, vector, Quaternion.identity);
        powerGraned.GetComponent<Renderer>().enabled = true;
        showingGranedIcon = true;
        granedPrefav.SetActive(false);
        GranedScript granedScript = (GranedScript)powerGraned.GetComponent(typeof(GranedScript));
        granedScript.enabled = true;
        powerGraned.GetComponent<Renderer>().enabled = true;
        if ((bool)powerGraned.GetComponent<Rigidbody>())
        {
            powerGraned.GetComponent<Rigidbody>().isKinematic = false;
            powerGraned.GetComponent<Rigidbody>().useGravity = true;
            powerGraned.GetComponent<Rigidbody>().AddForce(gunFireTergetVec);
            powerGraned.GetComponent<Rigidbody>().AddTorque(gunFireTergetVec);
            granedScript.setSpawnedByPlayer(playerID);
        }

        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        powerGraned.transform.parent = generelLevelScript.transform;
    }

    public virtual void showRoket(Vector3 pos3d, Vector3 forwardVec, float power, bool asBullete)
    {
        pos3d.y += 0.25f;
        roketPrefav.gameObject.SetActive(true);
        foreach (Transform roket in roketPrefav.transform)
        {
            roket.gameObject.SetActive(true);
        }

        powerRoket = (roketScript)UnityEngine.Object.Instantiate((UnityEngine.Object)roketPrefav, pos3d, Quaternion.identity);
        powerRoket.GetComponent<Renderer>().enabled = true;
        showingRoketIcon = true;
        roketForwardVec = forwardVec;
        powerRoket.transform.up = forwardVec;
        if ((bool)powerRoket.GetComponent<Rigidbody>())
        {
            roketScript roketScript2 = (roketScript)powerRoket.GetComponent(typeof(roketScript));
            powerRoket.GetComponent<Rigidbody>().AddForce(forwardVec * power);
            roketScript2.setSpawnedByPlayer(playerID);
            roketScript2.setRoketAsBullete(asBullete);
            roketScript2.setFirePosition(pos3d);
            roketScript2.enabled = true;
        }

        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        powerRoket.transform.parent = generelLevelScript.transform;
        showGunFlare(bshow: true);
        roketPrefav.gameObject.SetActive(false);
        foreach (Transform  roket in roketPrefav.transform)
        {
            roket.gameObject.SetActive(false);
        }
    }

    public virtual bool isHitInViewVolume(Collider hit)
    {
        bool result = false;
        Vector3 from = hit.gameObject.transform.position - Camera.main.transform.position;
        float num = Vector3.Angle(from, gunFireTergetVec);
        if (!(num >= 25f))
        {
            ray1 = from.normalized;
            ray2 = Camera.main.transform.forward.normalized;
            result = true;
        }

        return result;
    }

    public virtual void lunchRoketAt(Vector3 pos3d)
    {
        Vector3 vector = pos3d - transform.position;
        vector.y = 0f;
        gunFireTergetVec = vector.normalized;
        gunRotateTimeOutCount = gunRotateTimeOut;
        gunRotateDt = 0.1f;
        showRoket(transform.position + gunFireTergetVec * 1f, gunFireTergetVec, 1150f, asBullete: true);
    }

    public virtual void shotRayAt()
    {
    }

    public virtual void shotFireAtv2(Vector3 pos3d)
    {
        RaycastHit hitInfo = default(RaycastHit);
        int layer = gameObject.layer;
        int num = 2;
        int layerMask = ~((1 << num) | (1 << layer));
        AiNPC aiNPC = null;
        Vector3 vector = pos3d - transform.position;
        vector.y = 0f;
        if (Physics.Raycast(transform.position, vector.normalized, out hitInfo, vector.magnitude, layerMask))
        {
        }

        if ((bool)hitInfo.collider)
        {
            aiNPC = (AiNPC)hitInfo.collider.gameObject.GetComponent(typeof(AiNPC));
            if ((bool)aiNPC)
            {
                Vector3 vector2 = hitInfo.collider.gameObject.transform.position - transform.position;
                vector2.y = 0f;
                gunFireTergetVec = vector2.normalized;
                gunRotateTimeOutCount = gunRotateTimeOut;
                gunRotateDt = 0.25f;
                hitInfo.collider.gameObject.GetComponent<Rigidbody>().AddForce(gunFireTergetVec * (1f / vector2.magnitude) * 1500f);
            }
        }
    }

    public virtual void shotFireAt(Vector3 pos3d)
    {
        Vector3 vector = pos3d - transform.position;
        vector.y = 0f;
        gunFireTergetVec = vector.normalized;
        gunRotateTimeOutCount = gunRotateTimeOut;
        gunRotateDt = 0.25f;
        if (showingGunIcon || showingMachineGunIcon)
        {
            RaycastHit hitInfo = default(RaycastHit);
            int layer = gameObject.layer;
            int num = 2;
            int layerMask = ~((1 << num) | (1 << layer));
            Collider[] array = null;
            float num2 = 15f;
            Vector3 origin = transform.position + gunFireTergetVec * 0.1f;
            debugvec = gunFireTergetVec * num2;
            if (!Physics.Raycast(origin, gunFireTergetVec, out hitInfo, num2, layerMask))
            {
                return;
            }

            Collider collider = hitInfo.collider;
            MonoBehaviour.print("Gun hits:" + collider.name);
            CrateHit crateHit = (CrateHit)collider.gameObject.GetComponent(typeof(CrateHit));
            AiNPC aiNPC = (AiNPC)collider.gameObject.GetComponent(typeof(AiNPC));
            int num3 = playerID;
            if ((bool)crateHit)
            {
                crateHit.OnExplotionShockWaveHit(worldScript.getLevelBall(playerID));
                if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && worldScript.tutorial.m_instructions[30].m_bHasInstructionAvilable)
                {
                    worldScript.tutorial.m_instructions[30].m_bHasInstructionCarriedOut = true;
                    worldScript.tutorial.changeState();
                    worldScript.disselectTrainerInventory();
                }
            }
            else if ((bool)aiNPC && aiNPC.playerID != playerID)
            {
                if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING && worldScript.tutorial.m_instructions[30].m_bHasInstructionAvilable)
                {
                    worldScript.tutorial.m_instructions[30].m_bHasInstructionCarriedOut = true;
                    worldScript.tutorial.changeState();
                    worldScript.disselectTrainerInventory();
                }

                worldScript.setPlayerScoreWithId(playerID, 50f);
            }

            if ((bool)collider.GetComponent<Rigidbody>())
            {
                collider.GetComponent<Rigidbody>().AddForce(vector * 50f);
                collider.GetComponent<Rigidbody>().AddExplosionForce(power, pos3d, radius, 100f);
            }

            showGunFlare(bshow: true);
        }
        else
        {
            showRoket(transform.position + gunFireTergetVec * 1f, gunFireTergetVec, 8150f, asBullete: true);
        }
    }

    public virtual void OnExplotionShockWaveHit()
    {
        worldScript.setPlayerScoreWithId(playerID, 50f);
    }

    public virtual void initLuncherFireVec()
    {
        gunFireTergetVec = Camera.main.transform.forward;
        gunFireTergetVec = gunFireTergetVec.normalized;
    }

    public virtual void showGunIcon()
    {
        Vector3 position = this.transform.position;
        position.y += 0.25f;
        if (showingGunIcon)
        {
            return;
        }

        initLuncherFireVec();
        if ((bool)powerShotGun)
        {
            UnityEngine.Object.Destroy(powerShotGun);
            showingGunIcon = false;
        }

        shotGunPrefav.SetActive(true);
        foreach (Transform shot in shotGunPrefav.transform)
        {
            shot.gameObject.SetActive(true);
        }

        powerShotGun = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)shotGunPrefav, position, Quaternion.identity);
        powerShotGun.GetComponent<Renderer>().enabled = true;
        showingGunIcon = true;
        showGunFlare(bshow: false);
        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        powerShotGun.transform.parent = generelLevelScript.transform;
        shotGunPrefav.SetActive(false);


        foreach (Transform shot in shotGunPrefav.transform)
        {
            shot.gameObject.SetActive(false);
        }
    }

    public virtual void hideGunIcon()
    {
        if (showingGunIcon && (bool)powerShotGun)
        {
            UnityEngine.Object.Destroy(powerShotGun);
            showingGunIcon = false;
        }
    }

    public virtual void showRoketLuncherIcon()
    {
        Vector3 position = this.transform.position;
        position.y += 0.25f;
        if (showingRoketLuncherIcon)
        {
            return;
        }

        initLuncherFireVec();
        roketLuncherPrefav.SetActive(true);

        foreach (Transform roketLuncher in roketLuncherPrefav.transform)
        {
            roketLuncher.gameObject.SetActive(true);
        }

        powerRoketLuncher = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)roketLuncherPrefav, position, Quaternion.identity);
        powerRoketLuncher.GetComponent<Renderer>().enabled = true;
        showingRoketLuncherIcon = true;
        showGunFlare(bshow: false);
        GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
        powerRoketLuncher.transform.parent = generelLevelScript.transform;
        roketLuncherPrefav.SetActive(false);

        foreach (Transform roketLuncher in roketLuncherPrefav.transform)
        {
            roketLuncher.gameObject.SetActive(false);
        }
    }

    public virtual void hideRoketLuncherIcon()
    {
        if (showingRoketLuncherIcon && (bool)powerRoketLuncher)
        {
            UnityEngine.Object.Destroy(powerRoketLuncher);
            showingRoketLuncherIcon = false;
        }
    }

    public virtual void showMachineGunIcon()
    {
        Vector3 position = transform.position;
        position.y += 0.25f;
        if (!showingMachineGunIcon)
        {
            initLuncherFireVec();
            machineGunPrefav.SetActive(true);
            powerMachineGun = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)machineGunPrefav, position, Quaternion.identity);
            powerMachineGun.GetComponent<Renderer>().enabled = true;
            showingMachineGunIcon = true;
            machineGunPrefav.SetActive(false);
            GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));
            powerMachineGun.transform.parent = generelLevelScript.transform;
        }
    }

    public virtual void hideMachineGunIcon()
    {
        if (showingMachineGunIcon && (bool)powerMachineGun)
        {
            UnityEngine.Object.Destroy(powerMachineGun);
            showingMachineGunIcon = false;
        }
    }

    public virtual void initTergetList(int count)
    {
        scoreTergetScriptList = new RingHit[count];
        ScoreTergetList = new Transform[count];
        ScoreTergetDistList = new float[count];
    }

    public virtual void initOpponentList()
    {
        int num = 0;
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        tergetOpponentScriptList = new AiNPC[6];
        tergetOpponentTransformList = new Transform[6];
        tergetOpponentTransformListSorted = new Transform[6];
        tergetOpponentDistListSorted = new float[6];
        for (int i = 0; i < 6; i++)
        {
            if (i + 1 != playerID)
            {
                tergetOpponentScriptList[num] = (AiNPC)worldScript.getLevelBall(i + 1).GetComponent(typeof(AiNPC));
                tergetOpponentTransformList[num] = worldScript.getLevelBall(i + 1).transform;
            }
        }
    }

    public virtual int updateTergetOpponentList()
    {
        int num = 0;
        for (int i = 0; i < 6; i++)
        {
            if ((bool)tergetOpponentScriptList[i] && tergetOpponentScriptList[i].enabled)
            {
                tergetOpponentTransformListSorted[num] = tergetOpponentTransformList[i];
                num++;
            }
        }

        if (num != 0)
        {
            for (int j = 0; j < num; j++)
            {
                tergetOpponentDistListSorted[j] = (this.transform.position - tergetOpponentTransformListSorted[j].position).magnitude;
            }

            for (int k = 1; k <= num; k++)
            {
                for (int l = 0; l < num - k; l++)
                {
                    if (!(tergetOpponentDistListSorted[l] <= tergetOpponentDistListSorted[l + 1]))
                    {
                        int num2 = (int)tergetOpponentDistListSorted[l];
                        tergetOpponentDistListSorted[l] = tergetOpponentDistListSorted[l + 1];
                        tergetOpponentDistListSorted[l + 1] = num2;
                        Transform transform = tergetOpponentTransformListSorted[l];
                        tergetOpponentTransformListSorted[l] = tergetOpponentTransformListSorted[l + 1];
                        tergetOpponentTransformListSorted[l + 1] = transform;
                    }
                }
            }

            currentActiveTergetOpponent = tergetOpponentTransformListSorted[0];
        }

        return 0;
    }

    public virtual void initPowerupsList()
    {
    }

    public virtual int isPlayerAi()
    {
        return bHasAiInitialsied;
    }

    public virtual void setTriggerEntry(Vector3 vec)
    {
        vecTriggerEntry = vec;
    }

    public virtual void setTRiggerExit(Vector3 vec)
    {
        vecTriggerExit = vec;
    }

    public virtual Vector3 getTriggerEntry()
    {
        return vecTriggerEntry;
    }

    public virtual Vector3 getTRiggerExit()
    {
        return vecTriggerExit;
    }

    public virtual void setShadowProjector(Projector proj)
    {
        shadowpoj = proj;
    }

    public virtual Projector getShadowProjector()
    {
        return shadowpoj;
    }

    public virtual void setPlayerID(int  playerId)
    {
        playerID = playerId;
    }

    public virtual int getPlayerID()
    {
        return playerID;
    }

    public virtual void setLevelBounds(Vector3 maxBound, Vector3 minBound)
    {
        vecBoundMax = vecBoundMax;
        vecBoundMin = minBound;
    }

    public virtual void initAi()
    {
        bHasAiInitialsied = 1;
    }

    public virtual void resetAi()
    {
        bHasAiInitialsied = 0;
    }

    public virtual void activate()
    {
        enabled = true;
        gameObject.SetActive(true);
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    public virtual void deactivate()
    {
        enabled = false;
        gameObject.SetActive(false);

        foreach (Transform child in transform)
        {
            if (child.GetComponent<Rigidbody> ())
            {
                if (!child.GetComponent<Rigidbody> ().isKinematic)
                {
                  child.GetComponent<Rigidbody> ().velocity =  Vector3.zero;
                }
            }

            child.gameObject.SetActive(false);
        }
    }

    public virtual void OnDisable()
    {
        hideGunIcon();
        hideRoketLuncherIcon();
        hideMachineGunIcon();
        if (!shadowpoj)
        {
        }
    }

    public virtual void OnEnable()
    {
    }

    public virtual void Awake()
    {
        int num = 30;
        int num2 = 1;
        int layer = gameObject.layer;
        int num3 = 2;
        tergetClearHitLayers = ~((1 << num3) | (1 << layer) | (1 << num) | (1 << num2));
        if ((bool)GetComponent<Renderer>())
        {
            GetComponent<Renderer>().enabled = false;
        }

        tergetInViewVolumeList = new Transform[8];
        tergetHitList = new Transform[8];
        tergetHitDistList = new float[8];
        shotGunPrefav.SetActive(false);
        foreach (Transform shot in shotGunPrefav.transform)
        {
            shot.gameObject.SetActive(false);
        }

        roketLuncherPrefav.SetActive(false);
        foreach (Transform roketLuncher in roketLuncherPrefav.transform)
        {
            roketLuncher.gameObject.SetActive(false);
        }

        roketPrefav.gameObject.SetActive(false);
        foreach (Transform roket  in roketPrefav.transform)
        {
            roket.gameObject.SetActive(false);
        }

        machineGunPrefav.SetActive(false);
        granedPrefav.SetActive(false);
        airStrikePrefab.gameObject.SetActive(false);
        if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)
        {
            GetComponent<Renderer>().material.shader = Shader.Find("iPhone/Vertex Colored");
            Color color = GetComponent<Renderer>().material.GetColor("_Color");
            GetComponent<Renderer>().material.SetColor("_Emission", color * 0.5f);
            GetComponent<Renderer>().material.SetColor("_SpecColor", Color.clear * 0f);
            GetComponent<Renderer>().material.SetFloat("_Shininess", 0.15f);
        }
    }

    public virtual void Start()
    {
    }

    public virtual void queryAiOpponentOrientation()
    {
        Vector3 vector = default(Vector3);
        for (int i = 0; i < 6; i++)
        {
            if (i + 1 == playerID)
            {
                continue;
            }

            switch (i + 1)
            {
                case 1:
                    if ((bool)engine1)
                    {
                        vector = engine1.getPlayerForward();
                    }

                    break;
                case 2:
                    if ((bool)engine2)
                    {
                        vector = engine2.getPlayerForward();
                    }

                    break;
                case 3:
                    if ((bool)engine3)
                    {
                        vector = engine3.getPlayerForward();
                    }

                    break;
                case 4:
                    if ((bool)engine4)
                    {
                        vector = engine4.getPlayerForward();
                    }

                    break;
                case 5:
                    if ((bool)engine5)
                    {
                        vector = engine5.getPlayerForward();
                    }

                    break;
                case 6:
                    if ((bool)engine6)
                    {
                        vector = engine6.getPlayerForward();
                    }

                    break;
            }
        }
    }

    public virtual void queryAiParam()
    {
        if (AiWantLevel > AI_WANT_THRESHOLD)
        {
            queryAiOpponentOrientation();
        }
    }

    public virtual void doStateTransition()
    {
    }

    public virtual void performAiMove(Vector3 vecForward)
    {
        if (!this)
        {
            return;
        }

        currentEngine = worldScript.getGameEngine(playerID);
        if (!currentEngine.getPlayerMove() && (bool)GetComponent<Rigidbody>())
        {
            GetComponent<Rigidbody>().freezeRotation = false;
            if ((bool)GetComponent<Rigidbody>())
            {
                GetComponent<Rigidbody>().AddForce(vecForward);
            }

            currentEngine.setPlayerMove(bPerformMove: true);
            velocityDecayEnable = true;
            velocityDecayTimerCount = velocityDecayTimerCountMaxVal;
        }
    }

    public virtual void debug()
    {
        if (!(tergetCurrentDistance >= tergetLockedDistance))
        {
            Debug.DrawRay(transform.position, debugvec, Color.red);
        }
        else
        {
            Debug.DrawRay(transform.position, debugvec, Color.white);
        }
    }

    public virtual bool isTergetClear(Transform src, Transform dest)
    {
        bool result = false;
        if (!Physics.Linecast(transform.position, new Vector3(dest.position.x, src.position.y, dest.position.z), tergetClearHitLayers))
        {
            result = true;
        }

        return result;
    }

    public virtual int updateAlternateTergetList()
    {
        int result = 0;
        if (currentWayPoint < tergetCount - 1)
        {
            currentScoreAlternateTerget = ScoreTergetList[currentWayPoint];
            currentWayPoint++;
        }
        else
        {
            currentWayPoint = 0;
        }

        return result;
    }

    public virtual void initWayPointList()
    {
        foreach (Transform waypoint in transform.parent)
        {
            AiMovePoint isWayPoint  = waypoint.GetComponent<AiMovePoint>();
            if (isWayPoint)
            {
                tergetWayPointCount = tergetWayPointCount + 1;
            }
        }

        tergetWayPointScriptList = new AiMovePoint[tergetWayPointCount];
        tergetWayPointScriptListSorted = new AiMovePoint[tergetWayPointCount];
        tergetWayPointDistListSorted = new float[tergetWayPointCount];
        int j = 0;
        foreach (Transform _waypoint  in transform.parent)
        {
            var _isWayPoint = _waypoint.GetComponent<AiMovePoint>();
            if (_isWayPoint)
            {
                tergetWayPointScriptList[j] = _isWayPoint;
                //tergetWayPointTransformList[j] = _isWayPoint.gameObject.transform;
                //print("tergetWayPointTransform:" + tergetWayPointScriptList[j].gameObject.name); 

                j++;
            }
        }
    }

    public virtual void findNearestWayPointAsTerget()
    {
        int num = 0;
        for (int i = 0; i < tergetWayPointCount; i++)
        {
            if (isTergetClear(transform, tergetWayPointScriptList[i].transform))
            {
                tergetWayPointDistListSorted[num] = (tergetWayPointScriptList[i].gameObject.transform.position - transform.position).magnitude;
                tergetWayPointScriptListSorted[num] = tergetWayPointScriptList[i];
                num++;
            }
        }

        for (int j = 1; j <= num; j++)
        {
            for (int k = 0; k < num - j; k++)
            {
                if (!(tergetWayPointDistListSorted[k] <= tergetWayPointDistListSorted[k + 1]))
                {
                    float num2 = tergetWayPointDistListSorted[k];
                    tergetWayPointDistListSorted[k] = tergetWayPointDistListSorted[k + 1];
                    tergetWayPointDistListSorted[k + 1] = num2;
                    AiMovePoint aiMovePoint = tergetWayPointScriptListSorted[k];
                    tergetWayPointScriptListSorted[k] = tergetWayPointScriptListSorted[k + 1];
                    tergetWayPointScriptListSorted[k + 1] = aiMovePoint;
                }
            }
        }

        tergetCurrentDistance = tergetWayPointDistListSorted[0];
        currentActiveWayPointScript = tergetWayPointScriptListSorted[0];
    }

    public virtual bool canSetHitWayPoint()
    {
        return bFoundNearest;
    }

    public virtual void setHitWayPoint(AiMovePoint wayPointScript)
    {
        if ((bool)wayPointScript)
        {
            currentActiveWayPointScript = wayPointScript;
        }
    }

    public virtual void followWayPoint()
    {
        if ((bool)currentActiveWayPointScript)
        {
            tergetCurrentDistance = (currentActiveWayPointScript.transform.position - transform.position).magnitude;
            if (!(tergetCurrentDistance <= tergetLockedDistance))
            {
                currentScoreActiveTerget = currentActiveWayPointScript.transform;
                tergetLockedForwardVec = currentScoreActiveTerget.position - transform.position;
                debugvec = tergetLockedForwardVec;
            }
            else if ((bool)currentScoreActiveTerget)
            {
                debugvec = currentScoreActiveTerget.transform.position + tergetLockedForwardVec.normalized - transform.position;
                debugvec.y = 0f;
            }
        }
    }

    public virtual int updateScoreTergetList()
    {
        int result;
        if (isFinalScoreTerget)
        {
            result = 0;
        }
        else
        {
            int num = 0;
            for (int i = 0; i < tergetCount; i++)
            {
                if (scoreTergetScriptList[i].getSucessCount() == 0 && isTergetClear(this.transform, scoreTergetScriptList[i].transform))
                {
                    ScoreTergetList[num] = scoreTergetScriptList[i].transform;
                    num++;
                }
            }

            if (num != 0)
            {
                for (int j = 0; j < num; j++)
                {
                    ScoreTergetDistList[j] = (ScoreTergetList[j].position - this.transform.position).magnitude;
                }

                for (int k = 1; k <= num; k++)
                {
                    for (int l = 0; l < num - k; l++)
                    {
                        if (!(ScoreTergetDistList[l] <= ScoreTergetDistList[l + 1]))
                        {
                            float num2 = ScoreTergetDistList[l];
                            ScoreTergetDistList[l] = ScoreTergetDistList[l + 1];
                            ScoreTergetDistList[l + 1] = num2;
                            Transform transform = ScoreTergetList[l];
                            ScoreTergetList[l] = ScoreTergetList[l + 1];
                            ScoreTergetList[l + 1] = transform;
                        }
                    }
                }
            }
            else
            {
                GoalCapCollision goalCapCollision = (GoalCapCollision)ScoreTergetFinal.GetComponent(typeof(GoalCapCollision));
                if (!goalCapCollision.bHasCapEnabled)
                {
                    isFinalScoreTerget = true;
                }
                else
                {
                    isFinalScoreTerget = false;
                }
            }

            result = num;
        }

        return result;
    }

    public virtual void doAiScore()
    {
        tergetCurrentDistance = ScoreTergetDistList[0];
        if (!(tergetCurrentDistance <= tergetLockedDistance))
        {
            currentScoreActiveTerget = ScoreTergetList[0];
            tergetLockedForwardVec = currentScoreActiveTerget.position - transform.position;
            if (!(tergetCurrentDistance <= tergetAcelarationDistance))
            {
                tergetLockedForwardVec = tergetLockedForwardVec.normalized * 4f;
            }

            debugvec = tergetLockedForwardVec;
        }
        else if ((bool)currentScoreActiveTerget)
        {
            debugvec = currentScoreActiveTerget.transform.position + tergetLockedForwardVec.normalized - transform.position;
            debugvec.y = 0f;
            debugvec *= 4f;
        }

        if ((bool)currentScoreActiveTerget)
        {
            performAiMove(debugvec * 25f);
        }
    }

    public virtual bool doFinalScore()
    {
        bool result = false;
        if (isFinalScoreTerget && (bool)ScoreTergetFinal && (bool)this && isTergetClear(transform, ScoreTergetFinal.transform))
        {
            tergetCurrentDistance = (ScoreTergetFinal.transform.position - transform.position).magnitude;
            if (!(tergetCurrentDistance <= tergetLockedDistance))
            {
                currentScoreActiveTerget = ScoreTergetFinal;
                tergetLockedForwardVec = currentScoreActiveTerget.position - transform.position;
                if (!(tergetCurrentDistance <= tergetAcelarationDistance))
                {
                    tergetLockedForwardVec = tergetLockedForwardVec.normalized * 4f;
                }

                debugvec = tergetLockedForwardVec * 6f;
            }
            else if ((bool)currentScoreActiveTerget)
            {
                debugvec = currentScoreActiveTerget.transform.position + tergetLockedForwardVec.normalized - transform.position;
                debugvec.y = 0f;
                debugvec *= 2f;
            }

            performAiMove(debugvec * 15f);
            result = true;
        }

        return result;
    }

    public virtual void doAiWayPoint()
    {
        if ((bool)currentScoreActiveTerget)
        {
            performAiMove(debugvec.normalized * 250f);
        }
    }

    public virtual void updateAi()
    {
        if (bHasAiInitialsied == 0 || bHasPlayerEnabled == 0)
        {
            return;
        }

        if (updateScoreTergetList() == 0)
        {
            if (!doFinalScore() && tergetWayPointCount != 0)
            {
                if (!bFoundNearest)
                {
                    findNearestWayPointAsTerget();
                    followWayPoint();
                    bFoundNearest = true;
                }
                else
                {
                    followWayPoint();
                }

                doAiWayPoint();
            }
        }
        else
        {
            doAiScore();
            bFoundNearest = false;
        }
    }

    public virtual int hasAiInitialsied()
    {
        return bHasAiInitialsied;
    }

    public virtual void enablePlayer(int enable)
    {
        if (enable > 0)
        {
            if ((bool)GetComponent<Renderer>())
            {
                GetComponent<Renderer>().enabled = true;
            }
        }
        else if ((bool)GetComponent<Renderer>())
        {
            GetComponent<Renderer>().enabled = false;
        }

        bHasPlayerEnabled = enable;
    }

    public virtual void initPlayer()
    {
        enablePlayer(1);
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        ground = worldScript.getLevelGround();
        foreach (Transform ring  in ground.transform)
        {

            var isRingTrig = ring.GetComponent<RingHit>();
            if (isRingTrig)
            {
                tergetCount++;
            }
        }

        initTergetList(tergetCount);
        int num = 0;
        foreach (Transform hoop   in ground.transform)
        {
            var isRingTrig = hoop.GetComponent<RingHit>();
            if (isRingTrig)
            {
                //print(" ai creating terget:"+ hoop.name);
                scoreTergetScriptList[num] = isRingTrig;
                num++;

            }
        }

        for (num = 0; num < 6; num++)
        {
            if (num + 1 == playerID)
            {
                currentEngine = worldScript.getGameEngine(playerID);
                continue;
            }

            switch (num + 1)
            {
                case 1:
                    engine1 = worldScript.getGameEngine(1);
                    break;
                case 2:
                    engine2 = worldScript.getGameEngine(2);
                    break;
                case 3:
                    engine3 = worldScript.getGameEngine(3);
                    break;
                case 4:
                    engine4 = worldScript.getGameEngine(4);
                    break;
                case 5:
                    engine5 = worldScript.getGameEngine(5);
                    break;
                case 6:
                    engine6 = worldScript.getGameEngine(6);
                    break;
            }
        }

        ScoreTergetFinal = worldScript.getLevelGround().transform.Find("cap");
        initOpponentList();
        initWayPointList();
    }

    public virtual void FixedUpdate()
    {
        if (bHasPlayerEnabled != 0)
        {
            Vector3 localPosition = transform.localPosition;
            if (!(localPosition.x <= -50f) && !(localPosition.x >= 50f) && !(localPosition.z <= -50f) && !(localPosition.z >= 50f) && !(localPosition.y <= -3f) && !(localPosition.y >= 3f))
            {
                intBallInBound = 1;
            }
            else
            {
                intBallInBound = 0;
                worldScript.setPlayerScoreWithId(playerID, -50f);
                GameObject currentLevel = worldScript.GetCurrentLevel();
                GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentLevel.GetComponent(typeof(GenerelLevelScript));
                generelLevelScript.initBallSpawanLocation(playerID);
                if (hasAiInitialsied() == 0)
                {
                    CameraScript levelCameraScript = worldScript.getLevelCameraScript();
                    levelCameraScript.StartCameraEaseIn();
                }
                else
                {
                    bFoundNearest = false;
                }
            }

            if ((bool)currentEngine && currentEngine.getPlayerMove() && !(GetComponent<Rigidbody>().velocity.magnitude >= 5E-09f) && !(Time.time <= minStopTime))
            {
                startedMoving = true;
                if (hasAiInitialsied() != 0)
                {
                    worldScript.changePlayerTurn();
                }
                else
                {
                    currentEngine.setPlayerControl(enable: false);
                    currentEngine.resetCountDown();
                    bHasPlayerEnabled = 0;
                }
            }
        }

        performRemoveFlareTimeOut();
        performGunRotateTimeOut(transform.position);
        isHitInViewVolumedebugView();
        debug();
    }

    public virtual void Update()
    {
    }

    public virtual void performGunRotateTimeOut(Vector3 pos3d)
    {
        pos3d.y += 0.25f;
        if (!(gunRotateTimeOutCount <= 0f))
        {
            gunRotateTimeOutCount -= gunRotateDt;
        }
        else
        {
            if (GetComponent<Rigidbody>().velocity.x > 5E-09f || !(GetComponent<Rigidbody>().velocity.z <= 5E-09f))
            {
                gunFireTergetVec = GetComponent<Rigidbody>().velocity.normalized;
            }

            bGunHasTerget = false;
        }

        if (showingGunIcon)
        {
            shotGunForwardVec = gunFireTergetVec;
            shotGunForwardVec.y = 0f;
            powerShotGun.transform.position = pos3d - shotGunForwardVec * gunRotateTimeOutCount * 0.5f;
            powerShotGun.transform.forward = shotGunForwardVec;
        }

        if (showingRoketLuncherIcon)
        {
            roketLuncherForwardVec = gunFireTergetVec;
            roketLuncherForwardVec.y = 0f;
            powerRoketLuncher.transform.position = pos3d - roketLuncherForwardVec * gunRotateTimeOutCount * 0.5f;
            powerRoketLuncher.transform.up = roketLuncherForwardVec;
        }

        if (showingMachineGunIcon)
        {
            machineGunForwardVec = gunFireTergetVec;
            machineGunForwardVec.y = 0f;
            powerMachineGun.transform.position = pos3d - machineGunForwardVec * gunRotateTimeOutCount;
            powerMachineGun.transform.right = -machineGunForwardVec;
        }
    }

    public virtual void Main()
    {
    }

    public AiNPC()
    {
        AI_STATE_ATTACK = 1;
        AI_STATE_EVADE = 2;
        AI_STATE_POWERUPS = 3;
        AI_STATE_IDLE = 4;
        curAiState = AI_STATE_SCORE;
        AI_THREAT_NOT_SAFE = 1;
        AI_FROSTRATION_THRESHOLD = 50;
        AI_POWER_AVERAGE = 50;
        AI_SCORE_AVERAGE = 50;
        AI_WANT_THRESHOLD = 50;
        AI_HURT_THRESHOLD = 50;
        AiOpponentThreatOrientation = AI_THREAT_SAFE;
        AiWantLevel = 100;
        speed = 100f;
        loop = true;
        tergetAcelarationDistance = 5f;
        tergetLockedDistance = tergetAcelarationDistance * 0.2f;
        raycastRange = 5f;
        gunRotateTimeOut = 1f;
        removeFlareTimeOut = 5f;
        GUI_INSTRUCTION_GO_THROUGH_HOOP = 1;
        GUI_INSTRUCTION_YOU_ARE_LOSING = 3;
        GUI_INSTRUCTION_YOU_WON = 4;
        GUI_INSTRUCTION_GO_FOR_HOLE = 2;
        velocityDecay = 0.99f;
        velocityDecayTimerCountMaxVal = 500;
        velocityDecayEnable = true;
        radius = 3f;
        power = 1000f;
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
