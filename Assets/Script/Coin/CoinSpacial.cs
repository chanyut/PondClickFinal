using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpacial : CoinManager
{
    private float eventTime = 10f;


    protected override void ApplyEffect()
    {
        PondManager.instance.IsSpecialEvent = true;
        PondManager.instance.UpdateChillUI();
    }

    private void UpdateLifeTime()
    {
        eventTime -= Time.deltaTime;

        if (eventTime <= 0f)
        {
            PondManager.instance.IsSpecialEvent = false;
        }
    }
}
