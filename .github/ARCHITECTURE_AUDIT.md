# Architecture Audit

## 1. Complete File Inventory Table

Every `.cs` file under `Assets/Scripts` is included below. Namespace is `(global)` for all files; no namespaces are declared.

| File | Namespace | Base / type | Public fields and dependencies held |
|---|---|---|---|
| `Assets/Scripts/AiMovePoint.cs` | `(global)` | `AiMovePoint` / `MonoBehaviour` | `AiMovePoint nextMovePoint`<br>`AiMovePoint nextAltMovePoint` |
| `Assets/Scripts/AiNPC.cs` | `(global)` | `AiNPC` / `MonoBehaviour` | `int playerID`<br>`Transform[] ScoreTergetList`<br>`float[] ScoreTergetDistList`<br>`Transform currentScoreActiveTerget`<br>`Transform currentScoreAlternateTerget`<br>`Transform ScoreTergetFinal`<br>`GameObject shotGunPrefav`<br>`GameObject roketLuncherPrefav`<br>`roketScript roketPrefav`<br>`GameObject machineGunPrefav`<br>`GameObject granedPrefav`<br>`airStrike airStrikePrefab`<br>`int k`<br>`int p` |
| `Assets/Scripts/airStrike.cs` | `(global)` | `airStrike` / `MonoBehaviour` | `CameraScript worldShakeCamera`<br>`float timeOut`<br>`bool detachChildren` |
| `Assets/Scripts/BallCollision.cs` | `(global)` | `BallCollision` / `MonoBehaviour` | `Cubemap cubemap` |
| `Assets/Scripts/BallPadScript.cs` | `(global)` | `BallPadScript` / `MonoBehaviour` | None |
| `Assets/Scripts/BoundingBoxCollision.cs` | `(global)` | `BoundingBoxCollision` / `MonoBehaviour` | `int testp` |
| `Assets/Scripts/BoxPadScript.cs` | `(global)` | `BoxPadScript` / `MonoBehaviour` | None |
| `Assets/Scripts/CAction.cs` | `(global)` | `CAction` / `Pure C#` | `string m_dialogPrompt` |
| `Assets/Scripts/CActJump.cs` | `(global)` | `CActJump` / `CAction` | `Vector3 m_vecJump` |
| `Assets/Scripts/CameraScript.cs` | `(global)` | `CameraScript` / `MonoBehaviour` | None |
| `Assets/Scripts/camMenuItem.cs` | `(global)` | `camMenuItem` / `MonoBehaviour` | `GUIStyle uiStyleMenuItem`<br>`Texture2D texMenuItem`<br>`Texture2D texMenuItemLocked`<br>`Texture2D texMenuItemBuy`<br>`Texture2D texMenuItemLevelBg`<br>`Texture2D texMenuItemBuyWait`<br>`GUIStyle uiStyleBuyWait`<br>`Camera mnuItemCam` |
| `Assets/Scripts/CAmmo.cs` | `(global)` | `CAmmo` / `Pure C#` | `CLuncher ammoOwner` |
| `Assets/Scripts/CBullete.cs` | `(global)` | `CBullete` / `CAmmo` | None |
| `Assets/Scripts/CEnergyLevel.cs` | `(global)` | `CEnergyLevel` / `Pure C#` | `Texture2D powerLED`<br>`Texture2D mask`<br>`GUIStyle uiStyle`<br>`Rect rectEnergyBar`<br>`Rect rectMaskBar` |
| `Assets/Scripts/CGameMode.cs` | `(global)` | `CGameMode` / `Pure C#` | `static int GAME_MODE_SIGLEPLAYER`<br>`static int GAME_MODE_MULTYPLAYER = 1`<br>`static int GAME_MODE_SIGLEPLAYER_TRAINING = 2` |
| `Assets/Scripts/CInstruction.cs` | `(global)` | `CInstruction` / `Pure C#` | `bool m_bHasIntroDialog`<br>`bool m_bHasInstructionCarriedOut`<br>`bool m_bHasInstructionAvilable`<br>`string m_strIntro`<br>`string m_strResponse`<br>`string m_strAltResponse`<br>`string[] m_strAltResponses`<br>`int m_curAltResponseCount`<br>`bool m_bPerformedAltInstruction`<br>`string m_strRoketLuncherResponse`<br>`string m_strGranedResponse`<br>`string m_strShotGunResponse`<br>`string m_strAirRaiderResponse`<br>`int m_powerTypeColleted`<br>`int m_instructionId`<br>`int m_nextInstructionId`<br>`int m_tringToPerformInstructionId`<br>`int m_iIntroRepeatCount`<br>`int m_iResponseRepeatCount`<br>`bool m_bHasFinishedPromp` |
| `Assets/Scripts/ClassDigitAnim.cs` | `(global)` | `ClassDigitAnim` / `Pure C#` | `Texture2D curTexCountDown`<br>`Texture2D[] texCountDown`<br>`Texture2D texEmpty` |
| `Assets/Scripts/CLevelData.cs` | `(global)` | `CLevelData` / `Pure C#` | `static int LEVEL_ID_DEMO = 1`<br>`static int LEVEL_ID_2nd = 2`<br>`static int LEVEL_ID_3rd = 3`<br>`static int LEVEL_ID_4th = 4`<br>`static int LEVEL_ID_5t = 5` |
| `Assets/Scripts/CLevelType.cs` | `(global)` | `CLevelType` / `Pure C#` | `static int LEVEL_TYPE_DEMO`<br>`static int LEVEL_TYPE_UNLOCKABLE = 1`<br>`static int LEVEL_TYPE_BUYABLE = 2` |
| `Assets/Scripts/CLuncher.cs` | `(global)` | `CLuncher` / `Pure C#` | `CPlayer m_objOwer`<br>`GameObject m_objPrefab` |
| `Assets/Scripts/CMachineGun.cs` | `(global)` | `CMachineGun` / `CLuncher` | None |
| `Assets/Scripts/ColliderScript.cs` | `(global)` | `ColliderScript` / `MonoBehaviour` | None |
| `Assets/Scripts/CPlayer.cs` | `(global)` | `CPlayer` / `Pure C#` | `GameObject m_objPlayer` |
| `Assets/Scripts/CrateHit.cs` | `(global)` | `CrateHit` / `MonoBehaviour` | `int bSuccess`<br>`int successCount`<br>`GameObject playerObject`<br>`int bHasCrateEnabled`<br>`int intBallInBound`<br>`Vector3 vecBoundMax`<br>`Vector3 vecBoundMin`<br>`GameObject[] crateItemPrefabObjs`<br>`bool isCrateFake`<br>`bool isPlayerControlled` |
| `Assets/Scripts/CreditScript.cs` | `(global)` | `CreditScript` / `MonoBehaviour` | `Color TitleColor`<br>`Color StuffColor`<br>`TitleRecord[] TitleRecords`<br>`GUIText guiTextPrefav`<br>`GUIText guiTextStuffPrefav` |
| `Assets/Scripts/CRoket.cs` | `(global)` | `CRoket` / `CAmmo` | None |
| `Assets/Scripts/CRoketLuncher.cs` | `(global)` | `CRoketLuncher` / `CLuncher` | None |
| `Assets/Scripts/CShotGun.cs` | `(global)` | `CShotGun` / `CLuncher` | None |
| `Assets/Scripts/CTriangle.cs` | `(global)` | `CTriangle` / `Pure C#` | `MeshFilter m_meshFilter` |
| `Assets/Scripts/CTutorial.cs` | `(global)` | `CTutorial` / `Pure C#` | `string[] m_strHelp`<br>`CInstruction[] m_instructions`<br>`int m_curInstructionId`<br>`string[] m_introSubStrings` |
| `Assets/Scripts/cursorAnimScript.cs` | `(global)` | `cursorAnimScript` / `MonoBehaviour` | `Texture2D currentTexture`<br>`Texture2D[] texCursor` |
| `Assets/Scripts/DepthCamera.cs` | `(global)` | `DepthCamera` / `MonoBehaviour` | None |
| `Assets/Scripts/downloadAnimScript.cs` | `(global)` | `downloadAnimScript` / `MonoBehaviour` | `Texture2D currentTexture`<br>`Texture2D[] texCursor` |
| `Assets/Scripts/explotion.cs` | `(global)` | `explotion` / `MonoBehaviour` | `CameraScript worldShakeCamera`<br>`float timeOut`<br>`bool detachChildren` |
| `Assets/Scripts/fastCollisionDetect.cs` | `(global)` | `fastCollisionDetect` / `MonoBehaviour` | `LayerMask layerMask` |
| `Assets/Scripts/FireAnimScript.cs` | `(global)` | `FireAnimScript` / `MonoBehaviour` | `Texture2D emptytex`<br>`Texture2D[] texCursor` |
| `Assets/Scripts/FloatRange.cs` | `(global)` | `FloatRange` / `Pure C#` | `float min`<br>`float max` |
| `Assets/Scripts/GameWorld.cs` | `(global)` | `GameWorld` / `MonoBehaviour` | `Texture2D[] texPlayerRankIcons`<br>`mnuMain menuMain`<br>`GameObject menuScore`<br>`rotateAroundCam menuInGame`<br>`mnuSelectLevel menuLevelSel`<br>`mnuMultiPlayer menuMultiplayer`<br>`CreditScript menuCredit`<br>`rotateAroundCam GameEngine`<br>`shadowProjector projector`<br>`GameObject playerBallPrefab`<br>`GameObject gLevel01Prefab`<br>`GameObject gLevel02Prefab`<br>`GameObject gLevel03Prefab`<br>`GameObject gLevel04Prefab`<br>`GameObject gLevel05Prefab`<br>`AudioClip audioClipUISelection`<br>`AudioClip audioClipUIError`<br>`AudioClip audioClipWaterSplash`<br>`AudioClip audioClipWoodFire`<br>`AudioClip audioClipExplod`<br>`AudioClip audioClipPullBack`<br>`AudioClip[] audioClipEfect`<br>`AudioClip[] audioClipVoice`<br>`AudioClip audioClipMachineGun`<br>`AudioClip audioClipShotGun`<br>`AudioClip audioClipWindChime`<br>`AudioClip audioClipHoopFire`<br>`AudioClip audioClipWaterStream`<br>`AudioClip audioClipOK`<br>`AudioClip audioClipFail`<br>`AudioClip audioClipDisable`<br>`AudioClip audioClipBoxOpen`<br>`AudioClip audioClipBoxSpawn`<br>`AudioClip audioClip321Go`<br>`PlayerScoreRecord[] aiPlayerScoreRecords`<br>`CTutorial tutorial`<br>`int printc` |
| `Assets/Scripts/GeneralBoarderCollision.cs` | `(global)` | `GeneralBoarderCollision` / `MonoBehaviour` | None |
| `Assets/Scripts/GeneralCollision.cs` | `(global)` | `GeneralCollision` / `MonoBehaviour` | None |
| `Assets/Scripts/GeneralFenceCollision.cs` | `(global)` | `GeneralFenceCollision` / `MonoBehaviour` | None |
| `Assets/Scripts/GeneralPlaneCollision.cs` | `(global)` | `GeneralPlaneCollision` / `MonoBehaviour` | None |
| `Assets/Scripts/GeneralPowerUpsRederer.cs` | `(global)` | `GeneralPowerUpsRederer` / `MonoBehaviour` | None |
| `Assets/Scripts/GenerelLevelScript.cs` | `(global)` | `GenerelLevelScript` / `MonoBehaviour` | `FireAnimScript fireAnimPrefab`<br>`cursorAnimScript scoreIndicatorPrefav`<br>`ParticleEmitter PerticleSystemPrefab`<br>`ParticleEmitter PerticleSystemFinalPrefab`<br>`GUIStyle guiStyleScoreList`<br>`WaterTouch waterScript` |
| `Assets/Scripts/GoalCapCollision.cs` | `(global)` | `GoalCapCollision` / `MonoBehaviour` | `bool bHasCapEnabled` |
| `Assets/Scripts/GoalCollision.cs` | `(global)` | `GoalCollision` / `MonoBehaviour` | `int successCount`<br>`int bStartTimer`<br>`int bStopTimer`<br>`int delayCount`<br>`bool bHasGoalEnabled`<br>`bool hasInitialised` |
| `Assets/Scripts/GranedScript.cs` | `(global)` | `GranedScript` / `MonoBehaviour` | `explotion explotionPrefab` |
| `Assets/Scripts/HaloDebugScript.cs` | `(global)` | `HaloDebugScript` / `MonoBehaviour` | None |
| `Assets/Scripts/mnuChallenge.cs` | `(global)` | `mnuChallenge` / `MonoBehaviour` | `Texture2D mnuBg`<br>`float doneWithMenu` |
| `Assets/Scripts/mnuInGameLevelSection.cs` | `(global)` | `mnuInGameLevelSection` / `MonoBehaviour` | `Texture2D mnuBg`<br>`Texture2D mnuTexSinglePlayer`<br>`Texture2D mnuTexMultiPlayer`<br>`Texture2D mnuTexChallenge`<br>`Texture2D mnuTexScore`<br>`Texture2D mnuTexProfile`<br>`Texture2D mnuTexOption`<br>`float doneWithMenu`<br>`Texture2D mnuTexSinglePlayerText`<br>`Texture2D mnuTexMultiPlayerText`<br>`Texture2D mnuTexChallengeText`<br>`Texture2D mnuTexScoreText`<br>`Texture2D mnuTexProfileText`<br>`Texture2D mnuTexOptionText`<br>`Rect posButtonSinglePlayer`<br>`Rect posButtonSinglePlayerText`<br>`Rect posButtonMultiPlayer`<br>`Rect posButtonMultiPlayerText`<br>`Rect posButtonChallenge`<br>`Rect posButtonChallengeText`<br>`Rect posButtonOption`<br>`Rect posButtonOptionText`<br>`Rect posButtonProfile`<br>`Rect posButtonProfileText`<br>`Rect posButtonScore`<br>`Rect posButtonScoreText`<br>`Texture2D mnuTexHelp`<br>`Rect mnuposButtonHelp`<br>`Rect mnuposButtonHelpText`<br>`Texture2D mnuTexButtonHelpText`<br>`rotateAroundCam GameEngine`<br>`Rect windowRect0`<br>`Rect windowRect1` |
| `Assets/Scripts/mnuMain.cs` | `(global)` | `mnuMain` / `MonoBehaviour` | `Texture2D guiTexRank`<br>`Rect guiPosRank`<br>`GUIStyle guiStyleRank`<br>`GUIContent guiContentRankLabel`<br>`GUIStyle guiStyleRankLabel`<br>`GUIContent guiContentScoreLabel`<br>`GUIStyle guiStyleScoreLabel`<br>`Texture2D mnuTexSinglePlayer`<br>`Rect posButtonSinglePlayer`<br>`GUIContent guiContentSinglePlayer`<br>`Texture2D mnuTexOpenFientLogo`<br>`GUIStyle uiStyleOpenFientLogo`<br>`Rect posButtonOpenFientLogo`<br>`GUIContent guiContentOpenFientLogo`<br>`Texture2D mnuTexHelp`<br>`Rect posButtonHelp`<br>`GUIStyle uiStyleButtonHelp`<br>`GUIContent guiContentButtonHelp`<br>`Texture2D mnuTexBg`<br>`GUIStyle uiStyleBg`<br>`Rect posButtonBg`<br>`GUIContent guiContentBg`<br>`string strTextRank`<br>`string strTextScore`<br>`float doneWithMenu`<br>`int disPlayDotId`<br>`GUIStyle guiStyleLabel` |
| `Assets/Scripts/mnuMultiPlayer.cs` | `(global)` | `mnuMultiPlayer` / `MonoBehaviour` | `Texture2D[] mnuTexRank`<br>`Texture2D PosRank`<br>`GUIStyle uiStyleRank`<br>`Texture2D mnuTexButtonDone`<br>`Rect posButtonDone`<br>`GUIStyle uiStyleButtonDone`<br>`float doneWithMenu`<br>`Texture2D mnuTexPlayerListViewBg`<br>`GUIStyle uiStyleButtonPlayerListViewBg`<br>`Rect posButtonPlayerListViewBg`<br>`Rect posPlayerLabel1`<br>`GUIStyle uiStylePlayerLabel1`<br>`Rect posPlayerTextField1`<br>`GUIStyle uiStylePlayerTextField1`<br>`Rect posPlayerLabel2`<br>`GUIStyle uiStylePlayerLabel2`<br>`Rect posPlayerTextField2`<br>`GUIStyle uiStylePlayerTextField2`<br>`Rect posPlayerLabel3`<br>`GUIStyle uiStylePlayerLabel3`<br>`Rect posPlayerTextField3`<br>`GUIStyle uiStylePlayerTextField3`<br>`Rect posPlayerLabel4`<br>`GUIStyle uiStylePlayerLabel4`<br>`Rect posPlayerTextField4`<br>`GUIStyle uiStylePlayerTextField4`<br>`Rect posPlayerLabel5`<br>`GUIStyle uiStylePlayerLabel5`<br>`Rect posPlayerTextField5`<br>`GUIStyle uiStylePlayerTextField5`<br>`Rect posPlayerLabel6`<br>`GUIStyle uiStylePlayerLabel6`<br>`Rect posPlayerTextField6`<br>`GUIStyle uiStylePlayerTextField6`<br>`Texture2D mnuTexBg`<br>`GUIStyle uiStyleBg`<br>`Rect posButtonBg`<br>`GUIContent guiContentBg`<br>`string playerName` |
| `Assets/Scripts/mnuOption.cs` | `(global)` | `mnuOption` / `MonoBehaviour` | `Texture2D mnuBg`<br>`float doneWithMenu` |
| `Assets/Scripts/mnuProfile.cs` | `(global)` | `mnuProfile` / `MonoBehaviour` | `Texture2D mnuBg`<br>`float doneWithMenu` |
| `Assets/Scripts/mnuScores.cs` | `(global)` | `mnuScores` / `MonoBehaviour` | `Texture2D mnuBg`<br>`float doneWithMenu` |
| `Assets/Scripts/mnuSelectLevel.cs` | `(global)` | `mnuSelectLevel` / `MonoBehaviour` | `downloadAnimScript downloadAnim`<br>`Texture2D texMenuItemLeft`<br>`Texture2D texMenuItemRight`<br>`Rect posMenuItemLeft`<br>`Rect posMenuItemRight`<br>`GUIStyle uiStyleMenuButtonLeft`<br>`GUIStyle uiStyleMenuButtonRight`<br>`GUIStyle guiStyleLabel`<br>`float doneWithMenu`<br>`Texture2D texLevelSelectionMenuItemGotoMain`<br>`Rect posLevelSelectionMenuItemGotoMain`<br>`GUIStyle uiStyleLevelSelectionMenuItemGotoMain`<br>`camMenuItem[] mnuItemLevel`<br>`GUIStyle uiStyleDisabledItem` |
| `Assets/Scripts/mnuSinglePlayer.cs` | `(global)` | `mnuSinglePlayer` / `MonoBehaviour` | `Texture2D mnuBg`<br>`float doneWithMenu` |
| `Assets/Scripts/MouseOrbit.cs` | `(global)` | `MouseOrbit` / `MonoBehaviour` | `Transform target`<br>`float distance`<br>`float xSpeed`<br>`float ySpeed`<br>`int yMinLimit`<br>`int yMaxLimit`<br>`int xMinLimit`<br>`int xMaxLimit`<br>`float x`<br>`float y`<br>`float prevx`<br>`float prevy` |
| `Assets/Scripts/ParticleSystem.cs` | `(global)` | `ParticleSystem` / `MonoBehaviour` | None |
| `Assets/Scripts/pericleCollider.cs` | `(global)` | `pericleCollider` / `MonoBehaviour` | None |
| `Assets/Scripts/PerticaleScript.cs` | `(global)` | `PerticaleScript` / `MonoBehaviour` | None |
| `Assets/Scripts/PlayerScoreRecord.cs` | `(global)` | `PlayerScoreRecord` / `Pure C#` | `int[] playerHighScoreInLevel`<br>`int[] playerCurrentScoreInLevel` |
| `Assets/Scripts/ProcMeshRay.cs` | `(global)` | `ProcMeshRay` / `MonoBehaviour` | None |
| `Assets/Scripts/RingHit.cs` | `(global)` | `RingHit` / `MonoBehaviour` | `int bStartTimer`<br>`int bStopTimer`<br>`int delayCount`<br>`GameObject playerObject`<br>`int intBallInBound`<br>`Vector3 vecBoundMax`<br>`Vector3 vecBoundMin`<br>`int bHasRingEnabled`<br>`int scoreIndicatorId` |
| `Assets/Scripts/RingRigidBody.cs` | `(global)` | `RingRigidBody` / `MonoBehaviour` | None |
| `Assets/Scripts/roketScript.cs` | `(global)` | `roketScript` / `MonoBehaviour` | `explotion explotionPrefab` |
| `Assets/Scripts/rotateAroundCam.cs` | `(global)` | `rotateAroundCam` / `MonoBehaviour` | `CEnergyLevel energyBar`<br>`GameObject arrowPrefab`<br>`GameObject idPrefab`<br>`Texture2D texUserMessage`<br>`GUIStyle uiStyleUserMessage`<br>`Texture2D texLevelSelectionMenuItemPlayAgain`<br>`GUIStyle uiStyleLevelSelectionMenuItemPlayAgain`<br>`Texture2D texLevelSelectionMenuItemGotoMain`<br>`GUIStyle uiStyleLevelSelectionMenuItemGotoMain`<br>`Texture2D texLevelSelectionMenuItemGotoLevelSelect`<br>`GUIStyle uiStyleLevelSelectionMenuItemGotoLevelSelect`<br>`Texture2D texEnergyBarScroll`<br>`Texture2D texEnergyBarDefault`<br>`Texture2D texEnentoryBg`<br>`Texture2D texEnentoryItem1`<br>`Texture2D texEnentoryItem2`<br>`Texture2D texEnentoryItem3`<br>`Texture2D texEnentoryItem4`<br>`Texture2D texEnentoryItem5`<br>`Texture2D texEnentoryItem6`<br>`Texture2D texPlayerIcon`<br>`GUIStyle uiStylePlayerIcon`<br>`Texture2D texInGameMenuIcon`<br>`GUIStyle uiStyleInGameMenuIcon`<br>`GUIStyle uiStyleText`<br>`GUIStyle uiStyleEnergyBarDefault`<br>`GUIStyle uiStyleEnergyBarScroll`<br>`GUIStyle uiStyleEnventoryBg`<br>`GUIStyle uiStyleEnventoryItem`<br>`GUIStyle guiStyleScoreStatisticDesc`<br>`GUIStyle guiStyleScoreStatistic`<br>`GUIStyle guiStyleScoreList`<br>`int ringscoredata`<br>`int scoredata`<br>`int crateScoreData`<br>`Texture2D lightmaptex`<br>`int glevelLoaded`<br>`float doneWithMenu`<br>`float countDown`<br>`GUIStyle uiStyleRankIcon`<br>`CameraScript mycamscript`<br>`CrateHit prefabBoxAnim`<br>`int playerID`<br>`string playerName`<br>`GameObject[] inventoryItemPrefabObjs`<br>`int intTotalPowerUps`<br>`explotion explotionPrefab`<br>`AiNPC aiPlayerScript`<br>`airStrike airStrikePrefab`<br>`Texture2D[] texGUIText`<br>`Rect posGUIText`<br>`GUIStyle uiStyleGUIText`<br>`GUIStyle uiStyleGUIScoreText`<br>`ClassDigitAnim[] animDigits`<br>`Texture2D texEmpty`<br>`GUIStyle uiStyleCountDown`<br>`int tst` |
| `Assets/Scripts/scoreBoard.cs` | `(global)` | `scoreBoard` / `MonoBehaviour` | None |
| `Assets/Scripts/shadowProjector.cs` | `(global)` | `shadowProjector` / `MonoBehaviour` | None |
| `Assets/Scripts/simpletrajectory.cs` | `(global)` | `simpletrajectory` / `MonoBehaviour` | `float gravity`<br>`Vector2 gunVec`<br>`Transform marker` |
| `Assets/Scripts/skyBoxScript.cs` | `(global)` | `skyBoxScript` / `MonoBehaviour` | None |
| `Assets/Scripts/SkyRenderCamera.cs` | `(global)` | `SkyRenderCamera` / `MonoBehaviour` | None |
| `Assets/Scripts/SmoothFollow.cs` | `(global)` | `SmoothFollow` / `MonoBehaviour` | `Transform target`<br>`float distance`<br>`float height`<br>`float heightDamping`<br>`float rotationDamping` |
| `Assets/Scripts/SmoothLookAt.cs` | `(global)` | `SmoothLookAt` / `MonoBehaviour` | `Transform target`<br>`float damping`<br>`bool smooth` |
| `Assets/Scripts/StuffRecord.cs` | `(global)` | `StuffRecord` / `Pure C#` | `string stuffName`<br>`GUIText titleText` |
| `Assets/Scripts/TitleRecord.cs` | `(global)` | `TitleRecord` / `Pure C#` | `string TitleName`<br>`StuffRecord[] StuffRecords`<br>`GUIText titleText` |
| `Assets/Scripts/waterCamera.cs` | `(global)` | `waterCamera` / `MonoBehaviour` | None |
| `Assets/Scripts/WaterTouch.cs` | `(global)` | `WaterTouch` / `MonoBehaviour` | None |

