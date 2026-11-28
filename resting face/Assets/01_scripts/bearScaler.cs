using UnityEngine;
using UnityEngine.UI;

public class bearScaler : MonoBehaviour
{
    private Slider slidee;
    public float slideTransVal = 0.96f;

    public GameObject smallHead, midHead, bigHead;
    private Vector3 smallOGScale, midOGScale, bigOGScale;

    void Start()
    {
        slidee = GetComponent<Slider>();

        smallOGScale = smallHead.transform.localScale;
        midOGScale = midHead.transform.localScale;
        bigOGScale = bigHead.transform.localScale;
    }

    void Update()
    {
        if(slidee.value < (float) (slideTransVal / 3))
        {
            smallHead.SetActive(true);
            smallHead.transform.localScale = Vector3.Lerp(smallOGScale, Vector3.zero, (float) (slidee.value / (float) (slideTransVal / 3)));
        }
        else if(slidee.value >= (float) (slideTransVal / 3) && slidee.value < (float) (2 * (float) (slideTransVal / 3)))
        {
            midHead.SetActive(true);
            smallHead.SetActive(false);
            midHead.transform.localScale = Vector3.Lerp(midOGScale, Vector3.zero, (float) (slidee.value - (float) (slideTransVal / 3)) / (float) (slideTransVal / 3));
        }
        else if (slidee.value >= (float) (2 * (float) (slideTransVal / 3)) && slidee.value < slideTransVal)
        {
            bigHead.SetActive(true);
            midHead.SetActive(false);
            bigHead.transform.localScale = Vector3.Lerp(bigOGScale, Vector3.zero, (float) (slidee.value - (2 *  (float) (slideTransVal / 3))) / (float) (slideTransVal / 3));
        }
        else
        {
            bigHead.SetActive(false);
        }
    }
}
