//need a way to reset the level to its original state

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI.Extensions;

public class GameWrangler : MonoBehaviour
{
    public mouseCursor Cursorr;
    private InputAction escapeGame;

    private int gameState = 1;
    private bool bRoute = false; //only relevant at 
    private bool transitioning = false, moviePlaying = false;

    public float blinkTime = 1f;

    [Header("Movies")]
    public float frameRate = 0.25f;
    public SpriteRenderer filmScreen;
    public GameObject filmMatte;
    public GameObject UI;

    [Header("GameState 1")]
    public GameObject[] intro;
    public GameObject[] body;
    public Sprite[] introScene;

    [Header("GameState 2")]
    public Slider stateTwoSlider;
    public Fader stateTwoKnobFader;
    public Fader stateTwoSliderBGFader;
    public float stateTwoTransVal = 0.95f;
    public Transform stateTwoTarget;
    public Fader stateTwoFader;
    
    [Header("GameState 3")]
    public GameObject postThreeUI;
    public Slider stateThreeSlider;
    public ColorWaver stateThreeColorWaver;
    public float stateThreeTransVal = 0.96f;
    public SpriteRenderer figarTarget;
    public Sprite[] hiddenFigars;
    public GameObject wholeLevelMatte;
    public Sprite[] bearIsLonely;
    public Sprite[] moonIsCold;

    [Header("GameState 4")]
    public Slider stateFourSliderOne;
    public Slider stateFourSliderTwo;
    public ColorWaver stateFourColorWaverOne, stateFourColorWaverTwo;
    public float sFourSlideOneLowerBound, sFourSlideOneUpperBound;
    public float sFourSlideTwoLowerBound, sFourSlideTwoUpperBound;

    public SpriteRenderer pookieBear;
    public Transform pookieBearPivot;
    public Vector3 bearHugPos;
    public Color[] bearShades;
    public float bearRate;
    public Sprite[] bearIsHungry;

    [Header("GameState 5")]
    public UI_Knob2 bearKnob;
    public GameObject bearKnobVisual;
    public Transform bearPivot;
    public float undergroundTargetRotation;
    public GameObject[] underground;
    public SpriteRenderer well;

    [Header("GameState 6")]
    public UI_Knob2 pipeKnob;
    public GameObject pipeKnobVisual;
    public float stateSixTransVal = 0.95f;
    public GameObject[] pipeSegments;

    [Header("GameState 7")]
    public Slider stateSevenSlider;
    public float stateSevenClosedPos = 0.05f;
    public float stateSevenOpenPos = 0.95f;
    public float doorPropsDisappearPoint = 0.2f;
    public float stateSevenScaleLowerBound = 0.08f;
    public float stateSevenScaleUpperBound = 1f;
    public Transform[] doorProps;

    [Header("GameState 8")]
    public GameObject sineDisplay;
    public wabes targetWave;
    public UI_Knob2 oscOneKnob;
    public UI_Knob2 oscTwoKnob;
    public Slider oscOneSlider;
    public Slider oscTwoSlider;
    public float giveAndTake = 0.15f;
    bool sinePuzzleFinished = false;

    [Header("GameState 9")]
    public Slider lowSlide;
    public Slider midSlide;
    public Slider highSlide;
    public SpriteRenderer lowPipe;
    public SpriteRenderer midPipe;
    public SpriteRenderer highPipe;
    public int lowPipeSol = 0;
    public int midPipeSol = 0;
    public int highPipeSol = 0;
    public Sprite[] lowPipeOps;
    public Sprite[] midPipeOps;
    public Sprite[] highPipeOps;
    public Sprite[] twoChoicesMonologue;

    [Header("GameState 10")]
    public UI_Knob2 treeKnob;
    public GameObject treeKnobVisual;
    public float leftChoiceThresh = 0.05f;
    public float rightChoiceThresh = 0.95f;
    public Sprite[] darkChoice;
    public Sprite[] lightChoice;

