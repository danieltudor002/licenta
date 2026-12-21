using UnityEngine;
using System;

[Flags]
public enum KillContext 
{ 
    None = 0, 
    Aerial = 1, 
    Dash = 2, 
    Slide = 4, 
    Bhop = 8 
}