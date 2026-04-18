using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public static DeliveryManager Instance { get; private set; }

    [SerializeField] RecipeListSO recipeListSO;
    private List<RecipeSO> waitingRecipeSOList;
    private float spawnRecipeTimer;
    private float spawnRecipeTimerMax = 4f;
    private int spawnRecipe;
    private int spawnRecipeMax = 4;

    private void Awake()
    {
        waitingRecipeSOList = new List<RecipeSO>();
        Instance = this;

    }
    private void Update()
    {
        spawnRecipeTimer -= Time.deltaTime;
        if (spawnRecipeTimer <= 0)
        {
            spawnRecipeTimer = spawnRecipeTimerMax;
            spawnRecipe++;

            if (waitingRecipeSOList.Count < spawnRecipeMax )
            {
                RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[Random.Range(0, recipeListSO.recipeSOList.Count)];
                Debug.Log(waitingRecipeSO);
                waitingRecipeSOList.Add(waitingRecipeSO); 
            }
        } 
    }
    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i = 0; i < waitingRecipeSOList.Count; i++)
        {
            RecipeSO waitingRecipeSO = waitingRecipeSOList[i];
            if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
            {//先简单判断数量是否相同
                bool plateContentsMatchRecipe = true;
                foreach (KitchenObjectSO RecipekitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
                {
                    bool findIngredient = false;
                    foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
                    {
                        if (plateKitchenObjectSO == RecipekitchenObjectSO)
                        {
                            findIngredient = true;
                            break;
                        }
                    }
                    if (!findIngredient)
                    {
                        plateContentsMatchRecipe = false;
                        Debug.Log("未找到食物素材");
                    }
                }
                if (plateContentsMatchRecipe)
                {
                    waitingRecipeSOList.RemoveAt(i);
                    Debug.Log("出餐成功!");
                    return;
                }
            }
        }
        Debug.Log("出餐尚未成功");
    }
}
