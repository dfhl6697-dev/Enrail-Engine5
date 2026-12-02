using UnityEngine;

// سلامتی، غذا و آب بازیکن. با گذشت زمان کم می‌شوند.
public class PlayerStats : MonoBehaviour
{
    public float Health = 100f;
    public float Food = 100f;
    public float Water = 100f;

    public float FoodPerSecond = 0.05f;
    public float WaterPerSecond = 0.08f;
    public float DamagePerSecondWhenStarving = 0.5f;

    void Update()
    {
        Food = Mathf.Max(0f, Food - FoodPerSecond * Time.deltaTime);
        Water = Mathf.Max(0f, Water - WaterPerSecond * Time.deltaTime);
        if (Food <= 0f || Water <= 0f)
        {
            Health = Mathf.Max(0f, Health - DamagePerSecondWhenStarving * Time.deltaTime);
        }
    }
}
