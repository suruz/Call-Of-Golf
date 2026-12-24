#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
using UnityEngine;

[Serializable]
public class CameraScript : MonoBehaviour
{
    private float posDamping;

    private float rotationDamping;

    private GameObject target;

    private Vector3 vecDefaultTergetPosition;

    private float targetdistance;

    private Quaternion vecDfaultTergetCameraRotation;

    private Quaternion vecTergetCameraRotation;

    private Quaternion vecCurCameraRotation;

    private Vector3 vecCurCameraPosition;

    private Vector3 vecCurCameraRay;

    private float deltaDistanceMax;

    private float deltaDistance;

    private int deltaCamRotyDir;

    private float deltaCamRoty;

    private float deltaCamRotx;

    private Vector3 vecCameraEaseInEulerAngles;

    private float defultFov;

    private bool hasInitialised;

    private float equbrillumHeight;

    private float dumpVelocity;

    private float shakeStartTime;

    private float shakeStopTime;

    private float shakeInterval;

    private float invshakeInterval;

    private bool bPerformShake;

    private float twoPI;

    private float fdeg;

    private float dy;

    private float dt;

    private float f;

    private float shockWaveEnergy;

    private bool bPerformCameraEaseIn;

    private float CameraEaseInSpeed;

    private GameWorld worldScript;

    public virtual void Awake()
    {
        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        if ((bool)GetComponent<Camera>())
        {
            defultFov = GetComponent<Camera>().fieldOfView;
            GetComponent<Camera>().clearFlags = CameraClearFlags.Nothing;
            GetComponent<Camera>().depth = 0f;
            GetComponent<Camera>().cullingMask = 4096;
            GetComponent<Camera>().cullingMask = ~GetComponent<Camera>().cullingMask;
        }
    }

    public virtual void Start()
    {
    }

    public virtual float getTargetDistance()
    {
        return targetdistance;
    }

    public virtual void setTargetDistance(float distance)
    {
        targetdistance = distance;
    }

    public virtual void setCurrentCameraRotation(Quaternion rot)
    {
        vecCurCameraRotation = rot;
        vecTergetCameraRotation = vecCurCameraRotation;
        vecDefaultTergetPosition = target.transform.position;
    }

    public virtual void setTergetCameraRotation(Quaternion rot)
    {
        vecTergetCameraRotation = rot;
        vecDefaultTergetPosition = target.transform.position;
    }

    public virtual void setDefaultTergetCameraRotation(Quaternion rot)
    {
        vecDfaultTergetCameraRotation = rot;
    }

    public virtual void setDefaultTergetPosition(Vector3 vecPosition)
    {
        vecDefaultTergetPosition = vecPosition;
    }

    public virtual Vector3 getDefaultTergetPosition()
    {
        return vecDefaultTergetPosition;
    }

    public virtual void setTarget(GameObject targetObj)
    {
        target = targetObj;
        hasInitialised = true;
    }

    public virtual void setFOV(float fov)
    {
        if ((bool)GetComponent<Camera>())
        {
            if (!(fov >= defultFov))
            {
                GetComponent<Camera>().fieldOfView = defultFov;
            }
            else
            {
                GetComponent<Camera>().fieldOfView = fov;
            }
        }
    }

    public virtual void zoomOutByRatio(float zoomOutRatio)
    {
        float fOV = defultFov * zoomOutRatio + defultFov;
        setFOV(fOV);
    }

    public virtual Vector3 getCameraRay()
    {
        return vecCurCameraRay.normalized;
    }

    public virtual void setCameraRay(Vector3 ray)
    {
        vecCurCameraRay = ray;
    }

    public virtual void setCameraSideWayRotDir(int dir)
    {
        deltaCamRotyDir = dir;
    }

