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
public class mnuSelectLevel : MonoBehaviour
{
    public downloadAnimScript downloadAnim;

    private Texture2D texMenuItemBuyWait;

    private GUIText guiTextLevelTitle;

    public Texture2D texMenuItemLeft;

    public Texture2D texMenuItemRight;

    public Rect posMenuItemLeft;

    public Rect posMenuItemRight;

    public GUIStyle uiStyleMenuButtonLeft;

    public GUIStyle uiStyleMenuButtonRight;

    public GUIStyle guiStyleLabel;

    private GUIText guiTextLoad;

    private Texture2D mnuBg;

    public float doneWithMenu;

    private bool bHasBuyProcessStarted;

    public Texture2D texLevelSelectionMenuItemGotoMain;

    public Rect posLevelSelectionMenuItemGotoMain;

    public GUIStyle uiStyleLevelSelectionMenuItemGotoMain;

    private int curSelectedScrollItemIdx;

    public camMenuItem[] mnuItemLevel;

    private camMenuItem prevDisplayedMenuItem;

    private camMenuItem curDisplayedMenuItem;

    public GUIStyle uiStyleDisabledItem;

    private bool singlePlayer;

    private float scrollVal;

    private bool bHasMenuInitialsed;

    private int LOCAL_PLAYER;

    private GameWorld worldScript;

    public virtual void initGUIElement()
    {
        if (bHasMenuInitialsed)
        {
            return;
        }

        if (!guiTextLevelTitle)
        {
            GameObject gameObject = GameObject.Find("guiCommonText");
            if (!gameObject)
            {
                return;
            }

            GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject, new Vector3(0.35f, 0.15f, transform.position.z + 0.75f), Quaternion.identity);
            guiTextLevelTitle = (GUIText)gameObject2.GetComponent(typeof(GUIText));
            guiTextLevelTitle.text = string.Empty;
            guiTextLevelTitle.gameObject.name = "guiTextLevelTitle_clone";
        }