    [Header("GameState 11A")]
    public bool fruitClicked = false;
    public float eatingReclineTresh = -80f;
    public GameObject fruitRenderer;
    public Button fruitButton;
    public Sprite[] bearIsSleepy;

    [Header("GameState 11B")]
    public GameObject bigTree;
    public Slider stateElevenSlider;
    public float stateElevenThresh = 0.95f;
    public float bearStandingAngle = 0;
    bool elevenBLeverUp = false;

    [Header("GameState 12")]
    public UI_Knob2 xAxisKnob;
    public UI_Knob2 yAxisKnob;
    public GameObject map;
    public Transform pawn;
    public float stateTwelveOffset = 0.4f;
    public float targetX, targetY, mapGiveAndTake;

    [Header("GameState 13")]
    public ButtonGrid grid;
    public GameObject dotsAndKnobs;
    public GameObject gridVisual;
    public bool[] goal;

    [Header("GameState 14")]
    public GameObject kitchenTimer;
    public GameObject rocket;
    public GameObject ourBear;
    public UI_Knob2 timerKnob;
    public float TimerThresh = 0.95f;
    public float tickAmount = 5f;
    public float tickRate = 0.1f;
    public Sprite[] sleepStats;
    public Sprite[] bearAndMoonAreSleepy;

    void Start()
    {
        escapeGame = InputSystem.actions.FindAction("Escape");

        filmScreen.gameObject.SetActive(false);
        filmMatte.SetActive(false);

        if(gameState == 1)
        {
            foreach(GameObject intr in intro) intr.SetActive(true);
        }

        //disable everythiiiiiiiiing
    }

