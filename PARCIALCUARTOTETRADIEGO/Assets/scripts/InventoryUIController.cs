using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUIController : MonoBehaviour
{
    [Header("Canvas de páginas")]
    [SerializeField] private GameObject pagina1Canvas;
    [SerializeField] private GameObject pagina2Canvas;

    private bool isInventoryOpen = false;
    private int currentPage = 1;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }

    void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;

        if (isInventoryOpen)
        {
            ShowPage(currentPage);

            // PAUSAR JUEGO Y MOSTRAR MOUSE
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
        pagina1Canvas.SetActive(false);
        pagina2Canvas.SetActive(false);

        // REANUDAR JUEGO Y ESCONDER MOUSE
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        }
    }


    public void ShowNextPage()
    {
        currentPage = 2;
        ShowPage(currentPage);
    }

    public void ShowPreviousPage()
    {
        currentPage = 1;
        ShowPage(currentPage);
    }

    void ShowPage(int page)
    {
        pagina1Canvas.SetActive(page == 1);
        pagina2Canvas.SetActive(page == 2);
    }
}