        if (!guiTextLoad)
        {
            GameObject gameObject3 = GameObject.Find("guiCommonText");
            if (!gameObject3)
            {
                return;
            }

            GameObject gameObject4 = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)gameObject3, new Vector3(0.45f, 0.25f, transform.position.z + 0.75f), Quaternion.identity);
            guiTextLoad = (GUIText)gameObject4.GetComponent(typeof(GUIText));
            guiTextLoad.text = "Rank";
            guiTextLoad.gameObject.name = "guiTextLoading_clone";
        }

        int num = 3;
        uiStyleMenuButtonLeft.normal.background = texMenuItemLeft;
        uiStyleMenuButtonRight.normal.background = texMenuItemRight;
        guiStyleLabel.normal.textColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        uiStyleMenuButtonLeft.fixedWidth = 32f;
        uiStyleMenuButtonLeft.fixedHeight = 32f;
        uiStyleMenuButtonLeft.stretchWidth = false;
        uiStyleMenuButtonLeft.stretchHeight = false;
        uiStyleMenuButtonLeft.imagePosition = ImagePosition.ImageOnly;
        uiStyleMenuButtonRight.fixedWidth = 32f;
        uiStyleMenuButtonRight.fixedHeight = 32f;
        uiStyleMenuButtonRight.stretchWidth = false;
        uiStyleMenuButtonRight.stretchHeight = false;
        uiStyleMenuButtonRight.imagePosition = ImagePosition.ImageOnly;
        uiStyleLevelSelectionMenuItemGotoMain.fixedWidth = 24f;
        uiStyleLevelSelectionMenuItemGotoMain.fixedHeight = 24f;
        uiStyleLevelSelectionMenuItemGotoMain.stretchWidth = false;
        uiStyleLevelSelectionMenuItemGotoMain.stretchHeight = false;
        uiStyleLevelSelectionMenuItemGotoMain.imagePosition = ImagePosition.ImageOnly;
        posMenuItemLeft.x = 0f;
        posMenuItemRight.x = 416f;
        posMenuItemLeft.y = 120f;
        posMenuItemRight.y = posMenuItemLeft.y;
        posMenuItemLeft.width = 64f;
        posMenuItemLeft.height = 48f;
        posMenuItemRight.width = 64f;
        posMenuItemRight.height = 48f;
        posMenuItemRight.y = posMenuItemLeft.y;
        bHasMenuInitialsed = true;
    }

    public virtual void checkToBuyItem(int idx)
    {
        switch (idx)
        {
            case 1:
                if ((bool)mnuItemLevel[idx])
                {
                    mnuItemLevel[idx].enableLevel(bEnable: true);
                }

                break;
            case 2:
                if ((bool)mnuItemLevel[idx] && !mnuItemLevel[idx].isLevelToPlay() && inAppInterface.isProductAPurchasedIntCs() != 0)
                {
                    mnuItemLevel[idx].enableLevel(bEnable: true);
                }

                break;
            case 3:
                if ((bool)mnuItemLevel[idx] && !mnuItemLevel[idx].isLevelToPlay() && inAppInterface.isProductBPurchasedIntCs() != 0)
                {
                    mnuItemLevel[idx].enableLevel(bEnable: true);
                }

                break;
            case 4:
                if ((bool)mnuItemLevel[idx] && !mnuItemLevel[idx].isLevelToPlay() && inAppInterface.isProductCPurchasedIntCs() != 0)
                {
                    mnuItemLevel[idx].enableLevel(bEnable: true);
                }

                break;
            case 5:
                if ((bool)mnuItemLevel[idx] && !mnuItemLevel[idx].isLevelToPlay() && inAppInterface.isProductDPurchasedIntCs() != 0)
                {
                    mnuItemLevel[idx].enableLevel(bEnable: true);
                }

                break;
        }
    }

    public virtual void checkToUnlockItems()
    {
        int playerHighScoreByLevelId = worldScript.getPlayerHighScoreByLevelId(1, LOCAL_PLAYER);
        int playerHighScoreByLevelId2 = worldScript.getPlayerHighScoreByLevelId(2, LOCAL_PLAYER);
        int playerHighScoreByLevelId3 = worldScript.getPlayerHighScoreByLevelId(3, LOCAL_PLAYER);
        int playerHighScoreByLevelId4 = worldScript.getPlayerHighScoreByLevelId(4, LOCAL_PLAYER);
        int playerHighScoreByLevelId5 = worldScript.getPlayerHighScoreByLevelId(5, LOCAL_PLAYER);
        bool bUnlock = playerHighScoreByLevelId >= 1500;
        bool bUnlock2 = playerHighScoreByLevelId2 >= 5000;
        bool bUnlock3 = playerHighScoreByLevelId3 >= 20000;
        bool bUnlock4 = playerHighScoreByLevelId4 >= 50000;
        for (int i = 1; i <= 5; i++)
        {
            switch (i)
            {
                case 1:
                    if ((bool)mnuItemLevel[i])
                    {
                        mnuItemLevel[i].unlockLevel(bUnlock: true);
                        mnuItemLevel[i].setLevelName("Green Hills");
                    }

                    break;
                case 2:
                    if ((bool)mnuItemLevel[i])
                    {
                        mnuItemLevel[i].unlockLevel(bUnlock);
                        mnuItemLevel[i].setLevelName("Green Land");
                    }

                    break;
                case 3:
                    if ((bool)mnuItemLevel[i])
                    {
                        mnuItemLevel[i].unlockLevel(bUnlock2);
                        mnuItemLevel[i].setLevelName("Plam Trees");
                    }

                    break;
                case 4:
                    if ((bool)mnuItemLevel[i])
                    {
                        mnuItemLevel[i].unlockLevel(bUnlock3);
                        mnuItemLevel[i].setLevelName("Ice Land");
                    }

                    break;
                case 5:
                    if ((bool)mnuItemLevel[i])
                    {
                        mnuItemLevel[i].unlockLevel(bUnlock4);
                        mnuItemLevel[i].setLevelName("Sea Beach");
                    }

                    break;
            }
        }
    }

    public virtual void Awake()
    {
        enabled = false;
        bHasMenuInitialsed = false;
    }

    public virtual void Start()
    {
    }

    public virtual void OnEnable()
    {
        transform.position = new Vector3(0.5f, 0.5f, -200f);
    }

    public virtual void OnDisable()
    {
        transform.position = new Vector3(0.5f, 0.5f, -200f);
    }

    public virtual void toggleSinglePlayer()
    {
        if (singlePlayer)
        {
            singlePlayer = false;
        }
        else
        {
            singlePlayer = true;
        }
    }

    public virtual void showMenu()
    {
        initGUIElement();
        if (!bHasMenuInitialsed)
        {
            return;
        }

        worldScript = (GameWorld)GameObject.Find("GameWorld").GetComponent(typeof(GameWorld));
        doneWithMenu = 0f;
        enabled = true;
        if ((bool)GetComponent<GUITexture>())
        {
            GetComponent<GUITexture>().enabled = true;
        }

        checkToUnlockItems();
        for (int i = 1; i <= 5; i++)
        {
            checkToBuyItem(i);
        }

        for (int j = 0; j < mnuItemLevel.Length; j++)
        {
            if (!mnuItemLevel[j])
            {
                continue;
            }

            mnuItemLevel[j].enabled = false;
            mnuItemLevel[j].activate();
            //gameObject.active = true;
            foreach (Transform child in mnuItemLevel[j].transform)
            {
                child.gameObject.active = false;
            }
        }

        mnuItemLevel[curSelectedScrollItemIdx].enabled = true;
        curDisplayedMenuItem = mnuItemLevel[curSelectedScrollItemIdx];
        foreach (Transform child_ in mnuItemLevel[curSelectedScrollItemIdx].transform)
        {
            child_.gameObject.active = true;
        }

        if ((bool)guiTextLevelTitle)
        {
            guiTextLevelTitle.text = string.Empty;
            guiTextLevelTitle.enabled = true;
        }

        if ((bool)guiTextLoad)
        {
            guiTextLoad.text = string.Empty;
            guiTextLoad.enabled = true;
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

        for (int i = 0; i < mnuItemLevel.Length; i++)
        {
            if (!mnuItemLevel[i])
            {
                continue;
            }

            mnuItemLevel[i].enabled = false;
            mnuItemLevel[i].deactivate();
            //gameObject.active = true;
            foreach (Transform child in mnuItemLevel[i].transform)
            {
                child.gameObject.active = false;
            }
        }

        if ((bool)guiTextLevelTitle)
        {
            guiTextLevelTitle.text = string.Empty;
            guiTextLevelTitle.enabled = false;
        }
    }

    public virtual void dimBackground()
    {
        GUI.color = new Color(0.01f, 0.01f, 0.01f, 1f);
        GUI.Box(new Rect(-5f, -5f, 490f, 330f), string.Empty);
    }

    public virtual void loadLevel(int idx, bool bSinglePlayer)
    {
        if (!bHasMenuInitialsed)
        {
            return;
        }

        MonoBehaviour.print("You clicked the button loadLevel!");
        worldScript.loadLevel(idx);
        GenerelLevelScript currentLevelScript = worldScript.GetCurrentLevelScript();
        if (bSinglePlayer)
        {
            if (Application.platform != 0)
            {
            }

            worldScript.addPlayerName("player");
            worldScript.setGameMode(CGameMode.GAME_MODE_SIGLEPLAYER);
            worldScript.createGameEngine();
            worldScript.updatePlayerProfileWithId(0);
        }
        else
        {
            worldScript.setGameMode(CGameMode.GAME_MODE_MULTYPLAYER);
            worldScript.showMenuMultiplayer();
        }
    }

    public virtual void showWaitMessage()
    {
    }

    public virtual void doMenuUI()
    {
        GUI.color = new Color(1f, 1f, 1f, 1f);
        GUI.enabled = true;
        GUI.Label(new Rect(116f, 265f, 246f, 64f), mnuItemLevel[curSelectedScrollItemIdx].gameObject.name, guiStyleLabel);
        GetComponent<GUITexture>().texture = mnuItemLevel[curSelectedScrollItemIdx].texMenuItemLevelBg;
        if (GUI.RepeatButton(posLevelSelectionMenuItemGotoMain, texLevelSelectionMenuItemGotoMain, uiStyleLevelSelectionMenuItemGotoMain) && !bHasBuyProcessStarted)
        {
            worldScript.showMenuMain();
            hideMenu();
        }

        if (curSelectedScrollItemIdx != 1)
        {
            GUI.enabled = true;
        }
        else
        {
            GUI.enabled = false;
        }

        if (GUI.Button(posMenuItemLeft, texMenuItemLeft) && !bHasBuyProcessStarted)
        {
            if (curSelectedScrollItemIdx != 0)
            {
                mnuItemLevel[curSelectedScrollItemIdx].enabled = false;
                //gameObject.active = false;
                foreach (Transform child  in mnuItemLevel[curSelectedScrollItemIdx].transform)
                {
                    child.gameObject.active = false;
                }
            }

            curSelectedScrollItemIdx--;
            if (curSelectedScrollItemIdx < 1)
            {
                curSelectedScrollItemIdx = 1;
            }

            if (curSelectedScrollItemIdx != 0)
            {
                mnuItemLevel[curSelectedScrollItemIdx].enabled = true;
                //gameObject.active = false;
                foreach (Transform child_ in mnuItemLevel[curSelectedScrollItemIdx].transform)
                {
                    child_.gameObject.active = true;
                }
            }

            MonoBehaviour.print("selected scroll item:" + (object)curSelectedScrollItemIdx);
        }

        if (curSelectedScrollItemIdx != mnuItemLevel.Length - 1)
        {
            GUI.enabled = true;
        }
        else
        {
            GUI.enabled = false;
        }

        if (GUI.Button(posMenuItemRight, texMenuItemRight) && !bHasBuyProcessStarted)
        {
            if (curSelectedScrollItemIdx != 0)
            {
                mnuItemLevel[curSelectedScrollItemIdx].enabled = false;
                foreach (Transform _child in mnuItemLevel[curSelectedScrollItemIdx].transform)
                {
                    _child.gameObject.active = false;
                }
            }

            curSelectedScrollItemIdx++;
            if (curSelectedScrollItemIdx > mnuItemLevel.Length - 1)
            {
                curSelectedScrollItemIdx = mnuItemLevel.Length - 1;
            }

            if (curSelectedScrollItemIdx != 0)
            {
                mnuItemLevel[curSelectedScrollItemIdx].enabled = true;
                foreach (Transform _child_ in mnuItemLevel[curSelectedScrollItemIdx].transform)
                {
                    _child_.gameObject.active = true;
                }
            }

            MonoBehaviour.print("selected scroll item:" + (object)curSelectedScrollItemIdx);
        }

        if (curSelectedScrollItemIdx == 0)
        {
            return;
        }

        if (mnuItemLevel[curSelectedScrollItemIdx].hasButtonDown())
        {
            if (mnuItemLevel[curSelectedScrollItemIdx].isLevelToPlay())
            {
                if (mnuItemLevel[curSelectedScrollItemIdx].isUnlockedLevel())
                {
                    loadLevel(curSelectedScrollItemIdx, singlePlayer);
                    hideMenu();
                }
            }
            else if (inAppInterface.hasBuyRequestStartedCs() == 0)
            {
                switch (curSelectedScrollItemIdx)
                {
                    case 2:
                        inAppInterface.buyProductFeatureA();
                        break;
                    case 3:
                        inAppInterface.buyProductFeatureB();
                        break;
                    case 4:
                        inAppInterface.buyProductFeatureC();
                        break;
                    case 5:
                        inAppInterface.buyProductFeatureD();
                        break;
                }

                downloadAnim.enabled = true;
                bHasBuyProcessStarted = true;
            }
        }
        else if (bHasBuyProcessStarted)
        {
            if (inAppInterface.hasBuyRequestCompletedCs() != 0)
            {
                MonoBehaviour.print("Checking buy result status...");
                checkToBuyItem(curSelectedScrollItemIdx);
                bHasBuyProcessStarted = false;
                downloadAnim.enabled = false;
                mnuItemLevel[curSelectedScrollItemIdx].uiStyleBuyWait.normal.background = texMenuItemBuyWait;
            }
            else
            {
                mnuItemLevel[curSelectedScrollItemIdx].uiStyleBuyWait.normal.background = downloadAnim.currentTexture;
            }
        }
    }

    public virtual void OnGUI()
    {
        if (bHasMenuInitialsed)
        {
            doMenuUI();
        }
    }

    public virtual void Main()
    {
    }

    public mnuSelectLevel()
    {
        doneWithMenu = 1f;
        curSelectedScrollItemIdx = 1;
        singlePlayer = true;
        LOCAL_PLAYER = 1;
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