## 2. Coupling & Violation Report

### Concrete class references

Custom class references are grouped by source class. This is a directed reference report: `Source -> Target`.

- `AiMovePoint` -> `AiNPC` (class reference)
- `AiNPC` -> `AiMovePoint` (class reference), `airStrike` (class reference), `BallPadScript` (class reference), `CameraScript` (class reference), `CGameMode` (class reference), `CrateHit` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference), `GoalCapCollision` (class reference), `GranedScript` (class reference), `RingHit` (class reference), `roketScript` (class reference), `rotateAroundCam` (class reference)
- `airStrike` -> `AiNPC` (class reference), `CameraScript` (class reference), `CGameMode` (class reference), `CrateHit` (class reference), `GameWorld` (class reference)
- `BoundingBoxCollision` -> `AiNPC` (class reference), `CrateHit` (class reference), `GenerelLevelScript` (class reference), `GranedScript` (class reference), `roketScript` (class reference)
- `CActJump` -> `CAction` (class reference, inheritance)
- `CameraScript` -> `AiNPC` (class reference), `CGameMode` (class reference), `GameWorld` (class reference)
- `CAmmo` -> `CLuncher` (class reference)
- `CBullete` -> `CAmmo` (class reference, inheritance)
- `CLuncher` -> `CPlayer` (class reference)
- `CMachineGun` -> `CLuncher` (class reference, inheritance)
- `CrateHit` -> `AiNPC` (class reference), `airStrike` (class reference), `CGameMode` (class reference), `ColliderScript` (class reference), `GameWorld` (class reference), `GeneralCollision` (class reference), `GeneralPlaneCollision` (class reference), `GranedScript` (class reference), `roketScript` (class reference), `WaterTouch` (class reference)
- `CreditScript` -> `GameWorld` (class reference), `TitleRecord` (class reference)
- `CRoket` -> `CAmmo` (class reference, inheritance)
- `CRoketLuncher` -> `CLuncher` (class reference, inheritance)
- `CShotGun` -> `CLuncher` (class reference, inheritance)
- `CTutorial` -> `AiNPC` (class reference), `CInstruction` (class reference), `GameWorld` (class reference), `rotateAroundCam` (class reference)
- `explotion` -> `AiNPC` (class reference), `CameraScript` (class reference), `CGameMode` (class reference), `CrateHit` (class reference), `GameWorld` (class reference)
- `FireAnimScript` -> `GameWorld` (class reference)
- `GameWorld` -> `AiNPC` (class reference), `CameraScript` (class reference), `CGameMode` (class reference), `CreditScript` (class reference), `CTutorial` (class reference), `GenerelLevelScript` (class reference), `GoalCapCollision` (class reference), `GoalCollision` (class reference), `mnuMain` (class reference), `mnuMultiPlayer` (class reference), `mnuSelectLevel` (class reference), `PlayerScoreRecord` (class reference), `rotateAroundCam` (class reference), `shadowProjector` (class reference)
- `GeneralBoarderCollision` -> `AiNPC` (class reference), `GameWorld` (class reference)
- `GeneralCollision` -> `AiNPC` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference)
- `GeneralFenceCollision` -> `AiNPC` (class reference)
- `GeneralPlaneCollision` -> `AiNPC` (class reference), `GameWorld` (class reference)
- `GenerelLevelScript` -> `AiNPC` (class reference), `BallPadScript` (class reference), `CGameMode` (class reference), `CrateHit` (class reference), `cursorAnimScript` (class reference), `FireAnimScript` (class reference), `GameWorld` (class reference), `GoalCapCollision` (class reference), `GoalCollision` (class reference), `RingHit` (class reference), `WaterTouch` (class reference)
- `GoalCapCollision` -> `GameWorld` (class reference), `GenerelLevelScript` (class reference), `GoalCollision` (class reference)
- `GoalCollision` -> `AiNPC` (class reference), `CameraScript` (class reference), `GameWorld` (class reference)
- `GranedScript` -> `explotion` (class reference), `GameWorld` (class reference)
- `mnuChallenge` -> `mnuMain` (class reference)
- `mnuInGameLevelSection` -> `GameWorld` (class reference), `rotateAroundCam` (class reference)
- `mnuMain` -> `CGameMode` (class reference), `CLevelData` (class reference), `GameWorld` (class reference)
- `mnuMultiPlayer` -> `GameWorld` (class reference)
- `mnuOption` -> `mnuMain` (class reference)
- `mnuProfile` -> `mnuMain` (class reference)
- `mnuScores` -> `mnuMain` (class reference)
- `mnuSelectLevel` -> `camMenuItem` (class reference), `CGameMode` (class reference), `downloadAnimScript` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference)
- `mnuSinglePlayer` -> `mnuMain` (class reference)
- `RingHit` -> `AiNPC` (class reference), `CGameMode` (class reference), `CrateHit` (class reference), `cursorAnimScript` (class reference), `FireAnimScript` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference)
- `RingRigidBody` -> `AiNPC` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference)
- `roketScript` -> `AiNPC` (class reference), `ColliderScript` (class reference), `explotion` (class reference), `GameWorld` (class reference)
- `rotateAroundCam` -> `AiNPC` (class reference), `airStrike` (class reference), `BallPadScript` (class reference), `CameraScript` (class reference), `CEnergyLevel` (class reference), `CGameMode` (class reference), `ClassDigitAnim` (class reference), `CrateHit` (class reference), `explotion` (class reference), `FireAnimScript` (class reference), `GameWorld` (class reference), `GeneralBoarderCollision` (class reference), `GenerelLevelScript` (class reference), `RingHit` (class reference), `WaterTouch` (class reference)
- `TitleRecord` -> `StuffRecord` (class reference)
- `WaterTouch` -> `AiNPC` (class reference), `CameraScript` (class reference), `CrateHit` (class reference), `GameWorld` (class reference), `GenerelLevelScript` (class reference), `GranedScript` (class reference), `roketScript` (class reference)
- No other custom-class reference tokens were found in the 78 source files.

