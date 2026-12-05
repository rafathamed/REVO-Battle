using UnityEngine;
namespace RevoBattle.Player
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rect; private Rect last;
        private void Awake() { rect = GetComponent<RectTransform>(); Apply(); }
        private void Update() { if (last != Screen.safeArea) Apply(); }
        private void Apply()
        {
            last = Screen.safeArea; Vector2 min = last.position; Vector2 max = last.position + last.size;
            min.x /= Screen.width; min.y /= Screen.height; max.x /= Screen.width; max.y /= Screen.height;
            rect.anchorMin = min; rect.anchorMax = max;
        }
    }
}
