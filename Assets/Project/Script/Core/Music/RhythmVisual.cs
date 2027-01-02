using System;
using System.Text;
using Core.Data;
using Core.GamePhase;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Core.Music
{
    // Temporary, separate from gameplay logic; replace with the final art/UI later.
    public class RhythmVisual : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private FestivalRuntime festivalRuntime;
        [SerializeField] private ShopPhaseRuntime shopRuntime;
        [SerializeField] private GameObject debugCanvas;

        private GameObject overlay;
        private ShopVisual shopVisual;
        private RectTransform safeArea;
        private RectTransform combatPanel;
        private RectTransform outcomePanel;
        private RectTransform intermissionPanel;
        private Text intermissionTitle, intermissionBody, intermissionButtonLabel;
        private Action continueAction;
        private RectTransform notesRoot;
        private RectTransform healthFill;
        private RectTransform enemyFill;
        private RectTransform progressFill;
        private Text title;
        private Text playerText;
        private Text enemyText;
        private Text comboText;
        private Text moneyText;
        private Text feedbackText;
        private Text outcomeText;
        private Image enemyImage;
        private Font font;
        private int lastHealth = -1, lastArmor = -1, lastEnemy = -1, lastEnemyHealth = -1;
        private int lastCombo = -1, lastMoney = -1;
        private string lastFeedback;
        private Rect previousSafeArea;
        private int previousWidth, previousHeight;

        public RectTransform NotesRoot => notesRoot;

        private static readonly Color Ink = new(.055f, .059f, .082f);
        private static readonly Color Panel = new(.115f, .125f, .17f);
        private static readonly Color Red = new(.95f, .21f, .28f);
        private static readonly Color Blue = new(.22f, .54f, 1f);
        private static readonly Color Gold = new(1f, .78f, .31f);

        private void OnEnable()
        {
            if (gameManager != null)
                gameManager.RunFinished += ShowOutcome;
            if (festivalRuntime != null) festivalRuntime.OnFestivalBegin += ShowFestival;
            if (shopRuntime != null)
            {
                shopRuntime.OnShopBegin += ShowShop;
                shopRuntime.OnShopChanged += RefreshShop;
                shopRuntime.OnShopEnd += HideShop;
            }
        }

        private void OnDisable()
        {
            if (gameManager != null)
                gameManager.RunFinished -= ShowOutcome;
            if (festivalRuntime != null) festivalRuntime.OnFestivalBegin -= ShowFestival;
            if (shopRuntime != null)
            {
                shopRuntime.OnShopBegin -= ShowShop;
                shopRuntime.OnShopChanged -= RefreshShop;
                shopRuntime.OnShopEnd -= HideShop;
            }
        }

        private void Update()
        {
            if (overlay != null && overlay.activeSelf)
            {
                ApplySafeArea();
                shopVisual?.Tick();
            }
        }

        public void ShowCombat(CombatPhase phase)
        {
            EnsureBuilt();
            overlay.SetActive(true);
            outcomePanel.gameObject.SetActive(false);
            intermissionPanel.gameObject.SetActive(false);
            combatPanel.gameObject.SetActive(true);
            shopVisual?.Hide();
            ApplySafeArea();

            lastHealth = lastArmor = lastEnemy = lastEnemyHealth = lastCombo = lastMoney = -1;
            lastFeedback = null;
            title.text = $"{phase.Combat.Artist.Name}\n{phase.Combat.Music.MusicName}";
            feedbackText.text = "GET READY";
            Canvas.ForceUpdateCanvases();
        }

        public void HideCombat()
        {
            if (overlay != null)
                overlay.SetActive(false);
        }

        public void Refresh(CombatPhaseRuntime runtime, double songTime, double duration)
        {
            if (overlay == null || !overlay.activeSelf || runtime.Combat == null || runtime.Player == null)
                return;

            ApplySafeArea();
            var combat = runtime.Combat;
            var player = runtime.Player;
            var enemy = combat.CurrentEnemy;
            int enemyHealth = enemy == null ? 0 : enemy.Health;

            if (lastHealth != player.Health || lastArmor != player.Armor)
            {
                lastHealth = player.Health;
                lastArmor = player.Armor;
                playerText.text = $"HP {player.Health}/{player.MaxHealth}    |    ARMOR {player.Armor}/{player.MaxArmor}";
                SetFill(healthFill, (float)player.Health / player.MaxHealth);
            }

            if (lastEnemy != combat.EnemyIndex || lastEnemyHealth != enemyHealth)
            {
                lastEnemy = combat.EnemyIndex;
                lastEnemyHealth = enemyHealth;
                enemyText.text = enemy == null
                    ? "ALL ENEMIES KO - BONUS!"
                    : $"{enemy.Data.Name}   {combat.EnemyIndex + 1}/{combat.Ennemies.Count}   HP {enemy.Health}/{enemy.MaxHealth}";
                SetFill(enemyFill, enemy == null ? 0f : (float)enemy.Health / enemy.MaxHealth);
                enemyText.color = enemy == null ? Gold : Color.white;
                ShowEnemySprite(enemy);
            }

            if (lastCombo != combat.Combo)
            {
                lastCombo = combat.Combo;
                comboText.text = $"x{Mathf.Max(1, combat.Combo)}";
            }

            if (lastMoney != player.Money)
            {
                lastMoney = player.Money;
                moneyText.text = $"$ {player.Money}";
            }

            if (lastFeedback != runtime.Feedback)
            {
                lastFeedback = runtime.Feedback;
                feedbackText.text = runtime.Feedback;
                feedbackText.color = runtime.Feedback == "MISS" ? Red : Gold;
            }

            SetFill(progressFill, duration > 0 ? (float)(songTime / duration) : 0f);
        }

        private void ShowEnemySprite(EnnemyRuntime enemy)
        {
            Sprite sprite = null;
            if (enemy != null && enemy.Data != null && enemy.Data.EnnemyVisuel != null)
            {
                var renderer = enemy.Data.EnnemyVisuel.GetComponentInChildren<SpriteRenderer>(true);
                if (renderer != null)
                    sprite = renderer.sprite;

                if (sprite == null)
                {
                    var image = enemy.Data.EnnemyVisuel.GetComponentInChildren<Image>(true);
                    if (image != null) sprite = image.sprite;
                }
            }

            enemyImage.sprite = sprite;
            enemyImage.enabled = sprite != null;
        }

        private void ShowFestival(FestivalData festival)
        {
            var lineup = new StringBuilder();
            if (festivalRuntime != null)
            {
                for (int i = 0; i < festivalRuntime.SelectedArtists.Count; i++)
                {
                    if (i > 0) lineup.Append("\n\n");
                    lineup.Append(i + 1).Append(". ").Append(festivalRuntime.SelectedArtists[i].Name)
                        .Append("\n").Append(festivalRuntime.SelectedMusics[i].MusicName);
                }
            }

            ShowIntermission(festival.NameOfFestival, lineup.ToString(), "ENTER THE PIT", festivalRuntime.Continue);
        }

        private void ShowShop()
        {
            EnsureBuilt();
            overlay.SetActive(true);
            combatPanel.gameObject.SetActive(false);
            outcomePanel.gameObject.SetActive(false);
            intermissionPanel.gameObject.SetActive(false);
            ApplySafeArea();
            shopVisual?.Show();
        }

        private void RefreshShop() => shopVisual?.Refresh();
        private void HideShop() => shopVisual?.Hide();

        private void ShowIntermission(string heading, string body, string label, Action action)
        {
            EnsureBuilt();
            overlay.SetActive(true);
            combatPanel.gameObject.SetActive(false);
            outcomePanel.gameObject.SetActive(false);
            intermissionPanel.gameObject.SetActive(true);
            shopVisual?.Hide();
            ApplySafeArea();
            intermissionTitle.text = heading;
            intermissionBody.text = body;
            intermissionButtonLabel.text = label;
            continueAction = action;
        }

        private void ShowOutcome(bool won)
        {
            EnsureBuilt();
            overlay.SetActive(true);
            combatPanel.gameObject.SetActive(false);
            intermissionPanel.gameObject.SetActive(false);
            outcomePanel.gameObject.SetActive(true);
            shopVisual?.Hide();
            ApplySafeArea();
            outcomeText.text = won ? "FESTIVALS CLEARED" : "GAME OVER";
            outcomeText.color = won ? Gold : Red;
        }

        private void ApplySafeArea()
        {
            if (safeArea == null || Screen.width <= 0 || Screen.height <= 0)
                return;

            Rect area = Screen.safeArea;
            if (previousWidth == Screen.width && previousHeight == Screen.height && previousSafeArea == area)
                return;

            safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            previousWidth = Screen.width;
            previousHeight = Screen.height;
            previousSafeArea = area;
        }

        private void EnsureBuilt()
        {
            if (overlay != null)
                return;

            if (debugCanvas != null)
                debugCanvas.SetActive(false);

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            overlay = new GameObject("MoshPit Combat UI", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasRenderer), typeof(Image));
            overlay.transform.SetParent(transform, false);

            var canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = overlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.matchWidthOrHeight = .5f;

            var background = overlay.GetComponent<Image>();
            background.color = Ink;
            background.raycastTarget = true;

            safeArea = MakeRect((RectTransform)overlay.transform, "Safe Area", 0, 0, 1, 1);
            combatPanel = MakeRect(safeArea, "Combat", 0, 0, 1, 1);
            outcomePanel = MakeRect(safeArea, "Outcome", 0, 0, 1, 1);
            intermissionPanel = MakeRect(safeArea, "Intermission", 0, 0, 1, 1);

            title = MakeText(combatPanel, "Track", "", .06f, .89f, .94f, .98f, 34, TextAnchor.MiddleCenter);
            playerText = MakeText(combatPanel, "Player", "", .06f, .84f, .94f, .89f, 24, TextAnchor.MiddleLeft);
            healthFill = MakeBar(combatPanel, "Health", .06f, .825f, .94f, .842f, Blue);

            enemyImage = MakeImage(combatPanel, "Enemy Portrait", .39f, .72f, .61f, .82f, Color.white);
            enemyImage.preserveAspect = true;
            enemyImage.enabled = false;
            enemyText = MakeText(combatPanel, "Enemy", "", .06f, .665f, .94f, .72f, 26, TextAnchor.MiddleCenter);
            enemyFill = MakeBar(combatPanel, "Enemy HP", .16f, .655f, .84f, .667f, Red);

            var arena = MakeImage(combatPanel, "Arena", .04f, .13f, .96f, .645f, Panel);
            notesRoot = MakeRect(arena.rectTransform, "Notes", .14f, .14f, .86f, .86f);
            // Give edge notes room for their center and approach ring.

            feedbackText = MakeText(combatPanel, "Feedback", "", .04f, .077f, .96f, .13f, 32, TextAnchor.MiddleCenter);
            feedbackText.color = Gold;
            comboText = MakeText(combatPanel, "Combo", "", .06f, .028f, .40f, .077f, 28, TextAnchor.MiddleLeft);
            comboText.color = Gold;
            moneyText = MakeText(combatPanel, "Money", "", .60f, .028f, .94f, .077f, 28, TextAnchor.MiddleRight);
            moneyText.color = Gold;
            progressFill = MakeBar(combatPanel, "Song Progress", .06f, .012f, .94f, .025f, Gold);

            intermissionTitle = MakeText(intermissionPanel, "Title", "", .07f, .77f, .93f, .94f, 46, TextAnchor.MiddleCenter);
            intermissionTitle.color = Gold;
            intermissionBody = MakeText(intermissionPanel, "Lineup", "", .10f, .30f, .90f, .76f, 30, TextAnchor.MiddleCenter);
            var continueImage = MakeImage(intermissionPanel, "Continue", .12f, .15f, .88f, .25f, Panel);
            continueImage.raycastTarget = true;
            var continueButton = continueImage.gameObject.AddComponent<Button>();
            continueButton.targetGraphic = continueImage;
            continueButton.onClick.AddListener(() =>
            {
                var action = continueAction;
                continueAction = null;
                if (action == null) return;
                overlay.SetActive(false);
                action();
            });
            intermissionButtonLabel = MakeText(continueImage.rectTransform, "Label", "", 0, 0, 1, 1, 32, TextAnchor.MiddleCenter);
            intermissionPanel.gameObject.SetActive(false);

            outcomeText = MakeText(outcomePanel, "Result", "", .07f, .52f, .93f, .72f, 52, TextAnchor.MiddleCenter);
            var replay = MakeImage(outcomePanel, "Replay", .18f, .36f, .82f, .46f, Panel);
            replay.raycastTarget = true;
            var button = replay.gameObject.AddComponent<Button>();
            button.targetGraphic = replay;
            button.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
            MakeText(replay.rectTransform, "Label", "RESTART RUN", 0, 0, 1, 1, 32, TextAnchor.MiddleCenter);
            outcomePanel.gameObject.SetActive(false);
            if (shopRuntime != null) shopVisual = new ShopVisual(safeArea, font, shopRuntime);
            overlay.SetActive(false);
        }

        private static RectTransform MakeRect(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(x0, y0);
            rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Image MakeImage(RectTransform parent, string name, float x0, float y0, float x1, float y1, Color color)
        {
            var rect = MakeRect(parent, name, x0, y0, x1, y1);
            rect.gameObject.AddComponent<CanvasRenderer>();
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text MakeText(RectTransform parent, string name, string content, float x0, float y0,
            float x1, float y1, int size, TextAnchor alignment)
        {
            var rect = MakeRect(parent, name, x0, y0, x1, y1);
            rect.gameObject.AddComponent<CanvasRenderer>();
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 10;
            text.resizeTextMaxSize = size;
            text.color = Color.white;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform MakeBar(RectTransform parent, string name, float x0, float y0, float x1, float y1, Color color)
        {
            var back = MakeImage(parent, name, x0, y0, x1, y1, Panel);
            return MakeImage(back.rectTransform, "Fill", 0, 0, 1, 1, color).rectTransform;
        }

        private static void SetFill(RectTransform rect, float progress)
        {
            rect.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