### Singleton and lookup access

- **`.Instance` access:** None.
- **`FindObjectOfType` / `FindObjectsOfType`:** None.
- **`GameObject.Find` / `GameObject.FindWithTag` calls:**
  - `AiNPC` line 738: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `AiNPC` line 1361: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `airStrike` line 58: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `airStrike` line 70: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CameraScript` line 82: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CameraScript` line 283: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CrateHit` line 74: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CrateHit` line 160: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CrateHit` line 320: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CrateHit` line 386: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CrateHit` line 393: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `CreditScript` line 55: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `explotion` line 51: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `explotion` line 57: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `FireAnimScript` line 29: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GameWorld` line 507: `currentGameLevel = GameObject.Find();`
  - `GameWorld` line 536: `GameObject gameObject = GameObject.Find();`
  - `GameWorld` line 537: `shadowpoj = (Projector)GameObject.Find().GetComponent(typeof(Projector));`
  - `GameWorld` line 538: `mycamobj = GameObject.Find();`
  - `GameWorld` line 539: `dlight = GameObject.Find();`
  - `GameWorld` line 540: `GameObject gameObject2 = GameObject.Find();`
  - `GameWorld` line 541: `gskybox = GameObject.Find();`
  - `GameWorld` line 670: `GameObject gameObject = GameObject.Find();`
  - `GeneralBoarderCollision` line 36: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GeneralCollision` line 35: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GeneralPlaneCollision` line 39: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GeneralPlaneCollision` line 81: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GenerelLevelScript` line 117: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GenerelLevelScript` line 147: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GenerelLevelScript` line 429: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCapCollision` line 53: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCapCollision` line 81: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 157: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 192: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 203: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 221: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 226: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GoalCollision` line 276: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `GranedScript` line 79: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuChallenge` line 38: `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
  - `mnuInGameLevelSection` line 180: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuMain` line 256: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuMain` line 292: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuMain` line 442: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuMultiPlayer` line 143: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuMultiPlayer` line 198: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuOption` line 38: `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
  - `mnuProfile` line 38: `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
  - `mnuScores` line 38: `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
  - `mnuSelectLevel` line 78: `GameObject gameObject = GameObject.Find();`
  - `mnuSelectLevel` line 92: `GameObject gameObject3 = GameObject.Find();`
  - `mnuSelectLevel` line 276: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `mnuSinglePlayer` line 38: `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
  - `RingHit` line 109: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `RingHit` line 184: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `RingHit` line 280: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `RingRigidBody` line 44: `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `roketScript` line 50: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `rotateAroundCam` line 862: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `shadowProjector` line 29: `shadowCastVec = GameObject.Find().transform.forward;`
  - `WaterTouch` line 23: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
  - `WaterTouch` line 51: `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`

### `GetComponent` calls

