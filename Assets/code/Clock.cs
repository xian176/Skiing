using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Clock : MonoBehaviour
{
    public TextMeshProUGUI clock;

    public float time = 0;

    private void Update()
    {
            time += Time.unscaledDeltaTime;
            TimeSpan timeSpan = TimeSpan.FromSeconds(time);
            clock.text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                timeSpan.Hours,
                timeSpan.Minutes,
                timeSpan.Seconds);
    }
}
