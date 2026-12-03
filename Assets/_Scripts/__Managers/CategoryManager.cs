
using UnityEngine;

public class CategoryManager : MonoBehaviour
{
    [Header("Painéis das categorias")]
    public GameObject panelCorpo;
    public GameObject panelCalca;
    public GameObject panelTenis;

    [Header("Interface do Guarda-roupa")]
    [SerializeField] private WardrobeUIManager wardrobeUIManager;

    private void Start()
    {
        ShowCamisa();
    }

    public void ShowCamisa()
    {
        HideAll();
        panelCorpo.SetActive(true);

        if (wardrobeUIManager != null)
            wardrobeUIManager.SelectCategory(ClothingType.Camiseta);
    }

    public void ShowCalca()
    {
        HideAll();
        panelCalca.SetActive(true);

        if (wardrobeUIManager != null)
            wardrobeUIManager.SelectCategory(ClothingType.Calca);
    }

    public void ShowTenis()
    {
        HideAll();
        panelTenis.SetActive(true);

        if(wardrobeUIManager != null)
            wardrobeUIManager.SelectCategory(ClothingType.Tenis);
    }

    private void HideAll()
    {
        panelCorpo.SetActive(false);
        panelCalca.SetActive(false);
        panelTenis.SetActive(false);
    }
}