- `AiMovePoint` line 26: targets `Renderer`; `boxChild.gameObject.GetComponent<Renderer>().enabled = false;`
- `AiMovePoint` line 30: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `AiMovePoint` line 32: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `AiMovePoint` line 35: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `AiMovePoint` line 37: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `AiMovePoint` line 75: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `AiNPC` line 375: targets `Renderer`; `gunFlare.GetComponent< Renderer > ().enabled = bshow;`
- `AiNPC` line 415: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 432: targets `Renderer`; `powerGraned.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 435: targets `GranedScript`; `GranedScript granedScript = (GranedScript)powerGraned.GetComponent(typeof(GranedScript));`
- `AiNPC` line 437: targets `Renderer`; `powerGraned.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 438: targets `Rigidbody`; `if ((bool)powerGraned.GetComponent<Rigidbody>())`
- `AiNPC` line 440: targets `Rigidbody`; `powerGraned.GetComponent<Rigidbody>().isKinematic = false;`
- `AiNPC` line 441: targets `Rigidbody`; `powerGraned.GetComponent<Rigidbody>().useGravity = true;`
- `AiNPC` line 442: targets `Rigidbody`; `powerGraned.GetComponent<Rigidbody>().AddForce(gunFireTergetVec);`
- `AiNPC` line 443: targets `Rigidbody`; `powerGraned.GetComponent<Rigidbody>().AddTorque(gunFireTergetVec);`
- `AiNPC` line 447: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 461: targets `Renderer`; `powerRoket.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 465: targets `Rigidbody`; `if ((bool)powerRoket.GetComponent<Rigidbody>())`
- `AiNPC` line 467: targets `roketScript`; `roketScript roketScript2 = (roketScript)powerRoket.GetComponent(typeof(roketScript));`
- `AiNPC` line 468: targets `Rigidbody`; `powerRoket.GetComponent<Rigidbody>().AddForce(forwardVec * power);`
- `AiNPC` line 475: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 529: targets `AiNPC`; `aiNPC = (AiNPC)hitInfo.collider.gameObject.GetComponent(typeof(AiNPC));`
- `AiNPC` line 537: targets `Rigidbody`; `hitInfo.collider.gameObject.GetComponent<Rigidbody>().AddForce(gunFireTergetVec * (1f / vector2.magnitude) * 1500f);`
- `AiNPC` line 566: targets `CrateHit`; `CrateHit crateHit = (CrateHit)collider.gameObject.GetComponent(typeof(CrateHit));`
- `AiNPC` line 567: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)collider.gameObject.GetComponent(typeof(AiNPC));`
- `AiNPC` line 591: targets `Rigidbody`; `if ((bool)collider.GetComponent<Rigidbody>())`
- `AiNPC` line 593: targets `Rigidbody`; `collider.GetComponent<Rigidbody>().AddForce(vector * 50f);`
- `AiNPC` line 594: targets `Rigidbody`; `collider.GetComponent<Rigidbody>().AddExplosionForce(power, pos3d, radius, 100f);`
- `AiNPC` line 639: targets `Renderer`; `powerShotGun.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 642: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 680: targets `Renderer`; `powerRoketLuncher.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 683: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 711: targets `Renderer`; `powerMachineGun.GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 714: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 738: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `AiNPC` line 747: targets `AiNPC`; `tergetOpponentScriptList[num] = (AiNPC)worldScript.getLevelBall(i + 1).GetComponent(typeof(AiNPC));`
- `AiNPC` line 876: targets `Rigidbody`; `if (child.GetComponent<Rigidbody> ())`
- `AiNPC` line 878: targets `Rigidbody`; `if (!child.GetComponent<Rigidbody> ().isKinematic)`
- `AiNPC` line 880: targets `Rigidbody`; `child.GetComponent<Rigidbody> ().velocity =  Vector3.zero;`
- `AiNPC` line 909: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `AiNPC` line 911: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `AiNPC` line 938: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `AiNPC` line 940: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `AiNPC` line 941: targets `Renderer`; `Color color = GetComponent<Renderer>().material.GetColor();`
- `AiNPC` line 942: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.5f);`
- `AiNPC` line 943: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, Color.clear * 0f);`
- `AiNPC` line 944: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.15f);`
- `AiNPC` line 1030: targets `Rigidbody`; `if (!currentEngine.getPlayerMove() && (bool)GetComponent<Rigidbody>())`
- `AiNPC` line 1032: targets `Rigidbody`; `GetComponent<Rigidbody>().freezeRotation = false;`
- `AiNPC` line 1033: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `AiNPC` line 1035: targets `Rigidbody`; `GetComponent<Rigidbody>().AddForce(vecForward);`
- `AiNPC` line 1087: targets `AiMovePoint`; `AiMovePoint isWayPoint  = waypoint.GetComponent<AiMovePoint>();`
- `AiNPC` line 1100: targets `AiMovePoint`; `var _isWayPoint = _waypoint.GetComponent<AiMovePoint>();`
- `AiNPC` line 1221: targets `GoalCapCollision`; `GoalCapCollision goalCapCollision = (GoalCapCollision)ScoreTergetFinal.GetComponent(typeof(GoalCapCollision));`
- `AiNPC` line 1345: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `AiNPC` line 1347: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `AiNPC` line 1350: targets `Renderer`; `else if ((bool)GetComponent<Renderer>())`
- `AiNPC` line 1352: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `AiNPC` line 1361: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `AiNPC` line 1366: targets `RingHit`; `var isRingTrig = ring.GetComponent<RingHit>();`
- `AiNPC` line 1377: targets `RingHit`; `var isRingTrig = hoop.GetComponent<RingHit>();`
- `AiNPC` line 1437: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentLevel.GetComponent(typeof(GenerelLevelScript));`
- `AiNPC` line 1450: targets `Rigidbody`; `if ((bool)currentEngine && currentEngine.getPlayerMove() && !(GetComponent<Rigidbody>().velocity.magnitude >= 5E-09f) && !(Time.time <= minStopTime))`
- `AiNPC` line 1485: targets `Rigidbody`; `if (GetComponent<Rigidbody>().velocity.x > 5E-09f || !(GetComponent<Rigidbody>().velocity.z <= 5E-09f))`
- `AiNPC` line 1487: targets `Rigidbody`; `gunFireTergetVec = GetComponent<Rigidbody>().velocity.normalized;`
- `airStrike` line 58: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `airStrike` line 64: targets `Projector`; `Projector projector = (Projector)GetComponent(typeof(Projector));`
- `airStrike` line 70: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `airStrike` line 82: targets `CrateHit`; `CrateHit crateHit = (CrateHit)array2[i].gameObject.GetComponent(typeof(CrateHit));`
- `airStrike` line 83: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)array2[i].gameObject.GetComponent(typeof(AiNPC));`
- `airStrike` line 100: targets `Rigidbody`; `if ((bool)array2[i].GetComponent<Rigidbody>())`
- `airStrike` line 102: targets `Rigidbody`; `array2[i].GetComponent<Rigidbody>().AddExplosionForce(power, position, radius, 100f);`
- `BallPadScript` line 38: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `BallPadScript` line 41: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `BallPadScript` line 43: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `BoundingBoxCollision` line 22: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `BoundingBoxCollision` line 36: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.GetComponent(typeof(GenerelLevelScript));`
- `BoundingBoxCollision` line 38: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `BoundingBoxCollision` line 39: targets `roketScript`; `roketScript roketScript2 = (roketScript)otherCollider.gameObject.GetComponent(typeof(roketScript));`
- `BoundingBoxCollision` line 40: targets `GranedScript`; `GranedScript granedScript = (GranedScript)otherCollider.gameObject.GetComponent(typeof(GranedScript));`
- `BoundingBoxCollision` line 41: targets `CrateHit`; `CrateHit crateHit = (CrateHit)otherCollider.gameObject.GetComponent(typeof(CrateHit));`
- `BoundingBoxCollision` line 46: targets `Rigidbody`; `gameObject.GetComponent<Rigidbody>().isKinematic = false;`
- `BoundingBoxCollision` line 48: targets `Rigidbody`; `Vector3 velocity = gameObject.GetComponent<Rigidbody>().velocity;`
- `BoundingBoxCollision` line 50: targets `Rigidbody`; `Vector3 vector2 = (gameObject.GetComponent<Rigidbody>().velocity = velocity);`
- `BoundingBoxCollision` line 52: targets `Rigidbody`; `Vector3 velocity2 = gameObject.GetComponent<Rigidbody>().velocity;`
- `BoundingBoxCollision` line 54: targets `Rigidbody`; `Vector3 vector4 = (gameObject.GetComponent<Rigidbody>().velocity = velocity2);`
- `BoundingBoxCollision` line 56: targets `Rigidbody`; `Vector3 velocity3 = gameObject.GetComponent<Rigidbody>().velocity;`
- `BoundingBoxCollision` line 58: targets `Rigidbody`; `Vector3 vector6 = (gameObject.GetComponent<Rigidbody>().velocity = velocity3);`
- `BoxPadScript` line 14: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `BoxPadScript` line 17: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `BoxPadScript` line 19: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `CameraScript` line 82: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CameraScript` line 83: targets `Camera`; `if ((bool)GetComponent<Camera>())`
- `CameraScript` line 85: targets `Camera`; `defultFov = GetComponent<Camera>().fieldOfView;`
- `CameraScript` line 86: targets `Camera`; `GetComponent<Camera>().clearFlags = CameraClearFlags.Nothing;`
- `CameraScript` line 87: targets `Camera`; `GetComponent<Camera>().depth = 0f;`
- `CameraScript` line 88: targets `Camera`; `GetComponent<Camera>().cullingMask = 4096;`
- `CameraScript` line 89: targets `Camera`; `GetComponent<Camera>().cullingMask = ~GetComponent<Camera>().cullingMask;`
- `CameraScript` line 143: targets `Camera`; `if ((bool)GetComponent<Camera>())`
- `CameraScript` line 147: targets `Camera`; `GetComponent<Camera>().fieldOfView = defultFov;`
- `CameraScript` line 151: targets `Camera`; `GetComponent<Camera>().fieldOfView = fov;`
- `CameraScript` line 280: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)target.GetComponent(typeof(AiNPC));`
- `CameraScript` line 283: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 74: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 78: targets `Collider`; `vecLevelBoundMax = ground.transform.Find().GetComponent<Collider>().bounds.max;`
- `CrateHit` line 79: targets `Collider`; `vecLevelBoundMin = ground.transform.Find().GetComponent<Collider>().bounds.min;`
- `CrateHit` line 136: targets `Rigidbody`; `if ((bool)currentCrateItemObj.GetComponent<Rigidbody>())`
- `CrateHit` line 138: targets `Rigidbody`; `currentCrateItemObj.GetComponent<Rigidbody>().isKinematic = true;`
- `CrateHit` line 139: targets `Rigidbody`; `currentCrateItemObj.GetComponent<Rigidbody>().useGravity = false;`
- `CrateHit` line 142: targets `Collider`; `if ((bool)currentCrateItemObj.GetComponent<Collider>())`
- `CrateHit` line 144: targets `Collider`; `currentCrateItemObj.GetComponent<Collider>().isTrigger = true;`
- `CrateHit` line 160: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 161: targets `Collider`; `vecBoundMax = GetComponent<Collider>().bounds.max;`
- `CrateHit` line 162: targets `Collider`; `vecBoundMin = GetComponent<Collider>().bounds.min;`
- `CrateHit` line 163: targets `Animation`; `if ((bool)GetComponent<Animation>())`
- `CrateHit` line 165: targets `Animation`; `GetComponent<Animation>().playAutomatically = false;`
- `CrateHit` line 166: targets `Animation`; `GetComponent<Animation>().Stop();`
- `CrateHit` line 172: targets `Collider`; `vecLevelBoundMax = ground.transform.Find().GetComponent<Collider>().bounds.max;`
- `CrateHit` line 173: targets `Collider`; `vecLevelBoundMin = ground.transform.Find().GetComponent<Collider>().bounds.min;`
- `CrateHit` line 182: targets `Renderer`; `boxChild.gameObject.GetComponent< Renderer> ().enabled = true;`
- `CrateHit` line 185: targets `Renderer`; `var boxRenderer  = boxChild.gameObject.GetComponent<Renderer> ();`
- `CrateHit` line 216: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)hitBy.GetComponent(typeof(AiNPC));`
- `CrateHit` line 241: targets `GeneralCollision`; `GeneralCollision generalColliderScript  = contact.otherCollider.gameObject.GetComponent<GeneralCollision>();`
- `CrateHit` line 242: targets `GeneralPlaneCollision`; `GeneralPlaneCollision planeColliderScript  = contact.otherCollider.gameObject.GetComponent<GeneralPlaneCollision>();`
- `CrateHit` line 243: targets `WaterTouch`; `WaterTouch waterPlane  = contact.otherCollider.gameObject.GetComponent<WaterTouch>();`
- `CrateHit` line 269: targets `Renderer`; `boxChild.gameObject.GetComponent<Renderer>().enabled = true;`
- `CrateHit` line 272: targets `Rigidbody`; `var rb = GetComponent<Rigidbody>();`
- `CrateHit` line 279: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `CrateHit` line 308: targets `ColliderScript`; `ColliderScript colliderScript = (ColliderScript)other.gameObject.GetComponent(typeof(ColliderScript));`
- `CrateHit` line 310: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `CrateHit` line 311: targets `roketScript`; `roketScript roketScript2 = (roketScript)other.gameObject.GetComponent(typeof(roketScript));`
- `CrateHit` line 312: targets `GranedScript`; `GranedScript granedScript = (GranedScript)other.gameObject.GetComponent(typeof(GranedScript));`
- `CrateHit` line 313: targets `airStrike`; `airStrike airStrike2 = (airStrike)other.gameObject.GetComponent(typeof(airStrike));`
- `CrateHit` line 314: targets `WaterTouch`; `WaterTouch waterTouch = (WaterTouch)other.gameObject.GetComponent(typeof(WaterTouch));`
- `CrateHit` line 320: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 386: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 393: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CrateHit` line 410: targets `Renderer`; `if ((bool)currentCrateItemObj.GetComponent<Renderer>())`
- `CrateHit` line 412: targets `Renderer`; `currentCrateItemObj.GetComponent<Renderer>().enabled = true;`
- `CrateHit` line 442: targets `Animation`; `GetComponent<Animation>().enabled = true;`
- `CrateHit` line 443: targets `Animation`; `GetComponent<Animation>().Play();`
- `CreditScript` line 55: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `CreditScript` line 60: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `CreditScript` line 72: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `CTutorial` line 356: targets `Rigidbody`; `((Component)m_objInstructor).GetComponent<Rigidbody>().AddForce(Vector3.up * 150f);`
- `cursorAnimScript` line 26: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `cursorAnimScript` line 28: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `cursorAnimScript` line 34: targets `Renderer`; `GetComponent<Renderer>().material.color = Color.white;`
- `cursorAnimScript` line 35: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `cursorAnimScript` line 37: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `cursorAnimScript` line 40: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `cursorAnimScript` line 42: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `cursorAnimScript` line 70: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `cursorAnimScript` line 72: targets `Renderer`; `GetComponent<Renderer>().material.mainTexture = texCursor[num];`
- `DepthCamera` line 14: targets `Camera`; `if ((bool)GetComponent<Camera>())`
- `DepthCamera` line 16: targets `Camera`; `GetComponent<Camera>().clearFlags = CameraClearFlags.Nothing;`
- `DepthCamera` line 17: targets `Camera`; `GetComponent<Camera>().depth = -1f;`
- `DepthCamera` line 18: targets `Camera`; `GetComponent<Camera>().cullingMask = int.MinValue;`
- `explotion` line 49: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emit = true;`
- `explotion` line 51: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `explotion` line 57: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `explotion` line 69: targets `CrateHit`; `CrateHit crateHit = (CrateHit)array2[i].gameObject.GetComponent(typeof(CrateHit));`
- `explotion` line 70: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)array2[i].gameObject.GetComponent(typeof(AiNPC));`
- `explotion` line 87: targets `Rigidbody`; `if ((bool)array2[i].GetComponent<Rigidbody>())`
- `explotion` line 89: targets `Rigidbody`; `array2[i].GetComponent<Rigidbody>().AddExplosionForce(power, position, radius, 100f);`
- `fastCollisionDetect` line 28: targets `Rigidbody`; `myRigidbody = GetComponent<Rigidbody>();`
- `fastCollisionDetect` line 30: targets `Collider`; `minimumExtent = Mathf.Min(Mathf.Min(GetComponent<Collider>().bounds.extents.x, GetComponent<Collider>().bounds.extents.y), GetComponent<Collider>().bounds.extents.z);`
- `FireAnimScript` line 29: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `FireAnimScript` line 31: targets `Renderer`; `GetComponent<Renderer>().material.color = Color.white;`
- `FireAnimScript` line 32: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `FireAnimScript` line 34: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `FireAnimScript` line 37: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `FireAnimScript` line 54: targets `Renderer`; `return (Texture2D)GetComponent<Renderer>().material.mainTexture;`
- `FireAnimScript` line 65: targets `Renderer`; `GetComponent<Renderer>().material.mainTexture = texCursor[num];`
- `FireAnimScript` line 70: targets `Renderer`; `GetComponent<Renderer>().material.mainTexture = emptytex;`
- `FireAnimScript` line 71: targets `Renderer`; `GetComponent<Renderer>().material.color = new Color(0f, 0f, 0f, 0f);`
- `GameWorld` line 344: targets `AudioSource`; `if ((bool)GetComponent<AudioSource>())`
- `GameWorld` line 389: targets `AudioSource`; `GetComponent<AudioSource>().Stop();`
- `GameWorld` line 390: targets `AudioSource`; `GetComponent<AudioSource>().clip = audioclip;`
- `GameWorld` line 391: targets `AudioSource`; `GetComponent<AudioSource>().Play();`
- `GameWorld` line 396: targets `AudioSource`; `return GetComponent<AudioSource>();`
- `GameWorld` line 401: targets `AudioSource`; `GetComponent<AudioSource>().enabled = bEnable;`
- `GameWorld` line 473: targets `CameraScript`; `return (CameraScript)mycamobj.GetComponent(typeof(CameraScript));`
- `GameWorld` line 481: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `GameWorld` line 493: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `GameWorld` line 534: targets `AudioSource`; `GetComponent<AudioSource>().ignoreListenerVolume = true;`
- `GameWorld` line 535: targets `AudioSource`; `GetComponent<AudioSource>().volume = 1f;`
- `GameWorld` line 537: targets `Projector`; `shadowpoj = (Projector)GameObject.Find().GetComponent(typeof(Projector));`
- `GameWorld` line 566: targets `GoalCollision`; `GoalCollision goalCollision = (GoalCollision)transform.GetComponent(typeof(GoalCollision));`
- `GameWorld` line 576: targets `GoalCollision`; `GoalCollision goalCollision = (GoalCollision)transform.GetComponent(typeof(GoalCollision));`
- `GameWorld` line 659: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `GameWorld` line 662: targets `Collider`; `gLevelBoundMax = currentGameLevel.transform.Find().GetComponent<Collider>().bounds.max;`
- `GameWorld` line 663: targets `Collider`; `gLevelBoundMin = currentGameLevel.transform.Find().GetComponent<Collider>().bounds.min;`
- `GameWorld` line 765: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentGameLevel.GetComponent(typeof(GenerelLevelScript));`
- `GameWorld` line 1363: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)currentGameLevel.GetComponent(typeof(GenerelLevelScript));`
- `GameWorld` line 1386: targets `rotateAroundCam`; `engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1395: targets `rotateAroundCam`; `engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1404: targets `rotateAroundCam`; `engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1413: targets `rotateAroundCam`; `engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1422: targets `rotateAroundCam`; `engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1431: targets `rotateAroundCam`; `engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1507: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));`
- `GameWorld` line 1515: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));`
- `GameWorld` line 1523: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));`
- `GameWorld` line 1536: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.white;`
- `GameWorld` line 1537: targets `Projector`; `projector01 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1542: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.red;`
- `GameWorld` line 1543: targets `Projector`; `projector02 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1548: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.green;`
- `GameWorld` line 1549: targets `Projector`; `projector03 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1554: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.blue;`
- `GameWorld` line 1555: targets `Projector`; `projector04 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1560: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.yellow;`
- `GameWorld` line 1561: targets `Projector`; `projector05 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1566: targets `Renderer`; `levelBall.GetComponent<Renderer>().material.color = Color.magenta * 0.5f;`
- `GameWorld` line 1567: targets `Projector`; `projector06 = (Projector)shadowProjector2.gameObject.GetComponent(typeof(Projector));`
- `GameWorld` line 1619: targets `rotateAroundCam`; `engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1632: targets `rotateAroundCam`; `engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1645: targets `rotateAroundCam`; `engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1658: targets `rotateAroundCam`; `engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1671: targets `rotateAroundCam`; `engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1684: targets `rotateAroundCam`; `engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1729: targets `rotateAroundCam`; `engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1742: targets `rotateAroundCam`; `engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1755: targets `rotateAroundCam`; `engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1768: targets `rotateAroundCam`; `engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1781: targets `rotateAroundCam`; `engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 1794: targets `rotateAroundCam`; `engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2021: targets `rotateAroundCam`; `engine1 = (rotateAroundCam)player1.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2032: targets `rotateAroundCam`; `engine2 = (rotateAroundCam)player2.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2043: targets `rotateAroundCam`; `engine3 = (rotateAroundCam)player3.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2054: targets `rotateAroundCam`; `engine4 = (rotateAroundCam)player4.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2065: targets `rotateAroundCam`; `engine5 = (rotateAroundCam)player5.GetComponent(typeof(rotateAroundCam));`
- `GameWorld` line 2076: targets `rotateAroundCam`; `engine6 = (rotateAroundCam)player6.GetComponent(typeof(rotateAroundCam));`
- `GeneralBoarderCollision` line 14: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GeneralBoarderCollision` line 16: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GeneralBoarderCollision` line 17: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GeneralBoarderCollision` line 20: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `GeneralBoarderCollision` line 22: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `GeneralBoarderCollision` line 23: targets `Renderer`; `Color color = GetComponent<Renderer>().material.GetColor();`
- `GeneralBoarderCollision` line 24: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color);`
- `GeneralBoarderCollision` line 25: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, Color.clear * 0.1f);`
- `GeneralBoarderCollision` line 26: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.05f);`
- `GeneralBoarderCollision` line 31: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `GeneralBoarderCollision` line 36: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GeneralBoarderCollision` line 42: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `GeneralBoarderCollision` line 45: targets `Renderer`; `GetComponent<Renderer>().receiveShadows = true;`
- `GeneralCollision` line 14: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GeneralCollision` line 16: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GeneralCollision` line 17: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GeneralCollision` line 22: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `GeneralCollision` line 31: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)contacts[i].otherCollider.GetComponent(typeof(AiNPC));`
- `GeneralCollision` line 35: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GeneralCollision` line 36: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.gameObject.GetComponent(typeof(GenerelLevelScript));`
- `GeneralFenceCollision` line 14: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GeneralFenceCollision` line 16: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GeneralFenceCollision` line 17: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GeneralFenceCollision` line 20: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `GeneralFenceCollision` line 22: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `GeneralFenceCollision` line 23: targets `Renderer`; `Color color = GetComponent<Renderer>().material.GetColor();`
- `GeneralFenceCollision` line 24: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, new Color(1f, 1f, 1f, 0f) * color * 0.25f);`
- `GeneralFenceCollision` line 25: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, new Color(1f, 1f, 1f, 0f) * 0.1f);`
- `GeneralFenceCollision` line 26: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.05f);`
- `GeneralFenceCollision` line 31: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `GeneralFenceCollision` line 40: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)contacts[i].otherCollider.GetComponent(typeof(AiNPC));`
- `GeneralPlaneCollision` line 16: targets `Renderer`; `GetComponent<Renderer>().receiveShadows = true;`
- `GeneralPlaneCollision` line 17: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GeneralPlaneCollision` line 19: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GeneralPlaneCollision` line 20: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GeneralPlaneCollision` line 23: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `GeneralPlaneCollision` line 25: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `GeneralPlaneCollision` line 27: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.5f);`
- `GeneralPlaneCollision` line 28: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.05f);`
- `GeneralPlaneCollision` line 29: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.15f);`
- `GeneralPlaneCollision` line 30: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.1f);`
- `GeneralPlaneCollision` line 39: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GeneralPlaneCollision` line 45: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `GeneralPlaneCollision` line 75: targets `Renderer`; `GetComponent<Renderer>().receiveShadows = true;`
- `GeneralPlaneCollision` line 81: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GeneralPlaneCollision` line 88: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `GeneralPowerUpsRederer` line 14: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `GeneralPowerUpsRederer` line 16: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `GeneralPowerUpsRederer` line 18: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.3f);`
- `GeneralPowerUpsRederer` line 19: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.45f);`
- `GeneralPowerUpsRederer` line 20: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color * 0.5f);`
- `GeneralPowerUpsRederer` line 21: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.075f);`
- `GenerelLevelScript` line 117: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GenerelLevelScript` line 133: targets `AudioSource`; `asrc = (AudioSource)GetComponent(typeof(AudioSource));`
- `GenerelLevelScript` line 147: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GenerelLevelScript` line 203: targets `RingHit`; `var isRingTrig = ring.GetComponent<RingHit>();`
- `GenerelLevelScript` line 235: targets `RingHit`; `var isRingTrig  = ring.GetComponent<RingHit>();`
- `GenerelLevelScript` line 290: targets `BallPadScript`; `BallPadScript ballPadScript = (BallPadScript)spawnPadPositionList[i].GetComponent(typeof(BallPadScript));`
- `GenerelLevelScript` line 321: targets `BallPadScript`; `BallPadScript ballPadScript = (BallPadScript)transform.GetComponent(typeof(BallPadScript));`
- `GenerelLevelScript` line 324: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)levelBall.GetComponent(typeof(AiNPC));`
- `GenerelLevelScript` line 325: targets `Rigidbody`; `if ((bool)levelBall.GetComponent<Rigidbody>())`
- `GenerelLevelScript` line 327: targets `Rigidbody`; `levelBall.GetComponent<Rigidbody>().isKinematic = true;`
- `GenerelLevelScript` line 334: targets `Rigidbody`; `levelBall.GetComponent<Rigidbody>().isKinematic = false;`
- `GenerelLevelScript` line 336: targets `Rigidbody`; `Vector3 velocity = levelBall.GetComponent<Rigidbody>().velocity;`
- `GenerelLevelScript` line 338: targets `Rigidbody`; `Vector3 vector4 = (levelBall.GetComponent<Rigidbody>().velocity = velocity);`
- `GenerelLevelScript` line 340: targets `Rigidbody`; `Vector3 velocity2 = levelBall.GetComponent<Rigidbody>().velocity;`
- `GenerelLevelScript` line 342: targets `Rigidbody`; `Vector3 vector6 = (levelBall.GetComponent<Rigidbody>().velocity = velocity2);`
- `GenerelLevelScript` line 344: targets `Rigidbody`; `Vector3 velocity3 = levelBall.GetComponent<Rigidbody>().velocity;`
- `GenerelLevelScript` line 346: targets `Rigidbody`; `Vector3 vector8 = (levelBall.GetComponent<Rigidbody>().velocity = velocity3);`
- `GenerelLevelScript` line 347: targets `Rigidbody`; `levelBall.GetComponent<Rigidbody>().useGravity = true;`
- `GenerelLevelScript` line 384: targets `AiNPC`; `var isball = ball.GetComponent<AiNPC>();`
- `GenerelLevelScript` line 400: targets `CrateHit`; `var Box = PowerUpsBox.GetComponent<CrateHit>();`
- `GenerelLevelScript` line 429: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GenerelLevelScript` line 444: targets `RingHit`; `var isRingTrighoop = hoop.GetComponent<RingHit>();`
- `GenerelLevelScript` line 456: targets `RingHit`; `var isRingTrig = ring.GetComponent<RingHit>();`
- `GenerelLevelScript` line 542: targets `GoalCapCollision`; `GoalCapCollision goalCapCollision = (GoalCapCollision)transform5.GetComponent(typeof(GoalCapCollision));`
- `GenerelLevelScript` line 544: targets `Renderer`; `goalCapCollision.GetComponent<Renderer>().enabled = true;`
- `GenerelLevelScript` line 545: targets `Collider`; `goalCapCollision.GetComponent<Collider>().isTrigger = false;`
- `GenerelLevelScript` line 547: targets `GoalCollision`; `GoalCollision goalCollision = (GoalCollision)this.transform.Find().GetComponent(typeof(GoalCollision));`
- `GenerelLevelScript` line 562: targets `Renderer`; `this.transform.Find().GetComponent<Renderer>().enabled = true;`
- `GoalCapCollision` line 34: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GoalCapCollision` line 36: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GoalCapCollision` line 37: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GoalCapCollision` line 40: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `GoalCapCollision` line 42: targets `Collider`; `GetComponent<Collider>().isTrigger = false;`
- `GoalCapCollision` line 43: targets `Collider`; `Bounds bounds = GetComponent<Collider>().bounds;`
- `GoalCapCollision` line 53: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCapCollision` line 55: targets `AudioSource`; `asrc = (AudioSource)GetComponent(typeof(AudioSource));`
- `GoalCapCollision` line 65: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.gameObject.GetComponent(typeof(GenerelLevelScript));`
- `GoalCapCollision` line 68: targets `Collider`; `GetComponent<Collider>().isTrigger = false;`
- `GoalCapCollision` line 69: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `GoalCapCollision` line 74: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `GoalCapCollision` line 75: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `GoalCapCollision` line 77: targets `GoalCollision`; `GoalCollision goalCollision = (GoalCollision)transform.parent.Find().GetComponent(typeof(GoalCollision));`
- `GoalCapCollision` line 80: targets `Collider`; `goalCollision.GetComponent<Collider>().isTrigger = true;`
- `GoalCapCollision` line 81: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 58: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `GoalCollision` line 60: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = true;`
- `GoalCollision` line 68: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `GoalCollision` line 70: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = false;`
- `GoalCollision` line 74: targets `Rigidbody`; `Vector3 velocity = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;`
- `GoalCollision` line 76: targets `Rigidbody`; `Vector3 vector4 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity);`
- `GoalCollision` line 78: targets `Rigidbody`; `Vector3 velocity2 = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;`
- `GoalCollision` line 80: targets `Rigidbody`; `Vector3 vector6 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity2);`
- `GoalCollision` line 82: targets `Rigidbody`; `Vector3 velocity3 = playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity;`
- `GoalCollision` line 84: targets `Rigidbody`; `Vector3 vector8 = (playerObject.GetComponent<Rigidbody>().GetComponent<Rigidbody>().velocity = velocity3);`
- `GoalCollision` line 99: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `GoalCollision` line 101: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `GoalCollision` line 102: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `GoalCollision` line 105: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `GoalCollision` line 107: targets `Collider`; `GetComponent<Collider>().isTrigger = false;`
- `GoalCollision` line 108: targets `Collider`; `Bounds bounds = GetComponent<Collider>().bounds;`
- `GoalCollision` line 112: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `GoalCollision` line 114: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `GoalCollision` line 151: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `GoalCollision` line 157: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 168: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `GoalCollision` line 170: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = true;`
- `GoalCollision` line 187: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `GoalCollision` line 189: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().AddForce(new Vector3(1f, 1f, 1f) * 1000f);`
- `GoalCollision` line 192: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 203: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 210: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)playerObject.GetComponent(typeof(AiNPC));`
- `GoalCollision` line 213: targets `AiNPC`; `AiNPC aiNPC2 = (AiNPC)playerObject.GetComponent(typeof(AiNPC));`
- `GoalCollision` line 221: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 226: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GoalCollision` line 237: targets `ParticleRenderer`; `ParticleRenderer particleRenderer = (ParticleRenderer)goalPerticleSystem.GetComponent(typeof(ParticleRenderer));`
- `GoalCollision` line 238: targets `ParticleAnimator`; `ParticleAnimator particleAnimator = (ParticleAnimator)goalPerticleSystem.GetComponent(typeof(ParticleAnimator));`
- `GoalCollision` line 243: targets `Renderer`; `reference = playerObject.GetComponent<Renderer>().material.color;`
- `GoalCollision` line 245: targets `Renderer`; `reference2 = playerObject.GetComponent<Renderer>().material.color;`
- `GoalCollision` line 247: targets `Renderer`; `reference3 = playerObject.GetComponent<Renderer>().material.color;`
- `GoalCollision` line 276: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GranedScript` line 79: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `GranedScript` line 83: targets `Collider`; `vecBoundMax = levelGround.transform.Find().GetComponent<Collider>().bounds.max;`
- `GranedScript` line 84: targets `Collider`; `vecBoundMin = levelGround.transform.Find().GetComponent<Collider>().bounds.min;`
- `mnuChallenge` line 38: targets `mnuMain`; `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
- `mnuInGameLevelSection` line 122: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuInGameLevelSection` line 129: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuInGameLevelSection` line 164: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuInGameLevelSection` line 171: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuInGameLevelSection` line 180: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuMain` line 129: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMain` line 131: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuMain` line 138: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMain` line 140: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuMain` line 256: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuMain` line 287: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMain` line 289: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuMain` line 292: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuMain` line 308: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMain` line 310: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuMain` line 442: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuMultiPlayer` line 137: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMultiPlayer` line 139: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuMultiPlayer` line 143: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuMultiPlayer` line 150: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuMultiPlayer` line 152: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuMultiPlayer` line 198: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuOption` line 38: targets `mnuMain`; `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
- `mnuProfile` line 38: targets `mnuMain`; `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
- `mnuScores` line 38: targets `mnuMain`; `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
- `mnuSelectLevel` line 85: targets `GUIText`; `guiTextLevelTitle = (GUIText)gameObject2.GetComponent(typeof(GUIText));`
- `mnuSelectLevel` line 99: targets `GUIText`; `guiTextLoad = (GUIText)gameObject4.GetComponent(typeof(GUIText));`
- `mnuSelectLevel` line 276: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `mnuSelectLevel` line 279: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuSelectLevel` line 281: targets `GUITexture`; `GetComponent<GUITexture>().enabled = true;`
- `mnuSelectLevel` line 332: targets `GUITexture`; `if ((bool)GetComponent<GUITexture>())`
- `mnuSelectLevel` line 334: targets `GUITexture`; `GetComponent<GUITexture>().enabled = false;`
- `mnuSelectLevel` line 403: targets `GUITexture`; `GetComponent<GUITexture>().texture = mnuItemLevel[curSelectedScrollItemIdx].texMenuItemLevelBg;`
- `mnuSinglePlayer` line 38: targets `mnuMain`; `mnuMain mnuMain2 = (mnuMain)GameObject.Find().GetComponent(typeof(mnuMain));`
- `MouseOrbit` line 42: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `MouseOrbit` line 44: targets `Rigidbody`; `GetComponent<Rigidbody>().freezeRotation = true;`
- `ParticleSystem` line 24: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emitterVelocityScale = 0f;`
- `ParticleSystem` line 25: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().maxEnergy = 1f;`
- `ParticleSystem` line 26: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().minEnergy = 1f;`
- `ParticleSystem` line 27: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().maxSize = 1f;`
- `ParticleSystem` line 28: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().minSize = 1f;`
- `ParticleSystem` line 29: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().minEmission = 1f;`
- `ParticleSystem` line 30: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().maxEmission = 1f;`
- `ParticleSystem` line 31: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().localVelocity = vector * 20f;`
- `ParticleSystem` line 32: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().worldVelocity = Vector3.zero;`
- `ParticleSystem` line 33: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().rndVelocity = Vector3.zero;`
- `ParticleSystem` line 34: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().useWorldSpace = true;`
- `ParticleSystem` line 35: targets `ParticleRenderer`; `ParticleRenderer particleRenderer = (ParticleRenderer)GetComponent(typeof(ParticleRenderer));`
- `ParticleSystem` line 40: targets `ParticleAnimator`; `ParticleAnimator particleAnimator = (ParticleAnimator)GetComponent(typeof(ParticleAnimator));`
- `ParticleSystem` line 49: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emit = false;`
- `ParticleSystem` line 54: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emit = true;`
- `ParticleSystem` line 59: targets `ParticleEmitter`; `if (!((float)GetComponent<ParticleEmitter>().particleCount <= GetComponent<ParticleEmitter>().maxEmission))`
- `ParticleSystem` line 61: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emit = false;`
- `ParticleSystem` line 67: targets `ParticleEmitter`; `Particle[] particles = GetComponent<ParticleEmitter>().particles;`
- `ParticleSystem` line 68: targets `ParticleEmitter`; `if (id < GetComponent<ParticleEmitter>().particleCount)`
- `pericleCollider` line 14: targets `Rigidbody`; `Rigidbody component = other.GetComponent<Rigidbody>();`
- `PerticaleScript` line 15: targets `ParticleEmitter`; `if ((bool)GetComponent<ParticleEmitter>())`
- `PerticaleScript` line 17: targets `ParticleEmitter`; `GetComponent<ParticleEmitter>().emit = false;`
- `ProcMeshRay` line 103: targets `MeshFilter`; `procMeshFilter = (MeshFilter)GetComponent(typeof(MeshFilter));`
- `RingHit` line 109: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `RingHit` line 110: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `RingHit` line 112: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `RingHit` line 113: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `RingHit` line 116: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `RingHit` line 118: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `RingHit` line 119: targets `Collider`; `BoxCollider boxCollider = (BoxCollider)GetComponent<Collider>();`
- `RingHit` line 121: targets `Collider`; `Bounds bounds = GetComponent<Collider>().bounds;`
- `RingHit` line 125: targets `Renderer`; `if ((bool)GetComponent<Renderer>())`
- `RingHit` line 127: targets `Renderer`; `GetComponent<Renderer>().enabled = false;`
- `RingHit` line 140: targets `Renderer`; `scoreIndicatorScript.GetComponent<Renderer>().enabled = false;`
- `RingHit` line 149: targets `Renderer`; `scoreIndicatorScript.GetComponent<Renderer>().enabled = false;`
- `RingHit` line 162: targets `Renderer`; `fireAnimMesh.GetComponent<Renderer>().material = fireAnimScript.gameObject.GetComponent<Renderer>().material;`
- `RingHit` line 175: targets `Renderer`; `RingMesh.GetComponent<Renderer>().material = fireAnimScript.gameObject.GetComponent<Renderer>().material;`
- `RingHit` line 181: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.gameObject.GetComponent(typeof(GenerelLevelScript));`
- `RingHit` line 183: targets `Renderer`; `RingMesh.GetComponent<Renderer>().material.color = ringDisableColor;`
- `RingHit` line 184: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `RingHit` line 212: targets `ParticleRenderer`; `ParticleRenderer particleRenderer = (ParticleRenderer)ringPerticleSystem.GetComponent(typeof(ParticleRenderer));`
- `RingHit` line 213: targets `ParticleAnimator`; `ParticleAnimator particleAnimator = (ParticleAnimator)ringPerticleSystem.GetComponent(typeof(ParticleAnimator));`
- `RingHit` line 222: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `RingHit` line 223: targets `CrateHit`; `CrateHit crateHit = (CrateHit)other.gameObject.GetComponent(typeof(CrateHit));`
- `RingHit` line 229: targets `Rigidbody`; `Vector3 velocity = gameObject.GetComponent<Rigidbody>().velocity;`
- `RingHit` line 230: targets `Collider`; `Vector3 vector = gameObject.transform.position + velocity.normalized * gameObject.GetComponent<Collider>().bounds.extents.x;`
- `RingHit` line 248: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `RingHit` line 257: targets `Rigidbody`; `Vector3 velocity = gameObject.GetComponent<Rigidbody>().velocity;`
- `RingHit` line 258: targets `Collider`; `Vector3 vector = gameObject.transform.position - velocity.normalized * gameObject.GetComponent<Collider>().bounds.extents.x;`
- `RingHit` line 280: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `RingRigidBody` line 14: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `RingRigidBody` line 16: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `RingRigidBody` line 17: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `RingRigidBody` line 20: targets `Renderer`; `if ((bool)GetComponent<Renderer>() && (bool)GetComponent<Renderer>().material)`
- `RingRigidBody` line 22: targets `Renderer`; `GetComponent<Renderer>().material.shader = Shader.Find();`
- `RingRigidBody` line 23: targets `Renderer`; `Color color = GetComponent<Renderer>().material.GetColor();`
- `RingRigidBody` line 24: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, color);`
- `RingRigidBody` line 25: targets `Renderer`; `GetComponent<Renderer>().material.SetColor(, Color.clear * 0.1f);`
- `RingRigidBody` line 26: targets `Renderer`; `GetComponent<Renderer>().material.SetFloat(, 0.05f);`
- `RingRigidBody` line 31: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `RingRigidBody` line 40: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)contacts[i].otherCollider.GetComponent(typeof(AiNPC));`
- `RingRigidBody` line 44: targets `GameWorld`; `GameWorld gameWorld = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `RingRigidBody` line 45: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.gameObject.GetComponent(typeof(GenerelLevelScript));`
- `roketScript` line 50: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `roketScript` line 54: targets `Collider`; `vecBoundMax = levelGround.transform.Find().GetComponent<Collider>().bounds.max;`
- `roketScript` line 55: targets `Collider`; `vecBoundMin = levelGround.transform.Find().GetComponent<Collider>().bounds.min;`
- `roketScript` line 80: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)contacts[i].otherCollider.gameObject.GetComponent(typeof(AiNPC));`
- `roketScript` line 83: targets `Rigidbody`; `Rigidbody component = contacts[i].otherCollider.gameObject.GetComponent<Rigidbody>();`
- `roketScript` line 84: targets `Rigidbody`; `component.AddForce(GetComponent<Rigidbody>().velocity * 150f);`
- `roketScript` line 93: targets `Renderer`; `GetComponent<Renderer>().enabled = true;`
- `rotateAroundCam` line 523: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `rotateAroundCam` line 628: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `rotateAroundCam` line 630: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = false;`
- `rotateAroundCam` line 631: targets `Rigidbody`; `lastSavedVelocity = playerObject.GetComponent<Rigidbody>().velocity;`
- `rotateAroundCam` line 632: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().velocity = new Vector3(0f, 0f, 0f);`
- `rotateAroundCam` line 633: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = true;`
- `rotateAroundCam` line 643: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `rotateAroundCam` line 645: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = true;`
- `rotateAroundCam` line 650: targets `Rigidbody`; `if ((bool)playerObject.GetComponent<Rigidbody>())`
- `rotateAroundCam` line 652: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().isKinematic = false;`
- `rotateAroundCam` line 653: targets `Rigidbody`; `playerObject.GetComponent<Rigidbody>().velocity = lastSavedVelocity;`
- `rotateAroundCam` line 767: targets `GeneralBoarderCollision`; `GeneralBoarderCollision generalBoarderCollision = (GeneralBoarderCollision)hitInfo.collider.gameObject.GetComponent(typeof(GeneralBoarderCollision));`
- `rotateAroundCam` line 768: targets `FireAnimScript`; `FireAnimScript fireAnimScript = (FireAnimScript)hitInfo.collider.gameObject.GetComponent(typeof(FireAnimScript));`
- `rotateAroundCam` line 769: targets `WaterTouch`; `WaterTouch waterTouch = (WaterTouch)hitInfo.collider.gameObject.GetComponent(typeof(WaterTouch));`
- `rotateAroundCam` line 782: targets `Rigidbody`; `crateHit.gameObject.GetComponent<Rigidbody>().isKinematic = false;`
- `rotateAroundCam` line 783: targets `Rigidbody`; `crateHit.gameObject.GetComponent<Rigidbody>().useGravity = true;`
- `rotateAroundCam` line 789: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `rotateAroundCam` line 827: targets `RingHit`; `var isRingTrig = ring.GetComponent<RingHit>();`
- `rotateAroundCam` line 862: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `rotateAroundCam` line 865: targets `GenerelLevelScript`; `groundScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `rotateAroundCam` line 881: targets `AiNPC`; `aiPlayerScript = (AiNPC)ball.GetComponent(typeof(AiNPC));`
- `rotateAroundCam` line 890: targets `Camera`; `cx = (float)mycamscript.GetComponent<Camera>().pixelWidth / 2f;`
- `rotateAroundCam` line 891: targets `Camera`; `cy = (float)mycamscript.GetComponent<Camera>().pixelHeight / 2f;`
- `rotateAroundCam` line 937: targets `Renderer`; `arrow.GetComponent<Renderer>().enabled = true;`
- `rotateAroundCam` line 938: targets `Renderer`; `idText.GetComponent<Renderer>().enabled = true;`
- `rotateAroundCam` line 944: targets `Renderer`; `arrow.GetComponent<Renderer>().enabled = false;`
- `rotateAroundCam` line 945: targets `Renderer`; `idText.GetComponent<Renderer>().enabled = false;`
- `rotateAroundCam` line 948: targets `TextMesh`; `tm = (TextMesh)idText.transform.GetComponent(typeof(TextMesh));`
- `rotateAroundCam` line 959: targets `Animation`; `prefabBoxAnim.gameObject.GetComponent<Animation>().Rewind();`
- `rotateAroundCam` line 960: targets `Animation`; `prefabBoxAnim.gameObject.GetComponent<Animation>().Stop();`
- `rotateAroundCam` line 1027: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().enabled = false;`
- `rotateAroundCam` line 1041: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().enabled = true;`
- `rotateAroundCam` line 1042: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().material.color = lookupToonTable(powerRatio);`
- `rotateAroundCam` line 1046: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().enabled = false;`
- `rotateAroundCam` line 1060: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().enabled = true;`
- `rotateAroundCam` line 1061: targets `Renderer`; `arrow.transform.GetComponent<Renderer>().material.color = lookupToonTable(powerRatio);`
- `rotateAroundCam` line 1423: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)ground.GetComponent(typeof(GenerelLevelScript));`
- `shadowProjector` line 37: targets `Projector`; `proj = (Projector)GetComponent(typeof(Projector));`
- `skyBoxScript` line 14: targets `Renderer`; `GetComponent<Renderer>().receiveShadows = false;`
- `SkyRenderCamera` line 14: targets `Camera`; `if ((bool)GetComponent<Camera>())`
- `SkyRenderCamera` line 16: targets `Camera`; `GetComponent<Camera>().clearFlags = CameraClearFlags.Skybox;`
- `SkyRenderCamera` line 17: targets `Camera`; `GetComponent<Camera>().depth = -2f;`
- `SkyRenderCamera` line 18: targets `Camera`; `GetComponent<Camera>().cullingMask = 4096;`
- `SmoothLookAt` line 37: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `SmoothLookAt` line 39: targets `Rigidbody`; `GetComponent<Rigidbody>().freezeRotation = true;`
- `WaterTouch` line 23: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `WaterTouch` line 24: targets `Renderer`; `GetComponent<Renderer>().receiveShadows = true;`
- `WaterTouch` line 25: targets `Rigidbody`; `if ((bool)GetComponent<Rigidbody>())`
- `WaterTouch` line 27: targets `Rigidbody`; `GetComponent<Rigidbody>().isKinematic = true;`
- `WaterTouch` line 28: targets `Rigidbody`; `GetComponent<Rigidbody>().useGravity = false;`
- `WaterTouch` line 31: targets `Collider`; `if ((bool)GetComponent<Collider>())`
- `WaterTouch` line 33: targets `Collider`; `GetComponent<Collider>().isTrigger = true;`
- `WaterTouch` line 39: targets `AudioSource`; `asrc = (AudioSource)GetComponent(typeof(AudioSource));`
- `WaterTouch` line 51: targets `GameWorld`; `worldScript = (GameWorld)GameObject.Find().GetComponent(typeof(GameWorld));`
- `WaterTouch` line 52: targets `GenerelLevelScript`; `GenerelLevelScript generelLevelScript = (GenerelLevelScript)transform.parent.GetComponent(typeof(GenerelLevelScript));`
- `WaterTouch` line 54: targets `AiNPC`; `AiNPC aiNPC = (AiNPC)gameObject.GetComponent(typeof(AiNPC));`
- `WaterTouch` line 55: targets `roketScript`; `roketScript roketScript2 = (roketScript)other.gameObject.GetComponent(typeof(roketScript));`
- `WaterTouch` line 56: targets `GranedScript`; `GranedScript granedScript = (GranedScript)other.gameObject.GetComponent(typeof(GranedScript));`
- `WaterTouch` line 57: targets `CrateHit`; `CrateHit crateHit = (CrateHit)other.gameObject.GetComponent(typeof(CrateHit));`
- `WaterTouch` line 62: targets `Rigidbody`; `gameObject.GetComponent<Rigidbody>().isKinematic = false;`
- `WaterTouch` line 64: targets `Rigidbody`; `Vector3 velocity = gameObject.GetComponent<Rigidbody>().velocity;`
- `WaterTouch` line 66: targets `Rigidbody`; `Vector3 vector2 = (gameObject.GetComponent<Rigidbody>().velocity = velocity);`
- `WaterTouch` line 68: targets `Rigidbody`; `Vector3 velocity2 = gameObject.GetComponent<Rigidbody>().velocity;`
- `WaterTouch` line 70: targets `Rigidbody`; `Vector3 vector4 = (gameObject.GetComponent<Rigidbody>().velocity = velocity2);`
- `WaterTouch` line 72: targets `Rigidbody`; `Vector3 velocity3 = gameObject.GetComponent<Rigidbody>().velocity;`
- `WaterTouch` line 74: targets `Rigidbody`; `Vector3 vector6 = (gameObject.GetComponent<Rigidbody>().velocity = velocity3);`

