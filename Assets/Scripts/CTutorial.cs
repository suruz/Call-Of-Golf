#region Assembly Assembly-UnityScript, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// location unknown
// Decompiled with ICSharpCode.Decompiler 8.2.0.7535
#endregion

using System;
//using Boo.Lang;
using UnityEngine;
//using UnityScript.Lang;

[Serializable]
public class CTutorial
{
    private bool m_bIsReadyToStateChange;

    private int m_testData;

    private bool m_bHasInitialised;

    private AiNPC m_objInstructor;

    private rotateAroundCam m_objEngine;

    private TextMesh m_objTextMesh;

    private float m_fJumpInterval;

    private float m_fJumpElaspedTime;

    private float m_fIntroInterval;

    private float m_fIntroElaspedTime;

    private float m_fReadyToStateChangeInterval;

    private float m_fReadyToStateChangeElaspedTime;

    private float m_fInventoryDemoInterval;

    private float m_fInventoryDemoElaspedTime;

    public string[] m_strHelp;

    private int TUTORIAL_STATE_ATTENTION;

    private int TUTORIAL_STATE_PROCESS;

    private int TUTORIAL_STATE_END;

    private int tutorial_state;

    private bool m_bHasBeenAttened;

    public CInstruction[] m_instructions;

    public int m_curInstructionId;

    private bool m_isFirstInstruction;

    public string[] m_introSubStrings;

    private int m_maxSubStrCount;

    private int m_subStrIdx;

    private int m_maxValidInstructionCount;

    private int m_maxValidSubStrCount;

    private bool m_bHasIntrrupt;

    private GameWorld worldScript;

