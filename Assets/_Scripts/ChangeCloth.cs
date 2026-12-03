using UnityEngine;

public class ChangeCloth : MonoBehaviour
{
    [Header("Partes da personagem")]
    public SpriteRenderer shirtRenderer;
    public SpriteRenderer pantsRenderer;
    public SpriteRenderer shoesRenderer;


    public void ChangeShirt(Sprite newShirt)
    {
        shirtRenderer.sprite = newShirt;

        GameManager.Instance.selectedBody = newShirt;
    }

    public void ChangePants(Sprite newPants)
    {
        pantsRenderer.sprite = newPants;

        GameManager.Instance.selectedPants = newPants;
    }

    public void ChangeShoes(Sprite newShoes)
    {
        shoesRenderer.sprite = newShoes;

        GameManager.Instance.selectedShoes = newShoes;
    }  
}