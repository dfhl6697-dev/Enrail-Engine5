using UnityEngine;

// اطلاعات سکوی نفتی: پایه‌ی آب و یافتن سطح بالایی برای بالا رفتن
public class OilRigInfo : MonoBehaviour
{
    public float BaseY;
    public float DeckOffset = 25f;

    public bool IsOnDeck(Vector3 position) => position.y > BaseY + DeckOffset;

    // بالاترین نقطه‌ی برخورد روی سکو را با چند پرتو از بالا پیدا می‌کند
    public bool TryFindDeck(out Vector3 deckPoint)
    {
        deckPoint = Vector3.zero;
        float bestY = float.MinValue;
        bool found = false;
        Vector3 c = transform.position;
        Vector2[] offsets =
        {
            Vector2.zero, new Vector2(8, 0), new Vector2(-8, 0), new Vector2(0, 8), new Vector2(0, -8),
            new Vector2(12, 12), new Vector2(-12, 12), new Vector2(12, -12), new Vector2(-12, -12)
        };
        foreach (Vector2 o in offsets)
        {
            Vector3 from = new Vector3(c.x + o.x, c.y + 30f, c.z + o.y);
            if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, 80f))
            {
                if (hit.collider.transform.IsChildOf(transform) && hit.point.y > bestY)
                {
                    bestY = hit.point.y;
                    deckPoint = hit.point;
                    found = true;
                }
            }
        }
        return found && bestY > BaseY + DeckOffset;
    }
}
