using UnityEngine;

public class AnimationEventBridge : MonoBehaviour
{
    private WeaponHandler weaponHandler;
    
    private void Start()
    {
        weaponHandler = GetComponentInParent<WeaponHandler>();
    }
    
    public void EnableWeapon()
    {
        if (weaponHandler != null)
            weaponHandler.EnableWeapon();
    }
    
    public void DisableWeapon()
    {
        if (weaponHandler != null)
            weaponHandler.DisableWeapon();
    }
}