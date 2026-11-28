using UnityEngine;
using UnityEngine.UI;

public class ColorWaver : MonoBehaviour
{
    public float WaverTime = 1f;
    private bool SpriteMode = false;
    private SpriteRenderer heartRendin;
    private Image heartImage;
    public Color colorOne;
    public Color colorTwo;
    private float timeToColor = 0f;
    bool toTwo = true;
    bool stopAtNext = false;

    void Start()
    {
        if(GetComponent<SpriteRenderer>() != null) SpriteMode = true; else SpriteMode = false;

        if(SpriteMode) heartRendin = GetComponent<SpriteRenderer>();
        else heartImage = GetComponent<Image>();
    }

    void Update()
    {
        if(SpriteMode)
        {
            if(timeToColor < WaverTime)
            {
                if(toTwo) heartRendin.color = Color.Lerp(colorOne, colorTwo, timeToColor / WaverTime);
                else heartRendin.color = Color.Lerp(colorTwo, colorOne, timeToColor / WaverTime);
                timeToColor += Time.deltaTime;
            }

            else if(timeToColor >= WaverTime)
            {
                if(stopAtNext) { stopAtNext = false; this.enabled = false; }
                toTwo = !toTwo;
                timeToColor = 0;

                if(toTwo) heartRendin.color = Color.Lerp(colorOne, colorTwo, timeToColor / WaverTime);
                else heartRendin.color = Color.Lerp(colorTwo, colorOne, timeToColor / WaverTime);
                timeToColor += Time.deltaTime;
            }
        }
        else
        {
            if(timeToColor < WaverTime)
            {
                if(toTwo) heartImage.color = Color.Lerp(colorOne, colorTwo, timeToColor / WaverTime);
                else heartImage.color = Color.Lerp(colorTwo, colorOne, timeToColor / WaverTime);
                timeToColor += Time.deltaTime;
            }

            else if(timeToColor >= WaverTime)
            {
                if(stopAtNext) { stopAtNext = false; this.enabled = false; }
                toTwo = !toTwo;
                timeToColor = 0;

                if(toTwo) heartImage.color = Color.Lerp(colorOne, colorTwo, timeToColor / WaverTime);
                else heartImage.color = Color.Lerp(colorTwo, colorOne, timeToColor / WaverTime);
                timeToColor += Time.deltaTime;
            }
        }
    }

    public void StopAtNextColor()
    {
        stopAtNext = true;
    }
}
