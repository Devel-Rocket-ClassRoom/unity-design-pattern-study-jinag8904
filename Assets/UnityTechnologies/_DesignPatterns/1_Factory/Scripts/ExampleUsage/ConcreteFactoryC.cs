using DesignPatterns.Factory;
using UnityEngine;

public class ConcreteFactoryC : Factory
{
    [SerializeField]
    private ProductC m_ProductPrefab;

    public override IProduct GetProduct(Vector3 position)
    {
        GameObject instance = Instantiate(m_ProductPrefab.gameObject, position, Quaternion.identity);
        ProductC newProduct = instance.GetComponent<ProductC>();

        newProduct.Initialize();

        return newProduct;
    }
}