### Circular dependencies

Strongly connected components (mutual direct or indirect custom-class dependency):
- `AiMovePoint` <-> `AiNPC` <-> `CTutorial` <-> `CameraScript` <-> `CrateHit` <-> `CreditScript` <-> `FireAnimScript` <-> `GameWorld` <-> `GeneralBoarderCollision` <-> `GeneralCollision` <-> `GeneralPlaneCollision` <-> `GenerelLevelScript` <-> `GoalCapCollision` <-> `GoalCollision` <-> `GranedScript` <-> `RingHit` <-> `WaterTouch` <-> `airStrike` <-> `explotion` <-> `mnuMain` <-> `mnuMultiPlayer` <-> `mnuSelectLevel` <-> `roketScript` <-> `rotateAroundCam`

Direct bidirectional class pairs:
- `AiMovePoint` <-> `AiNPC`
- `AiNPC` <-> `airStrike`
- `AiNPC` <-> `CameraScript`
- `AiNPC` <-> `CrateHit`
- `AiNPC` <-> `GameWorld`
- `AiNPC` <-> `GenerelLevelScript`
- `AiNPC` <-> `RingHit`
- `AiNPC` <-> `roketScript`
- `AiNPC` <-> `rotateAroundCam`
- `CameraScript` <-> `GameWorld`
- `CrateHit` <-> `airStrike`
- `CrateHit` <-> `WaterTouch`
- `CreditScript` <-> `GameWorld`
- `CTutorial` <-> `GameWorld`
- `GameWorld` <-> `GenerelLevelScript`
- `GameWorld` <-> `GoalCapCollision`
- `GameWorld` <-> `GoalCollision`
- `GameWorld` <-> `mnuMain`
- `GameWorld` <-> `mnuMultiPlayer`
- `GameWorld` <-> `mnuSelectLevel`
- `GameWorld` <-> `rotateAroundCam`
- `GenerelLevelScript` <-> `GoalCapCollision`
- `GenerelLevelScript` <-> `RingHit`
- `GenerelLevelScript` <-> `WaterTouch`

