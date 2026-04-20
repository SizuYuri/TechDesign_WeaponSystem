using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private Weapon[] weapons;

    private int currentIndex = 0;

    private void Start()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].gameObject.SetActive(i == 0);
        }
    }

    private void Update()
    {
        if (weapons.Length == 0)
            return;

        if (weapons[currentIndex].IsReloading)
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            int nextIndex = currentIndex + 1;
            if (nextIndex >= weapons.Length)
                nextIndex = 0;

            SwitchTo(nextIndex);
        }
        else if (scroll < 0f)
        {
            int nextIndex = currentIndex - 1;
            if (nextIndex < 0)
                nextIndex = weapons.Length - 1;

            SwitchTo(nextIndex);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) && weapons.Length > 0) SwitchTo(0);
        if (Input.GetKeyDown(KeyCode.Alpha2) && weapons.Length > 1) SwitchTo(1);
        if (Input.GetKeyDown(KeyCode.Alpha3) && weapons.Length > 2) SwitchTo(2);
    }

    private void SwitchTo(int index)
    {
        if (index == currentIndex)
            return;

        weapons[currentIndex].gameObject.SetActive(false);
        weapons[index].gameObject.SetActive(true);
        currentIndex = index;
    }
}