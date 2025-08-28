using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventario : MonoBehaviour
{
    [System.Serializable]
    public class Item
    {
        public string itemName;
        public Sprite icon;

        public void Use()
        {
            Debug.Log("Usando objeto: " + itemName);
            // Aquí podés meter lógica como: abrir puertas, activar trampas, etc.
        }
    }

    [Header("Inventario predefinido (máx 8)")]
    public List<Item> items = new List<Item>(8);

    [Header("UI")]
    public List<Image> slotImages; // 4 imágenes
    public List<Button> useButtons; // 4 botones
    public Button nextPageButton;
    public Button previousPageButton;

    private int currentPage = 0;

    void Start()
    {
        // Configurar botones
        nextPageButton.onClick.AddListener(NextPage);
        previousPageButton.onClick.AddListener(PreviousPage);

        for (int i = 0; i < useButtons.Count; i++)
        {
            int index = i; // Evitar closure bug
            useButtons[i].onClick.AddListener(() => UseItem(index));
        }

        RefreshUI();
    }

    public void UseItem(int localIndex)
    {
        int globalIndex = currentPage * 4 + localIndex;

        if (globalIndex < items.Count)
        {
            items[globalIndex].Use();
        }
    }

    void NextPage()
    {
        currentPage = (currentPage + 1) % 2;
        RefreshUI();
    }

    void PreviousPage()
    {
        currentPage = (currentPage - 1 + 2) % 2;
        RefreshUI();
    }

    void RefreshUI()
    {
        for (int i = 0; i < 4; i++)
        {
            int globalIndex = currentPage * 4 + i;

            if (globalIndex < items.Count)
            {
                slotImages[i].sprite = items[globalIndex].icon;
                slotImages[i].color = Color.white;
                useButtons[i].interactable = true;
            }
            else
            {
                slotImages[i].sprite = null;
                slotImages[i].color = new Color(1, 1, 1, 0); // Oculta la imagen
                useButtons[i].interactable = false;
            }
        }
    }
}