## 3. Current-State Mermaid Diagram (`graph TD`)

```mermaid
graph TD
    AiMovePoint["AiMovePoint"]
    AiNPC["AiNPC"]
    airStrike["airStrike"]
    BallCollision["BallCollision"]
    BallPadScript["BallPadScript"]
    BoundingBoxCollision["BoundingBoxCollision"]
    BoxPadScript["BoxPadScript"]
    CAction["CAction"]
    CActJump["CActJump"]
    CameraScript["CameraScript"]
    camMenuItem["camMenuItem"]
    CAmmo["CAmmo"]
    CBullete["CBullete"]
    CEnergyLevel["CEnergyLevel"]
    CGameMode["CGameMode"]
    CInstruction["CInstruction"]
    ClassDigitAnim["ClassDigitAnim"]
    CLevelData["CLevelData"]
    CLevelType["CLevelType"]
    CLuncher["CLuncher"]
    CMachineGun["CMachineGun"]
    ColliderScript["ColliderScript"]
    CPlayer["CPlayer"]
    CrateHit["CrateHit"]
    CreditScript["CreditScript"]
    CRoket["CRoket"]
    CRoketLuncher["CRoketLuncher"]
    CShotGun["CShotGun"]
    CTriangle["CTriangle"]
    CTutorial["CTutorial"]
    cursorAnimScript["cursorAnimScript"]
    DepthCamera["DepthCamera"]
    downloadAnimScript["downloadAnimScript"]
    explotion["explotion"]
    fastCollisionDetect["fastCollisionDetect"]
    FireAnimScript["FireAnimScript"]
    FloatRange["FloatRange"]
    GameWorld["GameWorld"]
    GeneralBoarderCollision["GeneralBoarderCollision"]
    GeneralCollision["GeneralCollision"]
    GeneralFenceCollision["GeneralFenceCollision"]
    GeneralPlaneCollision["GeneralPlaneCollision"]
    GeneralPowerUpsRederer["GeneralPowerUpsRederer"]
    GenerelLevelScript["GenerelLevelScript"]
    GoalCapCollision["GoalCapCollision"]
    GoalCollision["GoalCollision"]
    GranedScript["GranedScript"]
    HaloDebugScript["HaloDebugScript"]
    mnuChallenge["mnuChallenge"]
    mnuInGameLevelSection["mnuInGameLevelSection"]
    mnuMain["mnuMain"]
    mnuMultiPlayer["mnuMultiPlayer"]
    mnuOption["mnuOption"]
    mnuProfile["mnuProfile"]
    mnuScores["mnuScores"]
    mnuSelectLevel["mnuSelectLevel"]
    mnuSinglePlayer["mnuSinglePlayer"]
    MouseOrbit["MouseOrbit"]
    ParticleSystem["ParticleSystem"]
    pericleCollider["pericleCollider"]
    PerticaleScript["PerticaleScript"]
    PlayerScoreRecord["PlayerScoreRecord"]
    ProcMeshRay["ProcMeshRay"]
    RingHit["RingHit"]
    RingRigidBody["RingRigidBody"]
    roketScript["roketScript"]
    rotateAroundCam["rotateAroundCam"]
    scoreBoard["scoreBoard"]
    shadowProjector["shadowProjector"]
    simpletrajectory["simpletrajectory"]
    skyBoxScript["skyBoxScript"]
    SkyRenderCamera["SkyRenderCamera"]
    SmoothFollow["SmoothFollow"]
    SmoothLookAt["SmoothLookAt"]
    StuffRecord["StuffRecord"]
    TitleRecord["TitleRecord"]
    waterCamera["waterCamera"]
    WaterTouch["WaterTouch"]
    AiMovePoint -->|GetComponent/class reference| AiNPC
    AiNPC -->|GetComponent/class reference| AiMovePoint
    AiNPC -->|GetComponent| AiNPC
    AiNPC -->|class reference| airStrike
    AiNPC -->|class reference| BallPadScript
    AiNPC -->|class reference| CameraScript
    AiNPC -->|class reference| CGameMode
    AiNPC -->|GetComponent/class reference| CrateHit
    AiNPC -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    AiNPC -->|GetComponent/class reference| GameWorld
    AiNPC -->|GetComponent/class reference| GenerelLevelScript
    AiNPC -->|GetComponent/class reference| GoalCapCollision
    AiNPC -->|GetComponent/class reference| GranedScript
    AiNPC -->|GetComponent/class reference| RingHit
    AiNPC -->|GetComponent/class reference| roketScript
    AiNPC -->|class reference| rotateAroundCam
    airStrike -->|GetComponent/class reference| AiNPC
    airStrike -->|class reference| CameraScript
    airStrike -->|class reference| CGameMode
    airStrike -->|GetComponent/class reference| CrateHit
    airStrike -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    airStrike -->|GetComponent/class reference| GameWorld
    BoundingBoxCollision -->|GetComponent/class reference| AiNPC
    BoundingBoxCollision -->|GetComponent/class reference| CrateHit
    BoundingBoxCollision -->|GetComponent/class reference| GenerelLevelScript
    BoundingBoxCollision -->|GetComponent/class reference| GranedScript
    BoundingBoxCollision -->|GetComponent/class reference| roketScript
    CActJump -->|class reference/inheritance| CAction
    CameraScript -->|GetComponent/class reference| AiNPC
    CameraScript -->|class reference| CGameMode
    CameraScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    CameraScript -->|GetComponent/class reference| GameWorld
    CAmmo -->|class reference| CLuncher
    CBullete -->|class reference/inheritance| CAmmo
    CLuncher -->|class reference| CPlayer
    CMachineGun -->|class reference/inheritance| CLuncher
    CrateHit -->|GetComponent/class reference| AiNPC
    CrateHit -->|GetComponent/class reference| airStrike
    CrateHit -->|class reference| CGameMode
    CrateHit -->|GetComponent/class reference| ColliderScript
    CrateHit -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    CrateHit -->|GetComponent/class reference| GameWorld
    CrateHit -->|GetComponent/class reference| GeneralCollision
    CrateHit -->|GetComponent/class reference| GeneralPlaneCollision
    CrateHit -->|GetComponent/class reference| GranedScript
    CrateHit -->|GetComponent/class reference| roketScript
    CrateHit -->|GetComponent/class reference| WaterTouch
    CreditScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    CreditScript -->|GetComponent/class reference| GameWorld
    CreditScript -->|class reference| TitleRecord
    CRoket -->|class reference/inheritance| CAmmo
    CRoketLuncher -->|class reference/inheritance| CLuncher
    CShotGun -->|class reference/inheritance| CLuncher
    CTutorial -->|class reference| AiNPC
    CTutorial -->|class reference| CInstruction
    CTutorial -->|class reference| GameWorld
    CTutorial -->|class reference| rotateAroundCam
    explotion -->|GetComponent/class reference| AiNPC
    explotion -->|class reference| CameraScript
    explotion -->|class reference| CGameMode
    explotion -->|GetComponent/class reference| CrateHit
    explotion -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    explotion -->|GetComponent/class reference| GameWorld
    FireAnimScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    FireAnimScript -->|GetComponent/class reference| GameWorld
    GameWorld -->|GetComponent/class reference| AiNPC
    GameWorld -->|GetComponent/class reference| CameraScript
    GameWorld -->|class reference| CGameMode
    GameWorld -->|class reference| CreditScript
    GameWorld -->|class reference| CTutorial
    GameWorld -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GameWorld -->|GetComponent/class reference| GenerelLevelScript
    GameWorld -->|class reference| GoalCapCollision
    GameWorld -->|GetComponent/class reference| GoalCollision
    GameWorld -->|class reference| mnuMain
    GameWorld -->|class reference| mnuMultiPlayer
    GameWorld -->|class reference| mnuSelectLevel
    GameWorld -->|class reference| PlayerScoreRecord
    GameWorld -->|GetComponent/class reference| rotateAroundCam
    GameWorld -->|class reference| shadowProjector
    GeneralBoarderCollision -->|GetComponent/class reference| AiNPC
    GeneralBoarderCollision -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GeneralBoarderCollision -->|GetComponent/class reference| GameWorld
    GeneralCollision -->|GetComponent/class reference| AiNPC
    GeneralCollision -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GeneralCollision -->|GetComponent/class reference| GameWorld
    GeneralCollision -->|GetComponent/class reference| GenerelLevelScript
    GeneralFenceCollision -->|GetComponent/class reference| AiNPC
    GeneralPlaneCollision -->|GetComponent/class reference| AiNPC
    GeneralPlaneCollision -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GeneralPlaneCollision -->|GetComponent/class reference| GameWorld
    GenerelLevelScript -->|GetComponent/class reference| AiNPC
    GenerelLevelScript -->|GetComponent/class reference| BallPadScript
    GenerelLevelScript -->|class reference| CGameMode
    GenerelLevelScript -->|GetComponent/class reference| CrateHit
    GenerelLevelScript -->|class reference| cursorAnimScript
    GenerelLevelScript -->|class reference| FireAnimScript
    GenerelLevelScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GenerelLevelScript -->|GetComponent/class reference| GameWorld
    GenerelLevelScript -->|GetComponent/class reference| GoalCapCollision
    GenerelLevelScript -->|GetComponent/class reference| GoalCollision
    GenerelLevelScript -->|GetComponent/class reference| RingHit
    GenerelLevelScript -->|class reference| WaterTouch
    GoalCapCollision -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GoalCapCollision -->|GetComponent/class reference| GameWorld
    GoalCapCollision -->|GetComponent/class reference| GenerelLevelScript
    GoalCapCollision -->|GetComponent/class reference| GoalCollision
    GoalCollision -->|GetComponent/class reference| AiNPC
    GoalCollision -->|class reference| CameraScript
    GoalCollision -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GoalCollision -->|GetComponent/class reference| GameWorld
    GranedScript -->|class reference| explotion
    GranedScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    GranedScript -->|GetComponent/class reference| GameWorld
    mnuChallenge -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuChallenge -->|GetComponent/class reference| mnuMain
    mnuInGameLevelSection -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuInGameLevelSection -->|GetComponent/class reference| GameWorld
    mnuInGameLevelSection -->|class reference| rotateAroundCam
    mnuMain -->|class reference| CGameMode
    mnuMain -->|class reference| CLevelData
    mnuMain -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuMain -->|GetComponent/class reference| GameWorld
    mnuMultiPlayer -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuMultiPlayer -->|GetComponent/class reference| GameWorld
    mnuOption -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuOption -->|GetComponent/class reference| mnuMain
    mnuProfile -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuProfile -->|GetComponent/class reference| mnuMain
    mnuScores -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuScores -->|GetComponent/class reference| mnuMain
    mnuSelectLevel -->|class reference| camMenuItem
    mnuSelectLevel -->|class reference| CGameMode
    mnuSelectLevel -->|class reference| downloadAnimScript
    mnuSelectLevel -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuSelectLevel -->|GetComponent/class reference| GameWorld
    mnuSelectLevel -->|class reference| GenerelLevelScript
    mnuSinglePlayer -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    mnuSinglePlayer -->|GetComponent/class reference| mnuMain
    RingHit -->|GetComponent/class reference| AiNPC
    RingHit -->|class reference| CGameMode
    RingHit -->|GetComponent/class reference| CrateHit
    RingHit -->|class reference| cursorAnimScript
    RingHit -->|class reference| FireAnimScript
    RingHit -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    RingHit -->|GetComponent/class reference| GameWorld
    RingHit -->|GetComponent/class reference| GenerelLevelScript
    RingRigidBody -->|GetComponent/class reference| AiNPC
    RingRigidBody -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    RingRigidBody -->|GetComponent/class reference| GameWorld
    RingRigidBody -->|GetComponent/class reference| GenerelLevelScript
    roketScript -->|GetComponent/class reference| AiNPC
    roketScript -->|class reference| ColliderScript
    roketScript -->|class reference| explotion
    roketScript -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    roketScript -->|GetComponent/class reference| GameWorld
    rotateAroundCam -->|GetComponent/class reference| AiNPC
    rotateAroundCam -->|class reference| airStrike
    rotateAroundCam -->|class reference| BallPadScript
    rotateAroundCam -->|class reference| CameraScript
    rotateAroundCam -->|class reference| CEnergyLevel
    rotateAroundCam -->|class reference| CGameMode
    rotateAroundCam -->|class reference| ClassDigitAnim
    rotateAroundCam -->|class reference| CrateHit
    rotateAroundCam -->|class reference| explotion
    rotateAroundCam -->|GetComponent/class reference| FireAnimScript
    rotateAroundCam -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    rotateAroundCam -->|GetComponent/class reference| GameWorld
    rotateAroundCam -->|GetComponent/class reference| GeneralBoarderCollision
    rotateAroundCam -->|GetComponent/class reference| GenerelLevelScript
    rotateAroundCam -->|GetComponent/class reference| RingHit
    rotateAroundCam -->|GetComponent/class reference| WaterTouch
    shadowProjector -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    TitleRecord -->|class reference| StuffRecord
    WaterTouch -->|GetComponent/class reference| AiNPC
    WaterTouch -->|class reference| CameraScript
    WaterTouch -->|GetComponent/class reference| CrateHit
    WaterTouch -->|lookup| GAMEOBJECT_FIND["GameObject.Find"]
    WaterTouch -->|GetComponent/class reference| GameWorld
    WaterTouch -->|GetComponent/class reference| GenerelLevelScript
    WaterTouch -->|GetComponent/class reference| GranedScript
    WaterTouch -->|GetComponent/class reference| roketScript
```