    void Update()
    {
        if(escapeGame.WasPressedThisFrame()) Application.Quit();

        if(transitioning || moviePlaying) { Cursorr.gameObject.SetActive(false); Cursor.lockState = CursorLockMode.Locked; return; } else {  Cursor.lockState = CursorLockMode.None; Cursorr.gameObject.SetActive(true); }

        switch(gameState)
        {
            case 1:
                if(Keyboard.current.anyKey.wasPressedThisFrame) StartCoroutine(TweenOneAndTwo());
                break;
            case 2:
                stateTwoTarget.localScale = new Vector3(Mathf.Lerp(0, 1, stateTwoSlider.value), stateTwoTarget.localScale.y, stateTwoTarget.localScale.z);
                
                if(stateTwoSlider.value > stateTwoTransVal) StartCoroutine(TweenTwoAndThree());
                break;
            case 3:
                if(stateThreeSlider.value > stateThreeTransVal) StartCoroutine(TweenThreeAndFour());
                break;
            case 4:
                if((stateFourSliderOne.value <= sFourSlideOneUpperBound)
                && (stateFourSliderOne.value >= sFourSlideOneLowerBound)
                && (stateFourSliderTwo.value <= sFourSlideTwoUpperBound)
                && (stateFourSliderTwo.value >= sFourSlideTwoLowerBound))
                {
                    StartCoroutine(TweenFourAndFive());
                }
                break;
            case 5:
                if(bearKnob.transform.eulerAngles.z >= (360 - undergroundTargetRotation) || bearKnob.transform.eulerAngles.z <= undergroundTargetRotation) StartCoroutine(TweenFiveAndSix());
                break;
            case 6:
                int pipeNo = (int)Mathf.Round(pipeSegments.Length * pipeKnob.CurrentValue) - 1;
                for(int i=0; i<pipeSegments.Length; i++)
                { if(i <= pipeNo) pipeSegments[i].SetActive(true); else pipeSegments[i].SetActive(false); }

                if(pipeKnob.CurrentValue >= stateSixTransVal) StartCoroutine(TweenSixAndSeven());
                break;
            case 7: 
                if(stateSevenSlider.value <= stateSevenClosedPos)  StartCoroutine(TweenSevenAndEight());
                break;
            case 8:
                if(!sinePuzzleFinished 
                && oscOneKnob.CurrentValue > targetWave.amplitudeOne - giveAndTake 
                && oscOneKnob.CurrentValue < targetWave.amplitudeOne + giveAndTake
                && oscTwoKnob.CurrentValue > targetWave.amplitudeTwo - giveAndTake 
                && oscTwoKnob.CurrentValue < targetWave.amplitudeTwo + giveAndTake
                && oscOneSlider.value == (int) targetWave.waveOne && oscTwoSlider.value == (int) targetWave.waveTwo)
                { 
                    sinePuzzleFinished = true; 
                    
                    sineDisplay.SetActive(false);
                    oscOneKnob.gameObject.SetActive(false);
                    oscTwoKnob.gameObject.SetActive(false);
                    oscOneSlider.gameObject.SetActive(false);
                    oscTwoSlider.gameObject.SetActive(false);
                }

                if( sinePuzzleFinished && stateSevenSlider.value >= stateSevenOpenPos)
                {
                    StartCoroutine(TweenEightAndNine());
                }
                break;
            case 9:
                lowPipe.sprite = lowPipeOps[(int) lowSlide.value];
                midPipe.sprite = midPipeOps[(int) midSlide.value];
                highPipe.sprite = highPipeOps[(int) highSlide.value];

                if(((int) lowSlide.value == lowPipeSol) && ((int) midSlide.value == midPipeSol) && ((int) highSlide.value == highPipeSol))
                {
                    StartCoroutine(TweenNineAndTen());
                }
                //pipe puzzle -> two ways through the forest cutscene -> rotate knob
                break;
            case 10:
                if(treeKnob.CurrentValue >= rightChoiceThresh)
                {
                    StartCoroutine(TweenTenAndEleven());
                }
                else if(treeKnob.CurrentValue <= leftChoiceThresh)
                {
                    bRoute = true;
                    StartCoroutine(TweenTenAndEleven());
                }
                break;
            case 11:
                if(!bRoute)
                {
                    if(fruitClicked && bearKnob.transform.eulerAngles.z <= eatingReclineTresh)
                    {
                        StartCoroutine(TweenElevenAndTwelve());
                    }
                }
                else
                {
                    if(stateElevenSlider.value >= stateElevenThresh) { StartCoroutine(TweenElevenAndTwelve()); }
                }
                break;
            case 12:
                pawn.localPosition = new Vector3(xAxisKnob.CurrentValue - stateTwelveOffset, yAxisKnob.CurrentValue, pawn.localPosition.z);

                if(pawn.localPosition.x >= targetX - mapGiveAndTake && pawn.localPosition.x <= targetX + mapGiveAndTake
                && pawn.localPosition.y >= targetY - mapGiveAndTake && pawn.localPosition.y <= targetY + mapGiveAndTake) StartCoroutine(TweenTwelveAndThirteen());
                break;
            case 13:
                for(int i=0; i<goal.Length; i++)
                {
                    if(grid.dotValues[i] != goal[i]) break;

                    if(i == goal.Length - 1) StartCoroutine(TweenThirteenAndFourteen());
                }
                break;
            case 14:
                if(timerKnob.CurrentValue >= TimerThresh)
                {
                    StartCoroutine(FourteenToEnd());
                }
                break;
            
            default:
                break;
        }

        if(gameState >= 3)
        {
            int slide = (int)Mathf.Round(hiddenFigars.Length * stateThreeSlider.value);
            if (slide == hiddenFigars.Length) slide--;
            figarTarget.sprite = hiddenFigars[slide];

            if(stateThreeSlider.value >= stateThreeTransVal)
            {
                wholeLevelMatte.SetActive(false);
                postThreeUI.SetActive(true);

            }
            else
            {
                wholeLevelMatte.SetActive(true);
                postThreeUI.SetActive(false);
            }
        }
    
        if(gameState >= 5)
        {
            if(!elevenBLeverUp)
            {
                bearPivot.eulerAngles = new Vector3(bearPivot.eulerAngles.x,  bearPivot.eulerAngles.y, bearKnob.transform.eulerAngles.z + 90f);
            }

            if(bearKnob.transform.eulerAngles.z >= (360 - undergroundTargetRotation) || bearKnob.transform.eulerAngles.z <= undergroundTargetRotation)
            {
                foreach(GameObject under in underground) under.SetActive(true);
            }
            else
            {
                foreach(GameObject under in underground) under.SetActive(false);
            }
        }

        if(gameState >= 7)
        {
            foreach(Transform trans in doorProps) trans.localScale = new Vector3 (Mathf.Lerp(stateSevenScaleLowerBound, stateSevenScaleUpperBound, stateSevenSlider.value), trans.localScale.y, trans.localScale.z);
            if(stateSevenSlider.value <= doorPropsDisappearPoint)
            {
                foreach(Transform trans in doorProps) trans.gameObject.SetActive(false);

                if(!sinePuzzleFinished)
                {
                    sineDisplay.SetActive(true);
                    oscOneKnob.gameObject.SetActive(true);
                    oscTwoKnob.gameObject.SetActive(true);
                    oscOneSlider.gameObject.SetActive(true);
                    oscTwoSlider.gameObject.SetActive(true);
                }
            }
            else
            {
                foreach(Transform trans in doorProps) trans.gameObject.SetActive(true);
                sineDisplay.SetActive(false);
                oscOneKnob.gameObject.SetActive(false);
                oscTwoKnob.gameObject.SetActive(false);
                oscOneSlider.gameObject.SetActive(false);
                oscTwoSlider.gameObject.SetActive(false);
            }
        }
    }

