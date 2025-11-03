using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    [SerializeField] private GameObject weaponLogic;
    [SerializeField] private WeaponDamage weaponDamage;
    
    public void EnableWeapon()
    {
            weaponDamage.EnableWeapon();
    }
    
    public void DisableWeapon()
    {
        if (weaponDamage != null)
            weaponDamage.DisableWeapon();
    }
    
    public void SetAttackData(int damage, float knockback)
    {
        if (weaponDamage != null)
            weaponDamage.SetAttackData(damage, knockback);
    }
}