## 4. Proposed Layer Split

### Core (Pure C# DOM)

- `CAction`
- `CAmmo`
- `CBullete`
- `CGameMode`
- `CInstruction`
- `CLevelData`
- `CLevelType`
- `CMachineGun`
- `CRoket`
- `CRoketLuncher`
- `CShotGun`
- `FloatRange`

### Infrastructure (Data/IO)

- `CActJump` — data-only or asset-backed model
- `CEnergyLevel` — retained as data/asset adapter; Unity-dependent public fields: `Texture2D powerLED`, `Texture2D mask`, `GUIStyle uiStyle`, `Rect rectEnergyBar`, `Rect rectMaskBar`
- `CLuncher` — retained as data/asset adapter; Unity-dependent public fields: `GameObject m_objPrefab`
- `CPlayer` — retained as data/asset adapter; Unity-dependent public fields: `GameObject m_objPlayer`
- `CTriangle` — retained as data/asset adapter; Unity-dependent public fields: `MeshFilter m_meshFilter`
- `CTutorial` — data-only or asset-backed model
- `ClassDigitAnim` — retained as data/asset adapter; Unity-dependent public fields: `Texture2D curTexCountDown`, `Texture2D[] texCountDown`, `Texture2D texEmpty`
- `PlayerScoreRecord` — data-only or asset-backed model
- `StuffRecord` — retained as data/asset adapter; Unity-dependent public fields: `GUIText titleText`
- `TitleRecord` — retained as data/asset adapter; Unity-dependent public fields: `GUIText titleText`

