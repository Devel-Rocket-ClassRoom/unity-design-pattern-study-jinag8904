using DesignPatterns.Factory;
using UnityEngine;

public class ProductC : MonoBehaviour, IProduct
{
    [SerializeField]
    private string m_ProductName = "ProductC";

    public string ProductName
    {
        get => m_ProductName;
        set => m_ProductName = value;
    }

    public void Initialize()
    {
        gameObject.name = m_ProductName;

        Renderer renderer = GetComponent<Renderer>();
        renderer.material.color = Random.ColorHSV();
    }
}