using System;
using System.Text;
using Core.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Core.GamePhase
{
    // Provisional merchandise-stall UI. Purchases are always validated by ShopLogic.
    public sealed class ShopVisual
    {
        private static readonly Color Ink = new(.055f, .075f, .085f);
        private static readonly Color Panel = new(.12f, .17f, .18f);
        private static readonly Color Mint = new(.35f, .92f, .71f);
        private static readonly Color Cream = new(1f, .91f, .72f);
        private static readonly Color Gold = new(1f, .72f, .25f);
        private static readonly Color Muted = new(.67f, .74f, .73f);
        private static readonly Color Purple = new(.78f, .65f, 1f);
        private static readonly ShopUpgradeKind[] Kinds =
        {
            ShopUpgradeKind.Heal, ShopUpgradeKind.BaseDamage,
            ShopUpgradeKind.DamageMultiplier, ShopUpgradeKind.Armor
        };

        private readonly ShopPhaseRuntime runtime;
        private readonly Font font;
        private readonly RectTransform root;
        private readonly OfferCard[] upgradeCards = new OfferCard[4];
        private readonly OfferCard[] passiveCards = new OfferCard[3];
        private readonly Text wallet, stats, owned, feedback, rerollLabel;
        private readonly Button reroll;

        private sealed class OfferCard
        {
            public Button Button;
            public Text Name, Detail, Price, Tag;
            public Image Accent, Icon;
            public RectTransform Rect;
            public PassiveData LastPassive;
            public bool LastSold;
            public int LastPurchaseCount = -1;
            public float RevealStart = -1f;
        }

        public ShopVisual(RectTransform parent, Font font, ShopPhaseRuntime runtime)
        {
            this.runtime = runtime;
            this.font = font;
            root = Rect(parent, "Pit Stop Shop", 0, 0, 1, 1);
            Image(root, Ink);
            var heading = Label(root, "Heading", "PIT STOP", .055f, .925f, .69f, .985f, 45, TextAnchor.MiddleLeft);
            heading.color = Mint;
            wallet = Label(root, "Wallet", "", .69f, .925f, .95f, .985f, 36, TextAnchor.MiddleRight);
            wallet.color = Gold;

            var statPanel = Rect(root, "Stats", .045f, .84f, .955f, .92f);
            Image(statPanel, Panel);
            stats = Label(statPanel, "Player stats", "", .035f, .02f, .965f, .98f, 27, TextAnchor.MiddleLeft);

            var upgradeHeading = Label(root, "Upgrades", "PERMANENT UPGRADES", .055f, .795f, .95f, .837f, 25, TextAnchor.MiddleLeft);
            upgradeHeading.color = Cream;
            for (int i = 0; i < upgradeCards.Length; i++)
            {
                int index = i;
                int col = i % 2, row = i / 2;
                float x = .045f + col * .465f, y = .665f - row * .125f;
                upgradeCards[i] = Card(root, "Upgrade " + Kinds[i], x, y, x + .445f, y + .117f,
                    () => runtime.BuyUpgrade(Kinds[index]), false);
            }

            var passiveHeading = Label(root, "Passives", "MERCH TABLE / PASSIVES", .055f, .485f, .95f, .53f, 25, TextAnchor.MiddleLeft);
            passiveHeading.color = Cream;
            for (int i = 0; i < passiveCards.Length; i++)
            {
                int index = i;
                float x = .045f + i * .31f;
                passiveCards[i] = Card(root, "Passive " + (i + 1), x, .265f, x + .29f, .48f,
                    () => runtime.BuyPassive(index), true);
            }

            owned = Label(root, "Equipped passives", "", .055f, .182f, .945f, .26f, 22, TextAnchor.MiddleLeft);
            owned.color = Muted;
            feedback = Label(root, "Feedback", "", .055f, .137f, .945f, .181f, 24, TextAnchor.MiddleCenter);
            feedback.color = Gold;

            reroll = ActionButton(root, "Reroll", .045f, .04f, .425f, .13f, Panel, runtime.Reroll, out rerollLabel);
            var next = ActionButton(root, "Continue", .445f, .04f, .955f, .13f, Mint, runtime.Continue, out var nextLabel);
            nextLabel.text = "NEXT ARTIST  >";
            nextLabel.color = Ink;
            next.interactable = true;
            Hide();
        }

        public void Show()
        {
            root.gameObject.SetActive(true);
            Refresh();
            for (int i = 0; i < upgradeCards.Length; i++) Pulse(upgradeCards[i], i * .025f);
            for (int i = 0; i < passiveCards.Length; i++) Pulse(passiveCards[i], .08f + i * .055f);
        }

        // Short unscaled-time reveal/confirmation motion; no per-frame allocations.
        public void Tick()
        {
            if (!root.gameObject.activeSelf) return;
            foreach (var card in upgradeCards) Animate(card);
            foreach (var card in passiveCards) Animate(card);
        }

        private static void Pulse(OfferCard card, float delay = 0f)
        {
            card.RevealStart = Time.unscaledTime + delay;
            card.Rect.localScale = Vector3.one * .94f;
        }

        private static void Animate(OfferCard card)
        {
            if (card.RevealStart < 0f) return;
            float t = Mathf.Clamp01((Time.unscaledTime - card.RevealStart) / .22f);
            float scale = Mathf.Lerp(.94f, 1f, 1f - (1f - t) * (1f - t)) +
                          Mathf.Sin(t * Mathf.PI) * .035f;
            card.Rect.localScale = Vector3.one * scale;
            if (t >= 1f)
            {
                card.Rect.localScale = Vector3.one;
                card.RevealStart = -1f;
            }
        }

        public void Hide() => root.gameObject.SetActive(false);

        public void Refresh()
        {
            if (runtime.Shop == null || runtime.Logic == null) return;
            var shop = runtime.Shop;
            var player = shop.Player;
            var logic = runtime.Logic;
            wallet.text = $"$ {player.Money}";
            stats.text = $"HP {player.Health}/{player.MaxHealth}    |    ARMOR {player.Armor}/{player.MaxArmor}\n" +
                         $"DAMAGE {player.BaseDamage}    |    POWER x{player.DamageMultiplierPercent / 100f:0.##}";
            for (int i = 0; i < Kinds.Length; i++)
            {
                var kind = Kinds[i];
                var card = upgradeCards[i];
                var upgrade = logic.GetUpgrade(kind);
                card.Name.text = kind switch
                {
                    ShopUpgradeKind.Heal => "PATCH UP",
                    ShopUpgradeKind.BaseDamage => "HEAVY HANDS",
                    ShopUpgradeKind.DamageMultiplier => "AMP IT UP",
                    _ => "PIT ARMOR"
                };
                card.Detail.text = upgrade == null ? "Unavailable" : kind switch
                {
                    ShopUpgradeKind.Heal => $"+{Math.Min(upgrade.Amount, player.MaxHealth - player.Health)} HP",
                    ShopUpgradeKind.BaseDamage => $"+{upgrade.Amount} base damage",
                    ShopUpgradeKind.DamageMultiplier => $"+{upgrade.Amount}% damage",
                    _ => $"+{upgrade.Amount} max armor"
                };
                card.Accent.color = kind == ShopUpgradeKind.Heal ? Mint : Cream;
                card.Price.text = upgrade == null ? "-" : kind == ShopUpgradeKind.Heal && player.Health == player.MaxHealth
                    ? "FULL HP" : $"$ {logic.PriceFor(upgrade)}";
                card.Button.interactable = logic.CanBuyUpgrade(kind);
                int count = shop.PurchasesOf(kind);
                if (card.LastPurchaseCount != count)
                {
                    card.LastPurchaseCount = count;
                    Pulse(card);
                }
            }

            for (int i = 0; i < passiveCards.Length; i++)
            {
                var card = passiveCards[i];
                var passive = i < shop.Offers.Count ? shop.Offers[i] : null;
                bool sold = passive != null && player.HasPassive(passive);
                if (card.LastPassive != passive || card.LastSold != sold)
                {
                    card.LastPassive = passive;
                    card.LastSold = sold;
                    Pulse(card, i * .04f);
                }
                if (passive == null)
                {
                    card.Name.text = "EMPTY";
                    card.Detail.text = "No offer";
                    card.Price.text = "-";
                    card.Tag.text = "";
                    card.Icon.enabled = false;
                    card.Accent.color = Muted;
                    card.Button.interactable = false;
                    continue;
                }

                card.Name.text = passive.DisplayName;
                card.Detail.text = passive.EffectDescription;
                card.Price.text = sold ? "EQUIPPED" : $"$ {Mathf.Max(0, passive.Price)}";
                card.Tag.text = passive.Rarity.ToString().ToUpperInvariant();
                Color rarity = passive.Rarity switch
                {
                    PassiveRarity.Common => Mint,
                    PassiveRarity.Uncommon => Purple,
                    _ => Gold
                };
                card.Accent.color = rarity;
                card.Tag.color = rarity;
                card.Icon.sprite = passive.Icon;
                card.Icon.enabled = passive.Icon != null;
                card.Button.interactable = logic.CanBuyPassive(passive);
            }

            var inventory = new StringBuilder("EQUIPPED: ");
            if (player.OwnedPassives.Count == 0) inventory.Append("none");
            for (int i = 0; i < player.OwnedPassives.Count; i++)
            {
                if (i > 0) inventory.Append(" / ");
                inventory.Append(player.OwnedPassives[i].DisplayName);
            }
            owned.text = inventory.ToString();
            rerollLabel.text = $"REROLL  $ {logic.RerollPrice}";
            reroll.interactable = logic.CanReroll();
            feedback.text = runtime.Feedback;
        }

        private OfferCard Card(RectTransform parent, string name, float x0, float y0, float x1, float y1,
            Action buy, bool passive)
        {
            var rect = Rect(parent, name, x0, y0, x1, y1);
            var background = Image(rect, Panel);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.highlightedColor = new Color(.88f, .98f, .95f);
            colors.pressedColor = new Color(.65f, .78f, .7f);
            colors.disabledColor = new Color(.58f, .62f, .62f);
            button.colors = colors;
            button.onClick.AddListener(() => buy());
            var accent = Image(Rect(rect, "Stripe", 0, .955f, 1, 1), Cream);
            var card = new OfferCard { Button = button, Accent = accent, Rect = rect };
            if (passive)
            {
                card.Tag = Label(rect, "Rarity", "", .06f, .83f, .94f, .95f, 18, TextAnchor.MiddleCenter);
                card.Icon = Image(Rect(rect, "Icon", .37f, .66f, .63f, .83f), Color.white);
                card.Icon.preserveAspect = true;
                card.Icon.enabled = false;
                card.Name = Label(rect, "Name", "", .045f, .48f, .955f, .66f, 24, TextAnchor.MiddleCenter);
                card.Detail = Label(rect, "Effect", "", .055f, .21f, .945f, .48f, 22, TextAnchor.MiddleCenter);
                card.Price = Label(rect, "Price", "", .055f, .025f, .945f, .21f, 24, TextAnchor.MiddleCenter);
            }
            else
            {
                card.Name = Label(rect, "Name", "", .05f, .56f, .95f, .95f, 25, TextAnchor.MiddleLeft);
                card.Detail = Label(rect, "Effect", "", .05f, .29f, .95f, .56f, 23, TextAnchor.MiddleLeft);
                card.Price = Label(rect, "Price", "", .05f, .025f, .95f, .29f, 23, TextAnchor.MiddleRight);
            }
            card.Name.color = Cream;
            card.Detail.color = Color.white;
            card.Price.color = Gold;
            return card;
        }

        private Button ActionButton(RectTransform parent, string name, float x0, float y0, float x1, float y1,
            Color fill, Action action, out Text label)
        {
            var rect = Rect(parent, name, x0, y0, x1, y1);
            var background = Image(rect, fill);
            background.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            button.onClick.AddListener(() => action());
            label = Label(rect, "Label", "", .03f, .02f, .97f, .98f, 28, TextAnchor.MiddleCenter);
            return button;
        }

        private static RectTransform Rect(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(x0, y0);
            rect.anchorMax = new Vector2(x1, y1);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static Image Image(RectTransform rect, Color color)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private Text Label(RectTransform parent, string name, string content, float x0, float y0, float x1,
            float y1, int size, TextAnchor alignment)
        {
            var text = Rect(parent, name, x0, y0, x1, y1).gameObject.AddComponent<Text>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.fontStyle = FontStyle.Bold;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = size;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }
    }
}
