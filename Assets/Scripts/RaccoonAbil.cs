using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RaccoonAbil: Ability
{
    [SerializeField] Light2D nightLight;   // child light, disabled by default
    bool on;

    protected override void OnPressed()
    {
        on = !on;
        var cam = Camera.main;
        int dark = 1 << LayerMask.NameToLayer("NightVision");   // the layer your black sprite is on

        cam.cullingMask = on
            ? cam.cullingMask & ~dark    // raccoon sees the room: hide the darkness
            : cam.cullingMask | dark;    // darkness comes back
    }
}