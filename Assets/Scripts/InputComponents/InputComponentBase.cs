using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InputComponentBase : MonoBehaviour
{
    public Action<float> onChangeX;
    public Action<float> onChangePower;
    public Action onTryLaunch;
}