### Presentation (`MonoBehaviour` / visuals)

- `AiMovePoint`
- `AiNPC`
- `BallCollision`
- `BallPadScript`
- `BoundingBoxCollision`
- `BoxPadScript`
- `CameraScript`
- `ColliderScript`
- `CrateHit`
- `CreditScript`
- `DepthCamera`
- `FireAnimScript`
- `GameWorld`
- `GeneralBoarderCollision`
- `GeneralCollision`
- `GeneralFenceCollision`
- `GeneralPlaneCollision`
- `GeneralPowerUpsRederer`
- `GenerelLevelScript`
- `GoalCapCollision`
- `GoalCollision`
- `GranedScript`
- `HaloDebugScript`
- `MouseOrbit`
- `ParticleSystem`
- `PerticaleScript`
- `ProcMeshRay`
- `RingHit`
- `RingRigidBody`
- `SkyRenderCamera`
- `SmoothFollow`
- `SmoothLookAt`
- `WaterTouch`
- `airStrike`
- `camMenuItem`
- `cursorAnimScript`
- `downloadAnimScript`
- `explotion`
- `fastCollisionDetect`
- `mnuChallenge`
- `mnuInGameLevelSection`
- `mnuMain`
- `mnuMultiPlayer`
- `mnuOption`
- `mnuProfile`
- `mnuScores`
- `mnuSelectLevel`
- `mnuSinglePlayer`
- `pericleCollider`
- `roketScript`
- `rotateAroundCam`
- `scoreBoard`
- `shadowProjector`
- `simpletrajectory`
- `skyBoxScript`
- `waterCamera`

### Blockers to moving classes into Core

- `CEnergyLevel`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `Texture2D powerLED`, `Texture2D mask`, `GUIStyle uiStyle`, `Rect rectEnergyBar`, `Rect rectMaskBar`
- `CLuncher`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `GameObject m_objPrefab`
- `CPlayer`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `GameObject m_objPlayer`
- `CTriangle`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `MeshFilter m_meshFilter`
- `ClassDigitAnim`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `Texture2D curTexCountDown`, `Texture2D[] texCountDown`, `Texture2D texEmpty`
- `StuffRecord`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `GUIText titleText`
- `TitleRecord`: replace Unity asset/UI types in public fields and remove Unity engine coupling: `GUIText titleText`
- `CAmmo`: cannot move to Core until `CLuncher`/`CAmmo` inheritance and ownership dependencies are decoupled from Unity-dependent infrastructure types.
- `CMachineGun`: cannot move to Core until `CLuncher`/`CAmmo` inheritance and ownership dependencies are decoupled from Unity-dependent infrastructure types.
- `CRoket`: cannot move to Core until `CLuncher`/`CAmmo` inheritance and ownership dependencies are decoupled from Unity-dependent infrastructure types.
- `CRoketLuncher`: cannot move to Core until `CLuncher`/`CAmmo` inheritance and ownership dependencies are decoupled from Unity-dependent infrastructure types.
- `CShotGun`: cannot move to Core until `CLuncher`/`CAmmo` inheritance and ownership dependencies are decoupled from Unity-dependent infrastructure types.
- `CActJump`: Unity-dependent code/type usage: `UnityEngine`, `Vector3`
- `CTutorial`: Unity-dependent code/type usage: `Rigidbody`, `UnityEngine`, `Vector3`
- `PlayerScoreRecord`: Unity-dependent code/type usage: `UnityEngine`
