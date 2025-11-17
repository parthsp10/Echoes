using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OxygenSystem : MonoBehaviour
{
    public float maxOxygen = 100f;
    public float drainPerSecond = 5f;
    public Slider oxygenSlider;

    private float currentOxygen;

    void Start()
    {
        currentOxygen = maxOxygen;

        if (oxygenSlider != null)
        {
            oxygenSlider.maxValue = maxOxygen;
            oxygenSlider.value = currentOxygen;
        }
    }

    void Update()
    {
        currentOxygen -= drainPerSecond * Time.deltaTime;
        currentOxygen = Mathf.Max(0f, currentOxygen);

        if (oxygenSlider != null)
        {
            oxygenSlider.value = currentOxygen;
        }

        if (currentOxygen <= 0f)
        {
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }
    }

    public void Refill(float amount)
    {
        currentOxygen = Mathf.Min(maxOxygen, currentOxygen + amount);
    }
}
