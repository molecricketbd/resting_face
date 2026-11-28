using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Fader : MonoBehaviour
{
    public float fadeTime;

    public SpriteRenderer targetSprite;
    public Image targetImage;
    public bool spriteMode = true;

    public IEnumerator FadeOut()
    {
        if(targetSprite != null) spriteMode = true; else spriteMode = false;

        float initAlpha = (spriteMode) ? targetSprite.color.a : targetImage.color.a;

        float currentTime = 0;
        while(currentTime < fadeTime)
        {
            currentTime += Time.deltaTime;

            if(spriteMode)
            {
                targetSprite.color = new Vector4 (targetSprite.color.r, targetSprite.color.g, targetSprite.color.b, Mathf.Lerp(initAlpha, 0, (float) (currentTime / fadeTime)));
            }
            else
            {
                targetImage.color = new Vector4 (targetImage.color.r, targetImage.color.g, targetImage.color.b, Mathf.Lerp(initAlpha, 0, (float) (currentTime / fadeTime)));
            }
            yield return null;
        }

        gameObject.SetActive(false);
    }
}