    IEnumerator TweenOneAndTwo()
    {
        transitioning = true; 

        foreach(GameObject intr in intro) intr.SetActive(false);

        yield return new WaitForSeconds(blinkTime);

        StartCoroutine(PlayMovie(introScene));
        yield return new WaitUntil(() => !moviePlaying);

        yield return new WaitForSeconds(blinkTime);
        
        stateTwoSlider.gameObject.SetActive(true);
        foreach(GameObject bod in body) bod.SetActive(true);
        StartCoroutine(stateTwoFader.FadeOut());
        yield return new WaitForSeconds(stateTwoFader.fadeTime);

        gameState = 2;
        transitioning = false;
    }

    IEnumerator TweenTwoAndThree()
    {
        stateThreeSlider.gameObject.SetActive(true);

        stateTwoSlider.enabled = false;
        StartCoroutine(stateTwoKnobFader.FadeOut());
        StartCoroutine(stateTwoSliderBGFader.FadeOut());
        yield return new WaitForSeconds(stateTwoKnobFader.fadeTime);
        stateTwoSlider.gameObject.SetActive(false);

        gameState = 3;
        yield return null;
    }

    IEnumerator TweenThreeAndFour()
    {
        transitioning = true;

        stateThreeSlider.enabled = false;
        stateThreeColorWaver.StopAtNextColor();
        postThreeUI.SetActive(true);

        wholeLevelMatte.SetActive(false);
        yield return new WaitForSeconds (blinkTime);

        StartCoroutine(PlayMovie(bearIsLonely));
        yield return new WaitUntil(() => !moviePlaying);
        StartCoroutine(PlayMovie(moonIsCold));
        yield return new WaitUntil(() => !moviePlaying);

        stateFourSliderOne.gameObject.SetActive(true);
        stateFourSliderTwo.gameObject.SetActive(true);
        pookieBear.gameObject.SetActive(true);

        stateThreeSlider.enabled = true;
        
        gameState = 4;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenFourAndFive()
    {
        transitioning = true;

        stateFourSliderOne.enabled = false;
        stateFourSliderTwo.enabled = false;
        stateFourColorWaverOne.StopAtNextColor();
        stateFourColorWaverTwo.StopAtNextColor();

        //needs also to get bigger

        for(int i = 0; i < bearShades.Length; i++)
        {
            pookieBear.color = bearShades[i];
            pookieBearPivot.localScale = new Vector3(pookieBearPivot.localScale.x * 1.1f, pookieBearPivot.localScale.y * 1.1f, pookieBearPivot.localScale.z);
            yield return new WaitForSeconds(bearRate);
        }

        ourBear.transform.localScale = new Vector3(ourBear.transform.localScale.x * -1, ourBear.transform.localScale.y, ourBear.transform.localScale.z);
        pookieBearPivot.position = bearHugPos;

        yield return new WaitForSeconds(bearRate * 5f);

        StartCoroutine(PlayMovie(bearIsHungry));
        yield return new WaitUntil(() => !moviePlaying);

        pookieBear.gameObject.SetActive(false);
        ourBear.transform.localScale = new Vector3(ourBear.transform.localScale.x * -1, ourBear.transform.localScale.y, ourBear.transform.localScale.z);

        StartCoroutine(PlayMovie(moonIsCold));
        yield return new WaitUntil(() => !moviePlaying);

        bearKnob.gameObject.SetActive(true);
        bearKnobVisual.gameObject.SetActive(true);

        gameState = 5;

        stateFourSliderOne.enabled = true;
        stateFourSliderTwo.enabled = true;

        transitioning = false;

        yield return null;
    }

    IEnumerator TweenFiveAndSix()
    {
        pipeKnob.gameObject.SetActive(true);
        pipeKnobVisual.gameObject.SetActive(true);
        well.gameObject.SetActive(true);

        gameState = 6;

        yield return null;
    }

    IEnumerator TweenSixAndSeven()
    {
        pipeKnob.gameObject.SetActive(false);
        pipeKnobVisual.gameObject.SetActive(false);
        stateSevenSlider.gameObject.SetActive(true);

        gameState = 7;

        yield return null;
    }

    IEnumerator TweenSevenAndEight()
    {
        gameState = 8;

        yield return null;
    }

    IEnumerator TweenEightAndNine()
    {

        lowSlide.gameObject.SetActive(true);
        midSlide.gameObject.SetActive(true);
        highSlide.gameObject.SetActive(true);

        lowPipe.gameObject.SetActive(true);
        midPipe.gameObject.SetActive(true);
        highPipe.gameObject.SetActive(true);

        gameState = 9;

        yield return null;
    }

    IEnumerator TweenNineAndTen()
    {
        transitioning = true;

        lowSlide.gameObject.SetActive(false);
        midSlide.gameObject.SetActive(false);
        highSlide.gameObject.SetActive(false);

        yield return new WaitForSeconds(blinkTime);

        StartCoroutine(PlayMovie(twoChoicesMonologue));
        yield return new WaitUntil(() => !moviePlaying);

        treeKnob.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.02f);
        treeKnobVisual.gameObject.SetActive(true);

        gameState = 10;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenTenAndEleven()
    {
        transitioning = true;
        treeKnob.gameObject.SetActive(false);
        treeKnobVisual.gameObject.SetActive(false);

        if(!bRoute)
        {
            StartCoroutine(PlayMovie(lightChoice));
            yield return new WaitUntil(() => !moviePlaying);

            fruitRenderer.gameObject.SetActive(true);
            fruitButton.gameObject.SetActive(true);
        }
        else
        {
            StartCoroutine(PlayMovie(darkChoice));
            yield return new WaitUntil(() => !moviePlaying);

            //suck the tree in
            bigTree.SetActive(false);
            stateFourSliderOne.gameObject.SetActive(false);
            stateFourSliderTwo.gameObject.SetActive(false);
            stateElevenSlider.gameObject.SetActive(true);
        }

        gameState = 11;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenElevenAndTwelve()
    {
        if(!bRoute)
        {
            transitioning = true;

            //fruit fall
            fruitRenderer.gameObject.SetActive(false);

            StartCoroutine(PlayMovie(bearIsSleepy, true));
            yield return new WaitUntil(() => !moviePlaying);
            StartCoroutine(PlayMovie(sleepStats));
            yield return new WaitUntil(() => !moviePlaying);
            foreach(GameObject intr in intro) intr.SetActive(true);
            foreach(GameObject bod in body) bod.SetActive(false);
            gameState = 0;
        }
        else
        {
            bearKnob.gameObject.SetActive(false);
            bearKnobVisual.SetActive(false);
            
            xAxisKnob.gameObject.SetActive(true);
            yAxisKnob.gameObject.SetActive(true);
            map.SetActive(true);

            bearPivot.eulerAngles = new Vector3(bearPivot.eulerAngles.x,  bearPivot.eulerAngles.y, bearStandingAngle);

            gameState = 12;
        }
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenTwelveAndThirteen()
    {

        grid.gameObject.SetActive(true);
        dotsAndKnobs.gameObject.SetActive(true);

        gameState = 13;

        yield return null;
    }

    IEnumerator TweenThirteenAndFourteen()
    {
        grid.gameObject.SetActive(false);
        gridVisual.SetActive(true);
        timerKnob.gameObject.SetActive(true);
        kitchenTimer.gameObject.SetActive(true);
    
        gameState = 14;

        yield return null;
    }

    IEnumerator FourteenToEnd()
    {
        transitioning = true;

        timerKnob.gameObject.SetActive(false);

        while(kitchenTimer.transform.eulerAngles.z < 0)
        {
            kitchenTimer.transform.eulerAngles = new Vector3(kitchenTimer.transform.eulerAngles.x, kitchenTimer.transform.eulerAngles.y, kitchenTimer.transform.eulerAngles.z + tickAmount);
            yield return new WaitForSeconds(tickRate);
        }

        rocket.gameObject.SetActive(true);
        yield return new WaitForSeconds(blinkTime * 2);

        StartCoroutine(PlayMovie(bearAndMoonAreSleepy));
        ourBear.SetActive(false);
        yield return new WaitUntil(() => !moviePlaying);

        yield return new WaitForSeconds(blinkTime * 2);

        StartCoroutine(PlayMovie(sleepStats));
        yield return new WaitUntil(() => !moviePlaying);
        foreach(GameObject intr in intro) intr.SetActive(true);
        foreach(GameObject bod in body) bod.SetActive(false);
        gameState = 0;

        gameState = 0;
        transitioning = false;
        yield return null;
    }

    IEnumerator PlayMovie(Sprite[] film, bool matteOnAfter = false)
    {
        moviePlaying = true;
        UI.SetActive(false);
        filmMatte.SetActive(true);
        filmScreen.sprite = film[0];
        filmScreen.gameObject.SetActive(true);

        for(int i = 0; i < film.Length; i++)
        {
            filmScreen.sprite = film[i];
            yield return new WaitForSeconds(frameRate);
        }

        filmScreen.gameObject.SetActive(false);
        if(!matteOnAfter) filmMatte.SetActive(false);
        UI.SetActive(true);
        moviePlaying = false;

        yield return null;
    }

    //buttons

    public void ClickBear()
    {
        if(transitioning) return;

        if(gameState == 4)
        {
            StartCoroutine(PlayMovie(bearIsLonely));
        }
        else if(gameState >= 5)
        {
            StartCoroutine(PlayMovie(bearIsHungry));
        }
    } 

    public void ClickMoon()
    {
        if(transitioning) return;

        if(gameState >= 4)
        {
            StartCoroutine(PlayMovie(moonIsCold));
        }
    }

    public void ClickFruit()
    {
        fruitClicked = true;
    }
}