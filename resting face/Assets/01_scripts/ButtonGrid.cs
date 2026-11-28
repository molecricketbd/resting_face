using UnityEngine;

public class ButtonGrid : MonoBehaviour
{
    public bool[] dotValues;
    public SpriteRenderer[] dotsColor;
    public SpriteRenderer[] dotsSize;
    public Color onColor;
    public Color offColor;
    public float offSize = 0.05f;
    public float onSize = 0.1f;

    void Awake()
    {
        UpdateVisuals();    
    }

    void Start()
    {
        UpdateVisuals();
    }
    
    private void UpdateVisuals()
    {
        for(int i=0; i<dotValues.Length; i++)
        {
            if(dotValues[i])
            {
                dotsColor[i].color = onColor;
                dotsSize[i].transform.localScale = new Vector3 (onSize, onSize, 1);
            }
            else
            {
                dotsColor[i].color = offColor;
                dotsSize[i].transform.localScale = new Vector3 (offSize, offSize, 1);
            }
        }
    }

    public void ToggleDot(int dotNumber)
    {
        dotValues[dotNumber] = !dotValues[dotNumber];
        UpdateVisuals();
    }
}
