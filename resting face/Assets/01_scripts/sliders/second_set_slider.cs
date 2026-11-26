using UnityEngine;
using UnityEngine.UI;

public class second_set_slider : MonoBehaviour
{
    public Sprite[] figars;
    public SpriteRenderer renderererer;
    public GameObject matte;
    public GameObject body_ui;

    private Slider currentSlider;

    private void Start()
    {
        currentSlider = GetComponent<Slider>();
    }

    void Update()
    {
        int slide = (int)Mathf.Round(figars.Length * currentSlider.value);
        if (slide == figars.Length) slide--;
        renderererer.sprite = figars[slide];

        if(currentSlider.value > (1 - (1 / figars.Length + 0.01f))) { body_ui.SetActive(true); matte.SetActive(false); } else { body_ui.SetActive(false); matte.SetActive(true); }
    }
}
