using System;
using Core.Data;
using Core.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Core.Music
{
    [RequireComponent(typeof(RectTransform))]
    public class NoteVisual : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Image centerCircle;
        [SerializeField] private Image approachCircle;
        [SerializeField] private Text typeLabel;
        [SerializeField, Min(1f)] private float startScale = 2.5f;

        private static Sprite diskSprite;
        private static Sprite ringSprite;
        private Action<NoteVisual> onTap;

        public int GroupId { get; private set; }
        public TypeOfEnum.NoteType Type { get; private set; }

        public void Configure(int groupId, NoteData note, RectTransform area, Action<NoteVisual> tap)
        {
            EnsureVisual();
            GroupId = groupId;
            Type = note.Type;
            onTap = tap;

            var rect = (RectTransform)transform;
            var position = note.Position;
            rect.anchorMin = position;
            rect.anchorMax = position;
            rect.pivot = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            float size = Mathf.Clamp(Mathf.Min(area.rect.width, area.rect.height) * .17f, 48f, 96f);
            rect.sizeDelta = new Vector2(size, size);

            bool attack = Type == TypeOfEnum.NoteType.Attack;
            var color = attack ? new Color(.93f, .15f, .23f) : new Color(.14f, .47f, 1f);
            centerCircle.color = color;
            approachCircle.color = new Color(color.r, color.g, color.b, .9f);
            typeLabel.text = attack ? "HIT" : "BLOCK";
            SetProgress(0f);
        }

        public void SetProgress(float progress)
        {
            if (approachCircle == null)
                return;

            float scale = Mathf.Lerp(startScale, 1f, Mathf.Clamp01(progress));
            approachCircle.rectTransform.localScale = Vector3.one * scale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                onTap?.Invoke(this);
        }

        public void ResetNote()
        {
            onTap = null;
        }

        private void EnsureVisual()
        {
            if (diskSprite == null) diskSprite = MakeSprite(false);
            if (ringSprite == null) ringSprite = MakeSprite(true);

            if (approachCircle == null)
                approachCircle = CreateImage("ApproachCircle");
            if (centerCircle == null)
                centerCircle = CreateImage("CenterCircle");

            if (approachCircle.sprite == null) approachCircle.sprite = ringSprite;
            approachCircle.raycastTarget = false;
            approachCircle.transform.SetAsFirstSibling();

            if (centerCircle.sprite == null) centerCircle.sprite = diskSprite;
            centerCircle.raycastTarget = true;
            centerCircle.alphaHitTestMinimumThreshold = centerCircle.sprite == diskSprite ? .1f : 0f;
            centerCircle.transform.SetAsLastSibling();

            if (typeLabel == null)
            {
                var go = new GameObject("Type", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
                go.transform.SetParent(transform, false);
                var rect = (RectTransform)go.transform;
                Stretch(rect);
                typeLabel = go.GetComponent<Text>();
                typeLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                typeLabel.alignment = TextAnchor.MiddleCenter;
                typeLabel.fontStyle = FontStyle.Bold;
                typeLabel.resizeTextForBestFit = true;
                typeLabel.resizeTextMinSize = 10;
                typeLabel.resizeTextMaxSize = 22;
                typeLabel.color = Color.white;
                typeLabel.raycastTarget = false;
            }
            typeLabel.transform.SetAsLastSibling();
        }

        private Image CreateImage(string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(transform, false);
            Stretch((RectTransform)go.transform);
            return go.GetComponent<Image>();
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // Two small procedural UI masks; no sprite assets needed for the prototype.
        private static Sprite MakeSprite(bool ring)
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.name = ring ? "Note Ring" : "Note Disc";
            texture.hideFlags = HideFlags.DontSave;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + .5f - size * .5f) / (size * .5f);
                float dy = (y + .5f - size * .5f) / (size * .5f);
                float radius = Mathf.Sqrt(dx * dx + dy * dy);
                float outer = Mathf.Clamp01((.98f - radius) * 70f);
                float inner = ring ? Mathf.Clamp01((radius - .88f) * 70f) : 1f;
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * outer * inner));
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f));
            sprite.hideFlags = HideFlags.DontSave;
            return sprite;
        }
    }
}
