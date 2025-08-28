using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGunController : MonoBehaviour
{
    public Weapon[] weapons;
    private int currentWeaponIndex = 0;
    private Weapon actualWeapon;

    private bool isAuto = false;
    private bool isSemi = false;

    private void Start()
    {
        EquipWeapon(currentWeaponIndex);
    }

    private void Update()
    {
        HandleScrollInput();

        if (isAuto && Input.GetMouseButton(0))
        {
            actualWeapon.Shoot();
        }
        else if (isSemi && Input.GetMouseButtonDown(0))
        {
            actualWeapon.Shoot();
        }
    }

    private void HandleScrollInput()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll > 0f)
        {
            currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Length;
            EquipWeapon(currentWeaponIndex);
        }
        else if (scroll < 0f)
        {
            currentWeaponIndex--;
            if (currentWeaponIndex < 0) currentWeaponIndex = weapons.Length - 1;
            EquipWeapon(currentWeaponIndex);
        }
    }

    private void EquipWeapon(int index)
    {
        actualWeapon = weapons[index];
        Debug.Log("Arma equipada: " + actualWeapon.weaponName);

        // Activa solo el arma actual, desactiva las demás
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].gameObject.SetActive(i == index);
        }

        switch (actualWeapon)
        {
            case AutomaticRifle:
                isAuto = true;
                isSemi = false;
                Debug.Log("Modo de disparo: Automático");
                break;

            case HandGun:
                isAuto = false;
                isSemi = true;
                Debug.Log("Modo de disparo: Semi-Automático");
                break;

            default:
                isAuto = false;
                isSemi = false;
                Debug.Log("Arma desconocida");
                break;
        }
    }
}
