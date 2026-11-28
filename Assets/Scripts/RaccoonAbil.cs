using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RaccoonAbil: Ability
{
    [SerializeField] Light2D nightLight;   // child light, disabled by default
    bool on;

    protected override void OnPressed()
    {
        var cam = Camera.main;
        int mask = 1 << LayerMask.NameToLayer("NightVision");
        cam.cullingMask = on ? cam.cullingMask | mask : cam.cullingMask & ~mask;
        if (nightLight != null) nightLight.enabled = on;
    }
}