    public virtual bool hasFinishedPrompt()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        return m_instructions[m_curInstructionId].m_bHasFinishedPromp;
    }

    public virtual void setIntrrupt(bool bHasIntrrupt)
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        m_bHasIntrrupt = bHasIntrrupt;
    }

    public virtual bool getIntrrupt()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        return m_bHasIntrrupt;
    }

    public CTutorial()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        m_bIsReadyToStateChange = true;
        m_fJumpInterval = 2f;
        m_fIntroInterval = 0.075f;
        m_fReadyToStateChangeInterval = 3f;
        m_fInventoryDemoInterval = 1f;
        TUTORIAL_STATE_PROCESS = 1;
        TUTORIAL_STATE_END = 2;
        tutorial_state = TUTORIAL_STATE_ATTENTION;
        if (!m_bHasInitialised)
        {
            Debug.Log("class CTutorial not initialised");
        }
    }

    public virtual void setGameWorld(GameWorld wScript)
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        worldScript = wScript;
    }

    public virtual void setDialogBox(TextMesh tm)
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        m_objTextMesh = tm;
    }

    public virtual void setInstructorEngine(rotateAroundCam engine, TextMesh tm)
    {
        m_objEngine = engine;
        m_objInstructor = m_objEngine.aiPlayerScript;
        m_objTextMesh = tm;
        m_objTextMesh.text = "Hey, there...";
        m_bHasBeenAttened = false;
        m_curInstructionId = 0;
        if (!m_bHasInitialised)
        {
            for (int i = 0; i < m_instructions.Length; i++)
            {
                m_instructions[i].m_instructionId = i;
                m_instructions[i].m_nextInstructionId = i + 1;
            }

            m_instructions[0].m_strIntro = "Hi, I'm Robo Ball...\nI'm here to help you \nlearn my awesome moves.\n So get ready... ";
            m_instructions[0].m_strResponse = string.Empty;
            m_instructions[0].m_strAltResponse = string.Empty;
            m_instructions[1].m_strIntro = "First I will show you \n my basic moves... ";
            m_instructions[1].m_strResponse = string.Empty;
            m_instructions[1].m_strAltResponse = string.Empty;
            m_instructions[2].m_strIntro = "Please touch me... ";
            m_instructions[2].m_strResponse = "All right...\n";
            m_instructions[2].m_strAltResponse = "I said touch me";
            m_instructions[3].m_strIntro = "now try to pull me back \n while holding me like before... ";
            m_instructions[3].m_strResponse = "See, that was not too hard...\n";
            m_instructions[3].m_strAltResponse = "You are bit first!";
            m_instructions[4].m_strIntro = "Did you notice a stick on me?\n It's indicates how much power\nyou are appling on me ";
            m_instructions[4].m_strResponse = string.Empty;
            m_instructions[4].m_strAltResponse = string.Empty;
            m_instructions[5].m_strIntro = "To make me move faster, \npull and then release me...\nNow try it ";
            m_instructions[5].m_strResponse = "You are a quick learner, \nthat's for sure! ";
            m_instructions[5].m_strAltResponse = "You are bit first!";
            m_instructions[6].m_strIntro = "Now that you have learnt \nto drive me \nplease look around\n to find all other stuffs \nthat we are gonna play with... ";
            m_instructions[6].m_strResponse = string.Empty;
            m_instructions[6].m_strAltResponse = string.Empty;
            m_instructions[7].m_strIntro = "You can look around by \ntouching screen and moving \nyour finger left or right...\nPlease try it... ";
            m_instructions[7].m_strResponse = "Well done.. ";
            m_instructions[7].m_strAltResponse = "You are bit first!";
            m_instructions[8].m_strIntro = "Did you notice some hoops,\n fire on them?\nI can blow them out \nwith my special power \nif I can go through them. ";
            m_instructions[8].m_strResponse = string.Empty;
            m_instructions[8].m_strAltResponse = string.Empty;
            m_instructions[9].m_strIntro = "Please drive me \nthrough one of those hoops... ";
            m_instructions[9].m_strResponse = "Excellent progress...\n See... \nyou have scored already... ";
            m_instructions[10].m_strIntro = "Now I'll tell you \nhow you can make me \neven more stronger \nwith additional powerups... ";
            m_instructions[10].m_strResponse = string.Empty;
            m_instructions[10].m_strAltResponse = string.Empty;
            m_instructions[11].m_strIntro = "Boxes scattared around \nsome time contains\n useful power ups. ";
            m_instructions[11].m_strResponse = string.Empty;
            m_instructions[11].m_strAltResponse = string.Empty;
            m_instructions[12].m_strIntro = "If you drive me through a box, \nit will reveal hidden power ups. \nGo, get some..  ";
            m_instructions[12].m_strRoketLuncherResponse = "Wow, you have just got \na RoketLuncher...  ";
            m_instructions[12].m_strGranedResponse = "A Graned.\n Not very bad after all  ";
            m_instructions[12].m_strShotGunResponse = "Thats a ShotGun...  ";
            m_instructions[12].m_strAirRaiderResponse = "Thats an Air Raider...\nA total disaster to enemies  ";
            m_instructions[12].m_strResponse = "Well..not bad...  ";
            m_instructions[12].m_strAltResponse = "You are bit first!";
            m_instructions[13].m_strIntro = "Now I'll show you \nhow you can use \npower ups you have collected...  ";
            m_instructions[13].m_strResponse = string.Empty;
            m_instructions[13].m_strAltResponse = string.Empty;
            m_instructions[14].m_strIntro = "Look at the bottom\n of the screen.\nThere is a bar\n named inventory.  ";
            m_instructions[14].m_strResponse = string.Empty;
            m_instructions[14].m_strAltResponse = string.Empty;
            m_instructions[15].m_strIntro = "It contains some cell\n that store power ups\n you have collected.  ";
            m_instructions[15].m_strResponse = string.Empty;
            m_instructions[15].m_strAltResponse = string.Empty;
            m_instructions[16].m_strIntro = "Cell is empty \nwhen you have no more \npower ups in you hand.  ";
            m_instructions[16].m_strResponse = string.Empty;
            m_instructions[16].m_strAltResponse = string.Empty;
            m_instructions[17].m_strIntro = "When you touch a cell \nfilled with power ups \nit get highlighted...\nLike this...  ";
            m_instructions[17].m_strResponse = string.Empty;
            m_instructions[17].m_strAltResponse = string.Empty;
            m_instructions[18].m_strIntro = "That means... \nyou are ready to use it.  ";
            m_instructions[18].m_strResponse = string.Empty;
            m_instructions[18].m_strAltResponse = string.Empty;
            m_instructions[19].m_strIntro = "Now, I'll tell you\n how to use \na very common power ups,\nor is it? a Box...  ";
            m_instructions[19].m_strResponse = string.Empty;
            m_instructions[19].m_strAltResponse = string.Empty;
            m_instructions[20].m_strIntro = "Touch cell filled\n with Box icon...  ";
            m_instructions[20].m_strResponse = "OK..\n ";
            m_instructions[20].m_strAltResponse = "You are bit first!";
            m_instructions[21].m_strIntro = "Select Box icon.\nNow touch on ground \nwhere your want to put the Box.  ";
            m_instructions[21].m_strResponse = "That was easy...  ";
            m_instructions[21].m_strAltResponse = "You are bit first!";
            m_instructions[22].m_strIntro = "Now it's fun time. \nFirst,I'll tell you \nhow to use a Graned...  ";
            m_instructions[22].m_strResponse = string.Empty;
            m_instructions[22].m_strAltResponse = string.Empty;
            m_instructions[23].m_strIntro = "Touch cell filled\n with Graned icon...  ";
            m_instructions[23].m_strResponse = "OK..\n ";
            m_instructions[23].m_strAltResponse = "You are bit first!";
            m_instructions[24].m_strIntro = "Select Graned icon.\nNow touch on ground or object \nthat you want to get destroyed  ";
            m_instructions[24].m_strResponse = "Wow, great explotion...  ";
            m_instructions[24].m_strAltResponse = "You are bit first!";
            m_instructions[25].m_strIntro = "Next, I'll tell you \nhow to use Air Raider...  ";
            m_instructions[25].m_strResponse = string.Empty;
            m_instructions[25].m_strAltResponse = string.Empty;
            m_instructions[26].m_strIntro = "Touch cell filled\n with Air Raider icon...  ";
            m_instructions[26].m_strResponse = "OK..\n  ";
            m_instructions[26].m_strAltResponse = "You are bit first!";
            m_instructions[27].m_strIntro = "Select Air Raider icon.\nNow touch on ground \nfilled with boxes...  ";
            m_instructions[27].m_strResponse = "See...  ";
            m_instructions[27].m_strAltResponse = "You are bit first!";
            m_instructions[28].m_strIntro = "Then, I'll tell you \nhow to use ShotGun...  ";
            m_instructions[28].m_strResponse = string.Empty;
            m_instructions[28].m_strAltResponse = string.Empty;
            m_instructions[29].m_strIntro = "Touch cell filled\n with ShotGun icon...  ";
            m_instructions[29].m_strResponse = "OK..\n  ";
            m_instructions[29].m_strAltResponse = "You are bit first!";
            m_instructions[30].m_strIntro = "Now look around.\nChoose a box as terget.\nSelect ShotGun icon.\nTouch on the box to hit it...  ";
            m_instructions[30].m_strResponse = "That was easy...\nRememmber ShotGun has \nlimited fire range... \nTo use ShotGun you need \nto be closer to terget...  ";
            m_instructions[30].m_strAltResponse = "You are bit first!";
            m_instructions[31].m_strIntro = "Finally, my favorite one, \nthe RoketLuncher  ";
            m_instructions[31].m_strResponse = string.Empty;
            m_instructions[31].m_strAltResponse = string.Empty;
            m_instructions[32].m_strIntro = "Touch cell filled\n with RoketLuncher icon...  ";
            m_instructions[32].m_strResponse = "OK..\n  ";
            m_instructions[32].m_strAltResponse = "You are bit first!";
            m_instructions[33].m_strIntro = "Now look around.\nChoose a box as terget.\nSelect RoketLuncher icon.\nTouch on the box to hit it...  ";
            m_instructions[33].m_strResponse = "See, how effective and powerful \na RoketLuncher can be..  ";
            m_instructions[33].m_strAltResponse = "You are bit first!";
            m_instructions[34].m_strIntro = "That's all for now. \nHope, you have enjoyed this \nlittle training session, \nSee you later in battle field...  ";
            m_instructions[34].m_strResponse = string.Empty;
            m_instructions[34].m_strAltResponse = string.Empty;
            m_instructions[35].m_strIntro = "Bye...";
            m_instructions[35].m_strResponse = string.Empty;
            m_instructions[35].m_strAltResponse = string.Empty;
            for (int i = 0; i < m_instructions.Length; i++)
            {
                if (m_instructions[i].m_strIntro.Length > m_maxSubStrCount)
                {
                    m_maxSubStrCount = m_instructions[i].m_strIntro.Length;
                }

                if (m_instructions[i].m_strResponse.Length > m_maxSubStrCount)
                {
                    m_maxSubStrCount = m_instructions[i].m_strResponse.Length;
                }
            }

            m_maxSubStrCount += 10;
            Debug.Log("max sub string:" + (object)m_maxSubStrCount);
            m_introSubStrings = new string[m_maxSubStrCount];
            int num = 0;
            for (int i = 0; i < m_instructions.Length; i++)
            {
                if (m_instructions[i].m_strResponse.Length > 0)
                {
                    m_instructions[i].m_bHasInstructionAvilable = false;
                    m_instructions[i].m_bHasInstructionCarriedOut = false;
                }
                else
                {
                    m_instructions[i].m_bHasInstructionAvilable = false;
                    m_instructions[i].m_bHasInstructionCarriedOut = false;
                    m_instructions[i].m_bHasIntroDialog = true;
                    Debug.Log("instruction with emty response found at idx:" + (object)i);
                }

                m_instructions[i].m_strAltResponses = new string[6] { "You are bit first!", "There is no time to lose", "Oh! come on!", "Hey! do you hear me?", "Do'nt do it", "Oh! No!" };
                if (m_instructions[i].m_strIntro.Length > 0)
                {
                    num++;
                }
            }

            m_maxValidInstructionCount = num;
            m_bHasInitialised = true;
            m_bIsReadyToStateChange = true;
        }

        for (int j = 0; j < m_maxValidInstructionCount; j++)
        {
            m_instructions[j].m_powerTypeColleted = -1;
            m_instructions[j].m_iIntroRepeatCount = 0;
            m_instructions[j].m_iResponseRepeatCount = 0;
            m_instructions[j].m_bHasFinishedPromp = false;
            m_instructions[j].m_tringToPerformInstructionId = -1;
            m_instructions[j].m_bPerformedAltInstruction = false;
            if (m_instructions[j].m_strResponse.Length > 0)
            {
                m_instructions[j].m_bHasInstructionAvilable = false;
                m_instructions[j].m_bHasInstructionCarriedOut = false;
                continue;
            }

            m_instructions[j].m_bHasInstructionAvilable = false;
            m_instructions[j].m_bHasInstructionCarriedOut = false;
            m_instructions[j].m_bHasIntroDialog = true;
            Debug.Log("instruction with emty response found at idx:" + (object)j);
        }

        m_maxValidSubStrCount = 0;
        m_subStrIdx = 0;
        m_curInstructionId = 0;
        m_instructions[m_curInstructionId].m_bHasInstructionAvilable = true;
        splitInstructionForPrompt(m_curInstructionId);
        m_isFirstInstruction = true;
        m_objEngine.emptyTrainerInventory();
        tutorial_state = TUTORIAL_STATE_ATTENTION;
    }

    public virtual void promptText()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        if (!m_bHasBeenAttened)
        {
            return;
        }

        if (!(m_fIntroElaspedTime <= m_fIntroInterval))
        {
            if (m_subStrIdx < m_maxValidSubStrCount)
            {
                m_objTextMesh.text = m_introSubStrings[m_subStrIdx];
                m_subStrIdx++;
            }
            else
            {
                m_instructions[m_curInstructionId].m_bHasFinishedPromp = true;
            }

            m_fIntroElaspedTime = 0f;
        }
        else
        {
            m_fIntroElaspedTime += Time.deltaTime;
        }
    }

    public virtual void performShortJump()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        if (!(m_fJumpElaspedTime <= m_fJumpInterval))
        {
            ((Component)m_objInstructor).GetComponent<Rigidbody>().AddForce(Vector3.up * 150f);
            m_fJumpElaspedTime = 0f;
        }
        else
        {
            m_fJumpElaspedTime += Time.deltaTime;
        }
    }

    public virtual void performInventorySelectionDemo(int idx)
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        if (!(m_fInventoryDemoElaspedTime <= m_fInventoryDemoInterval))
        {
            m_objEngine.toggleInventory(idx);
            m_fInventoryDemoElaspedTime = 0f;
        }
        else
        {
            m_fInventoryDemoElaspedTime += Time.deltaTime;
        }
    }

    public virtual bool hasInturrpt()
    {
        bool result = false;
        if (Application.platform == RuntimePlatform.OSXEditor && Input.anyKeyDown)
        {
            result = true;
        }

        return result;
    }

    public virtual void performSystemReadyState()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        if (!m_bIsReadyToStateChange)
        {
            if (!(m_fReadyToStateChangeElaspedTime <= m_fReadyToStateChangeInterval))
            {
                Debug.Log("m_fReadyToStateChangeElaspedTime:" + (object)m_testData);
                m_testData++;
                m_bIsReadyToStateChange = true;
            }
            else
            {
                m_fReadyToStateChangeElaspedTime += Time.deltaTime;
            }
        }
    }

    public virtual void changeState()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        splitResponseForPrompt(m_curInstructionId);
    }

    public virtual void splitInstructionForPrompt(int instructId)
    {
        if (!m_instructions[instructId].m_bHasInstructionCarriedOut)
        {
            for (int i = 0; i < m_instructions[instructId].m_strIntro.Length; i++)
            {
                m_introSubStrings[i] = m_instructions[instructId].m_strIntro.Remove(i + 1, m_instructions[instructId].m_strIntro.Length - i - 1);
            }

            m_maxValidSubStrCount = m_instructions[instructId].m_strIntro.Length;
            m_instructions[instructId].m_bHasFinishedPromp = false;
            m_subStrIdx = 0;
        }
    }

    public virtual void splitResponseForPrompt(int instructId)
    {
        if (m_instructions[instructId].m_bHasInstructionCarriedOut && m_instructions[instructId].m_bHasInstructionAvilable)
        {
            for (int i = 0; i < m_instructions[instructId].m_strResponse.Length; i++)
            {
                m_introSubStrings[i] = m_instructions[instructId].m_strResponse.Remove(i + 1, m_instructions[instructId].m_strResponse.Length - i - 1);
            }

            m_maxValidSubStrCount = m_instructions[instructId].m_strResponse.Length;
            m_instructions[instructId].m_bHasFinishedPromp = false;
            m_subStrIdx = 0;
            m_instructions[instructId].m_bHasInstructionAvilable = false;
        }
    }

    public virtual void performAltInstruction(int instructId)
    {
        if (m_instructions[instructId].m_curAltResponseCount > m_instructions[instructId].m_strAltResponses.Length - 1)
        {
            m_instructions[instructId].m_curAltResponseCount = 0;
        }

        int tringToPerformInstructionId = m_instructions[instructId].m_tringToPerformInstructionId;
        string text = m_instructions[instructId].m_strAltResponses[m_instructions[instructId].m_curAltResponseCount];
        for (int i = 0; i < text.Length; i++)
        {
            m_introSubStrings[i] = text.Remove(i + 1, text.Length - i - 1);
        }

        m_maxValidSubStrCount = text.Length;
        m_instructions[tringToPerformInstructionId].m_bHasFinishedPromp = false;
        m_subStrIdx = 0;
        m_instructions[instructId].m_tringToPerformInstructionId = -1;
        m_instructions[instructId].m_bPerformedAltInstruction = true;
        Debug.Log("performAltInstruction");
        m_instructions[instructId].m_curAltResponseCount = m_instructions[instructId].m_curAltResponseCount + 1;
        tutorial_state = TUTORIAL_STATE_ATTENTION;
    }

    public virtual void moveToNextInstruction()
    {
        //Error decoding local variables: Signature type sequence must have at least one element.
        m_subStrIdx = 0;
        Debug.Log("current instruction id:" + (object)m_curInstructionId);
        if (m_instructions[m_curInstructionId].m_tringToPerformInstructionId > -1)
        {
            performAltInstruction(m_curInstructionId);
        }
        else if (m_instructions[m_curInstructionId].m_bPerformedAltInstruction)
        {
            m_instructions[m_curInstructionId].m_bPerformedAltInstruction = false;
            splitInstructionForPrompt(m_curInstructionId);
        }
        else if (m_instructions[m_curInstructionId].m_bHasIntroDialog)
        {
            m_instructions[m_curInstructionId].m_bHasInstructionAvilable = false;
            m_instructions[m_curInstructionId].m_bHasInstructionCarriedOut = true;
            if (m_instructions[m_curInstructionId].m_nextInstructionId < m_maxValidInstructionCount)
            {
                m_curInstructionId = m_instructions[m_curInstructionId].m_nextInstructionId;
                m_instructions[m_curInstructionId].m_bHasInstructionAvilable = true;
                splitInstructionForPrompt(m_curInstructionId);
            }
        }
        else if (m_instructions[m_curInstructionId].m_bHasInstructionCarriedOut && m_instructions[m_curInstructionId].m_bHasFinishedPromp && m_instructions[m_curInstructionId].m_nextInstructionId < m_maxValidInstructionCount)
        {
            m_curInstructionId = m_instructions[m_curInstructionId].m_nextInstructionId;
            m_instructions[m_curInstructionId].m_bHasInstructionAvilable = true;
            splitInstructionForPrompt(m_curInstructionId);
        }

        if (!m_instructions[m_curInstructionId].m_bPerformedAltInstruction)
        {
            tutorial_state = TUTORIAL_STATE_PROCESS;
        }
    }

    public virtual void FixedUpdate()
    {
    }//Error decoding local variables: Signature type sequence must have at least one element.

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
