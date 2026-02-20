using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using System;

public class PoolObject : MonoBehaviour
{
    public bool IsHide { get; private set; }

    public virtual void Summon()
    {
        gameObject.SetActive(true);
        IsHide = false;
    }
    public virtual void Hide()
    {
        gameObject.SetActive(false);
        IsHide = true;
    }
}