    public virtual void Update()
    {
        if (!hasInitialised || !target)
        {
            return;
        }

        performCameraRotation();
        vecCurCameraPosition.y += performShakeOsillation();
        vecCurCameraPosition.z += performShakeOsillation() * 0.05f;
        vecCurCameraPosition.x += performShakeOsillation() * 0.05f;
        transform.rotation = vecCurCameraRotation;
        if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            if (bPerformCameraEaseIn)
            {
                transform.position = vecDefaultTergetPosition + vecCurCameraPosition;
            }
            else
            {
                transform.position = target.transform.position + vecCurCameraPosition;
            }
        }
        else
        {
            transform.position = target.transform.position + vecCurCameraPosition;
        }
    }

    public virtual void shakeCamera(float Energy)
    {
        if (!(Energy <= 0f))
        {
            shockWaveEnergy = 1f / Energy * 3f;
        }
        else
        {
            shockWaveEnergy = 1f;
        }

        equbrillumHeight = transform.position.y;
        dumpVelocity = 0f;
        shakeStartTime = Time.time;
        shakeStopTime = shakeStartTime + shakeInterval;
        bPerformShake = true;
    }

    public virtual float performShakeOsillation()
    {
        float num = 0f;
        if (bPerformShake)
        {
            if (!(Time.time >= shakeStopTime))
            {
                dy = Mathf.Sin(twoPI * Time.time * f) * (shakeStopTime - Time.time) * invshakeInterval * shockWaveEnergy;
            }
            else
            {
                bPerformShake = false;
                dy = 0f;
            }
        }

        return dy;
    }

    public virtual void StartCameraEaseIn()
    {
        if ((bool)target)
        {
            bPerformCameraEaseIn = true;
            if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
            {
                targetdistance = 20f;
                setDefaultTergetPosition(target.transform.position);
                vecCameraEaseInEulerAngles = vecDfaultTergetCameraRotation.eulerAngles + new Vector3(deltaCamRotx, deltaCamRoty, 0f);
            }
            else
            {
                vecCameraEaseInEulerAngles = vecDfaultTergetCameraRotation.eulerAngles + new Vector3(deltaCamRotx, deltaCamRoty * (float)deltaCamRotyDir, 0f);
            }

            vecCurCameraRotation = Quaternion.Euler(vecCameraEaseInEulerAngles.x, vecCameraEaseInEulerAngles.y, 0f);
            vecTergetCameraRotation = vecDfaultTergetCameraRotation;
            deltaDistance = deltaDistanceMax;
        }
    }

    public virtual void StopCameraEaseIn()
    {
        if (worldScript.getGameMode() == CGameMode.GAME_MODE_SIGLEPLAYER_TRAINING)
        {
            targetdistance = 12f;
        }

        if (!bPerformCameraEaseIn)
        {
            return;
        }

        bPerformCameraEaseIn = false;
        if ((bool)target)
        {
            AiNPC aiNPC = (AiNPC)target.GetComponent(typeof(AiNPC));
            if ((bool)aiNPC && aiNPC.hasAiInitialsied() == 0)
            {
                GameWorld gameWorld = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
                gameWorld.setPlayerInstructionIdWithPlayerId(aiNPC.playerID);
            }
        }
    }

    public virtual void performCameraRotation()
    {
        if (bPerformCameraEaseIn)
        {
            vecCurCameraRotation = Quaternion.Lerp(vecCurCameraRotation, vecTergetCameraRotation, rotationDamping * Time.deltaTime);
            deltaDistance = Mathf.Lerp(deltaDistance, 0f, posDamping * Time.deltaTime);
            vecCurCameraRay = vecCurCameraRotation * new Vector3(0f, 0f, -1f);
            vecCurCameraPosition = vecCurCameraRay * (deltaDistance + targetdistance);
            if (!(deltaDistance >= posDamping))
            {
                StopCameraEaseIn();
            }
        }
        else
        {
            vecCurCameraRay = vecCurCameraRotation * new Vector3(0f, 0f, -1f);
            vecCurCameraPosition = vecCurCameraRay * targetdistance;
        }
    }

    public virtual bool isPerformingCameraEaseIn()
    {
        return bPerformCameraEaseIn;
    }

    public virtual void Updateex()
    {
        RaycastHit hitInfo = default(RaycastHit);
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo))
        {
            MeshCollider meshCollider = hitInfo.collider as MeshCollider;
            if (!(meshCollider == null) && !(meshCollider.sharedMesh == null))
            {
                Mesh sharedMesh = meshCollider.sharedMesh;
                Vector3[] normals = sharedMesh.normals;
                int[] triangles = sharedMesh.triangles;
                Vector3 vector = normals[triangles[hitInfo.triangleIndex * 3 + 0]];
                Vector3 vector2 = normals[triangles[hitInfo.triangleIndex * 3 + 1]];
                Vector3 vector3 = normals[triangles[hitInfo.triangleIndex * 3 + 2]];
                Vector3 barycentricCoordinate = hitInfo.barycentricCoordinate;
                Vector3 normalized = (vector * barycentricCoordinate.x + vector2 * barycentricCoordinate.y + vector3 * barycentricCoordinate.z).normalized;
                Transform transform = hitInfo.collider.transform;
                normalized = transform.TransformDirection(normalized);
                Debug.DrawRay(hitInfo.point, normalized);
            }
        }
    }

    public virtual void Main()
    {
    }

    public CameraScript()
    {
        posDamping = 0.65f;
        rotationDamping = 0.25f;
        targetdistance = 4f;
        deltaDistanceMax = 90f;
        deltaCamRoty = 100f;
        vecCameraEaseInEulerAngles = new Vector3(0f, 0f, 0f);
        defultFov = 15f;
        dumpVelocity = 0.2f;
        shakeInterval = 0.75f;
        invshakeInterval = 1f / shakeInterval;
        twoPI = (float)Math.PI * 2f;
        f = 2f;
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
