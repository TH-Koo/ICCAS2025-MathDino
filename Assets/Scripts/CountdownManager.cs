using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameStartOverlayManager : MonoBehaviour
{
    public Image blackOverlayImage;
    public TextMeshProUGUI countdownText;

    public float fadeDuration = 1f;

    private void Start()
    {
        StartCoroutine(ShowCountdownWithFadeOut());
    }

    public IEnumerator ShowCountdownWithFadeOut()
    {
        // 1. 불투명하게 만들기 (알파값 1)
        blackOverlayImage.color = new Color(0, 0, 0, 1f);
        countdownText.gameObject.SetActive(true);

        // 2. 3초 카운트
        for (int i = 3; i >= 1; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1f);
        }

        countdownText.text = "시작!";
        yield return new WaitForSeconds(1f);

        // 3. 페이드 아웃 (알파값 1 → 0)
        float elapsed = 0f;
        Color startColor = blackOverlayImage.color;
        while (elapsed < fadeDuration)
        {
            float t = elapsed / fadeDuration;
            blackOverlayImage.color = new Color(0, 0, 0, Mathf.Lerp(1f, 0f, t));
            elapsed += Time.deltaTime;
            yield return null;
        }

        blackOverlayImage.color = new Color(0, 0, 0, 0f);
        countdownText.gameObject.SetActive(false);
        gameObject.SetActive(false); // 오버레이 오브젝트 비활성화
    }
}
