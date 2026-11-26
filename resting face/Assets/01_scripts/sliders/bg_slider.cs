using UnityEngine;
using UnityEngine.UI;

public class bg_slider : MonoBehaviour
{
    private Slider slideee;

    public Vector3 startPos, endPos;
    public Transform target;

    void Start()
    {
        slideee = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        target.position = Vector3.Lerp(startPos, endPos, slideee.value);
    }
}
