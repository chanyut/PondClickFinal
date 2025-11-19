using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpacial : CoinManager
{
    
    protected override void ApplyEffect()
    {
        
        eventTime = 5f;
        PondManager.instance.IsSpecialEvent = true;
        Timerunning();
        PondManager.instance.UpdateChillUI();
    }

}
