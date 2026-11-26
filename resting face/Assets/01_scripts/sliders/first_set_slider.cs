using UnityEngine;
using UnityEngine.UI;

public class first_set_slider : MonoBehaviour
{
    public Transform target;
    public float beginScale, endScale;
    private Slider currentSlider;
    public GameObject secondSlider;

    private void Start()
    {
        currentSlider = GetComponent<Slider>();
    }

    void Update()
    {
        target.localScale = new Vector3 (Mathf.Lerp(beginScale, endScale, currentSlider.value), target.localScale.y, target.localScale.z);
        if(currentSlider.value > 0.95f) { secondSlider.SetActive(true); } else secondSlider.SetActive(false);
    }
}
