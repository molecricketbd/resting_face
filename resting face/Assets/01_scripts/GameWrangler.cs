using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI.Extensions;
using Unity.VisualScripting;

public class GameWrangler : MonoBehaviour
{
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
    public GameObject body;
    public Sprite[] introScene;

    [Header("GameState 2")]
    public Slider stateTwoSlider;
    public float stateTwoTransVal = 0.95f;
    public Transform stateTwoTarget;
    
    [Header("GameState 3")]
    public Slider stateThreeSlider;
    public float stateThreeTransVal = 0.96f;
    public SpriteRenderer figarTarget;
    public Sprite[] hiddenFigars;
    public GameObject wholeLevelMatte;
    public Sprite[] bearIsLonely;
    public Sprite[] moonIsCold;

    [Header("GameState 4")]
    public Slider stateFourSliderOne;
    public Slider stateFourSliderTwo;
    public float sFourSlideOneLowerBound, sFourSlideOneUpperBound;
    public float sFourSlideTwoLowerBound, sFourSlideTwoUpperBound;

    public SpriteRenderer pookieBear;
    public Color[] bearShades;
    public float bearRate;
    public Sprite[] bearHug;
    public Sprite[] bearIsHungry;

    [Header("GameState 5")]
    public UI_Knob2 bearKnob;
    public GameObject bearKnobVisual;
    public Transform bearPivot;
    public float undergroundTargetRotation;
    public GameObject underground;
    public SpriteRenderer well;

    [Header("GameState 6")]
    public UI_Knob2 pipeKnob;
    public GameObject pipeKnobVisual;
    public float stateSixTransVal = 0.95f;
    public GameObject[] pipeSegments;

    [Header("GameState 7")]
    public Slider stateSevenSlider;
    public float stateSevenTransVal = 0.05f;
    public float doorPropsDisappearPoint = 0.2f;
    public float stateSevenScaleLowerBound = 0.08f;
    public float stateSevenScaleUpperBound = 1f;
    public Transform[] doorProps;

    [Header("GameState 8")]
    public GameObject sineDisplay;
    public UI_Knob2 oscOneKnob;
    public UI_Knob2 oscTwoKnob;
    public Slider oscOneSlider;
    public Slider oscTwoSlider;
    public float giveAndTake = 0.05f;

    [Header("GameState 11B")]
    bool elevenBLeverUp = false;

    void Start()
    {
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
        if(transitioning || moviePlaying) { Cursor.visible = false; return; } else { Cursor.visible = true; }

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
                int slide = (int)Mathf.Round(hiddenFigars.Length * stateThreeSlider.value);
                if (slide == hiddenFigars.Length) slide--;
                figarTarget.sprite = hiddenFigars[slide];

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
                if(stateSevenSlider.value <= doorPropsDisappearPoint)
                {
                    foreach(Transform trans in doorProps) trans.gameObject.SetActive(false);
                }
                else
                {
                    foreach(Transform trans in doorProps) trans.gameObject.SetActive(true);
                }
                
                foreach(Transform trans in doorProps) trans.localScale = new Vector3 (Mathf.Lerp(stateSevenScaleLowerBound, stateSevenScaleUpperBound, stateSevenSlider.value), trans.localScale.y, trans.localScale.z);
                
                if(stateSevenSlider.value <= stateSevenTransVal)  StartCoroutine(TweenSevenAndEight());
                break;
            case 8:
                //do sine puzzle -> slide door back - > pipe puzzle visible
                break;
            case 9:
                //pipe puzzle -> two ways through the forest cutscene -> rotate knob
                break;
            case 10:
                if(!bRoute)
                {
                    //rotate knob right -> tree gains fruit -> fruit clickable
                }

                else
                {
                    //rotate knob left -> tree sucked in -> lever visible
                }
                break;
            case 11:
                if(!bRoute)
                { }

                else
                { }
                break;
            case 12:

                break;

            case 13:

                break;

            case 14:
                break;
            
            default:
                break;
        }
    
        if(gameState >= 5)
        {
            if(!elevenBLeverUp)
            {
                bearPivot.eulerAngles = new Vector3(bearPivot.eulerAngles.x,  bearPivot.eulerAngles.y, bearKnob.transform.eulerAngles.z + 90f);
            }

            if(bearKnob.transform.eulerAngles.z >= (360 - undergroundTargetRotation) || bearKnob.transform.eulerAngles.z <= undergroundTargetRotation)
            {
                underground.SetActive(true);
            }
            else
            {
                underground.SetActive(false);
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
        body.SetActive(true);

        gameState = 2;
        transitioning = false;
    }

    IEnumerator TweenTwoAndThree()
    {
        transitioning = true;

        stateThreeSlider.gameObject.SetActive(true);
        stateTwoSlider.gameObject.SetActive(false);

        gameState = 3;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenThreeAndFour()
    {
        transitioning = true;

        stateThreeSlider.gameObject.SetActive(false);

        wholeLevelMatte.SetActive(false);
        yield return new WaitForSeconds (bearIsLonely.Length * frameRate);

        StartCoroutine(PlayMovie(bearIsLonely));
        yield return new WaitUntil(() => !moviePlaying);
        StartCoroutine(PlayMovie(moonIsCold));
        yield return new WaitUntil(() => !moviePlaying);

        stateFourSliderOne.gameObject.SetActive(true);
        stateFourSliderTwo.gameObject.SetActive(true);
        pookieBear.gameObject.SetActive(true);
        
        gameState = 4;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenFourAndFive()
    {
        transitioning = true;

        //needs also to get bigger

        for(int i = 0; i < bearShades.Length; i++)
        {
            pookieBear.color = bearShades[i];
            yield return new WaitForSeconds(bearRate);
        }

        StartCoroutine(PlayMovie(bearHug, true));
        yield return new WaitUntil(() => !moviePlaying);

        StartCoroutine(PlayMovie(bearIsHungry));
        yield return new WaitUntil(() => !moviePlaying);

        bearKnob.gameObject.SetActive(true);
        bearKnobVisual.gameObject.SetActive(true);

        gameState = 5;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenFiveAndSix()
    {
        transitioning = true;

        pipeKnob.gameObject.SetActive(true);
        pipeKnobVisual.gameObject.SetActive(true);
        well.gameObject.SetActive(true);

        gameState = 6;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenSixAndSeven()
    {
        transitioning = true;

        pipeKnob.gameObject.SetActive(false);
        pipeKnobVisual.gameObject.SetActive(false);
        stateSevenSlider.gameObject.SetActive(true);

        gameState = 7;
        transitioning = false;

        yield return null;
    }

    IEnumerator TweenSevenAndEight()
    {
        transitioning = true;

        sineDisplay.SetActive(true);
        oscOneKnob.gameObject.SetActive(true);
        oscTwoKnob.gameObject.SetActive(true);
        oscOneSlider.gameObject.SetActive(true);
        oscTwoSlider.gameObject.SetActive(true);

        gameState = 8;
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
}
