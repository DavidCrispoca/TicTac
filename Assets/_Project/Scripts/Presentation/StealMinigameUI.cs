using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace ElServicio.Presentation
{
    public sealed class StealMinigameUI
    {
        private static readonly Color GoldColor = new Color(0.92f, 0.74f, 0.30f, 1f);
        private static readonly Color UrgentColor = new Color(0.90f, 0.28f, 0.25f, 1f);
        private static readonly Color DoneColor = new Color(0.22f, 0.66f, 0.42f, 1f);
        private static readonly Color PendingBg = new Color(0.14f, 0.17f, 0.23f, 1f);
        private static readonly Color PendingBorder = new Color(0.38f, 0.44f, 0.54f, 0.55f);

        private VisualElement _timerBarFill;
        private Label _timerLabel;
        private readonly List<VisualElement> _keyTiles = new List<VisualElement>();
        private readonly List<Label> _keyTileLabels = new List<Label>();
        private readonly List<VisualElement> _precisionPips = new List<VisualElement>();
        private Button _precisionButton;

        public VisualElement BuildKeySequenceCard(IReadOnlyList<Key> sequence)
        {
            ResetRefs();
            VisualElement card = BuildBaseCard("Secuencia", out VisualElement body);

            VisualElement tilesRow = new VisualElement();
            tilesRow.style.flexDirection = FlexDirection.Row;
            tilesRow.style.justifyContent = Justify.Center;
            tilesRow.style.alignItems = Align.Center;
            tilesRow.style.marginTop = 8f;
            tilesRow.style.marginBottom = 4f;

            for (int i = 0; i < sequence.Count; i++)
            {
                VisualElement tile = new VisualElement();
                tile.style.width = 44f;
                tile.style.height = 44f;
                tile.style.marginLeft = 4f;
                tile.style.marginRight = 4f;
                tile.style.alignItems = Align.Center;
                tile.style.justifyContent = Justify.Center;
                tile.style.borderTopLeftRadius = 7f;
                tile.style.borderTopRightRadius = 7f;
                tile.style.borderBottomLeftRadius = 7f;
                tile.style.borderBottomRightRadius = 7f;
                tile.style.borderTopWidth = 2f;
                tile.style.borderRightWidth = 2f;
                tile.style.borderBottomWidth = 3f;
                tile.style.borderLeftWidth = 2f;

                Label keyLabel = new Label(sequence[i].ToString());
                keyLabel.style.fontSize = 18;
                keyLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                tile.Add(keyLabel);

                tilesRow.Add(tile);
                _keyTiles.Add(tile);
                _keyTileLabels.Add(keyLabel);
            }

            body.Add(tilesRow);
            UpdateKeyProgress(0);
            return card;
        }

        public VisualElement BuildMousePrecisionCard(int requiredHits, Action onTargetClicked)
        {
            ResetRefs();
            VisualElement card = BuildBaseCard("Clic rápido", out VisualElement body);

            VisualElement pipsRow = new VisualElement();
            pipsRow.style.flexDirection = FlexDirection.Row;
            pipsRow.style.justifyContent = Justify.Center;
            pipsRow.style.alignItems = Align.Center;
            pipsRow.style.marginTop = 6f;
            pipsRow.style.marginBottom = 12f;

            for (int i = 0; i < requiredHits; i++)
            {
                VisualElement pip = new VisualElement();
                pip.style.width = 14f;
                pip.style.height = 14f;
                pip.style.marginLeft = 5f;
                pip.style.marginRight = 5f;
                pip.style.borderTopLeftRadius = 7f;
                pip.style.borderTopRightRadius = 7f;
                pip.style.borderBottomLeftRadius = 7f;
                pip.style.borderBottomRightRadius = 7f;
                pip.style.borderTopWidth = 1f;
                pip.style.borderRightWidth = 1f;
                pip.style.borderBottomWidth = 1f;
                pip.style.borderLeftWidth = 1f;
                pipsRow.Add(pip);
                _precisionPips.Add(pip);
            }

            body.Add(pipsRow);

            _precisionButton = new Button(onTargetClicked);
            _precisionButton.style.height = 46f;
            _precisionButton.style.fontSize = 16;
            _precisionButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            _precisionButton.style.backgroundColor = new Color(0.66f, 0.44f, 0.14f, 1f);
            _precisionButton.style.color = Color.white;
            _precisionButton.style.borderTopLeftRadius = 6f;
            _precisionButton.style.borderTopRightRadius = 6f;
            _precisionButton.style.borderBottomLeftRadius = 6f;
            _precisionButton.style.borderBottomRightRadius = 6f;
            _precisionButton.style.borderTopWidth = 1f;
            _precisionButton.style.borderRightWidth = 1f;
            _precisionButton.style.borderBottomWidth = 2f;
            _precisionButton.style.borderLeftWidth = 1f;
            _precisionButton.style.borderTopColor = GoldColor;
            _precisionButton.style.borderRightColor = GoldColor;
            _precisionButton.style.borderBottomColor = new Color(0.35f, 0.22f, 0.05f, 1f);
            _precisionButton.style.borderLeftColor = GoldColor;

            body.Add(_precisionButton);
            UpdatePrecisionProgress(0, requiredHits);
            return card;
        }

        public void UpdateTimer(float remaining, float total)
        {
            float safeTotal = Mathf.Max(0.1f, total);
            float ratio = Mathf.Clamp01(remaining / safeTotal);
            Color barColor = ratio < 0.35f ? UrgentColor : GoldColor;

            if (_timerBarFill != null)
            {
                _timerBarFill.style.width = Length.Percent(ratio * 100f);
                _timerBarFill.style.backgroundColor = barColor;
            }

            if (_timerLabel != null)
            {
                _timerLabel.text = $"{Mathf.Max(0f, remaining):0.0}s";
                _timerLabel.style.color = barColor;
            }
        }

        public void UpdateKeyProgress(int completedCount)
        {
            for (int i = 0; i < _keyTiles.Count; i++)
            {
                VisualElement tile = _keyTiles[i];
                Label lbl = _keyTileLabels[i];

                if (i < completedCount)
                {
                    tile.style.backgroundColor = DoneColor;
                    tile.style.borderTopColor = new Color(0.45f, 0.88f, 0.62f, 1f);
                    tile.style.borderRightColor = new Color(0.45f, 0.88f, 0.62f, 1f);
                    tile.style.borderBottomColor = new Color(0.11f, 0.38f, 0.22f, 1f);
                    tile.style.borderLeftColor = new Color(0.45f, 0.88f, 0.62f, 1f);
                    lbl.style.color = Color.white;
                }
                else if (i == completedCount)
                {
                    tile.style.backgroundColor = new Color(0.56f, 0.41f, 0.14f, 1f);
                    tile.style.borderTopColor = GoldColor;
                    tile.style.borderRightColor = GoldColor;
                    tile.style.borderBottomColor = new Color(0.32f, 0.22f, 0.06f, 1f);
                    tile.style.borderLeftColor = GoldColor;
                    lbl.style.color = new Color(0.99f, 0.96f, 0.88f, 1f);
                }
                else
                {
                    tile.style.backgroundColor = PendingBg;
                    tile.style.borderTopColor = PendingBorder;
                    tile.style.borderRightColor = PendingBorder;
                    tile.style.borderBottomColor = new Color(0.08f, 0.10f, 0.14f, 1f);
                    tile.style.borderLeftColor = PendingBorder;
                    lbl.style.color = new Color(0.68f, 0.73f, 0.82f, 1f);
                }
            }
        }

        public void UpdatePrecisionProgress(int done, int required)
        {
            for (int i = 0; i < _precisionPips.Count; i++)
            {
                VisualElement pip = _precisionPips[i];
                bool filled = i < done;
                pip.style.backgroundColor = filled ? DoneColor : PendingBg;
                pip.style.borderTopColor = filled ? new Color(0.55f, 0.92f, 0.68f, 1f) : PendingBorder;
                pip.style.borderRightColor = filled ? new Color(0.55f, 0.92f, 0.68f, 1f) : PendingBorder;
                pip.style.borderBottomColor = filled ? new Color(0.55f, 0.92f, 0.68f, 1f) : PendingBorder;
                pip.style.borderLeftColor = filled ? new Color(0.55f, 0.92f, 0.68f, 1f) : PendingBorder;
            }

            if (_precisionButton != null)
            {
                _precisionButton.text = $"ROBAR  {done}/{required}";
            }
        }

        private VisualElement BuildBaseCard(string shortTitle, out VisualElement body)
        {
            VisualElement card = new VisualElement();
            card.style.alignSelf = Align.Center;
            card.style.width = Length.Percent(90);
            card.style.maxWidth = 360f;
            card.style.marginTop = 18f;
            card.style.backgroundColor = new Color(0.08f, 0.09f, 0.13f, 0.95f);
            card.style.paddingLeft = 18f;
            card.style.paddingRight = 18f;
            card.style.paddingTop = 14f;
            card.style.paddingBottom = 16f;
            card.style.borderTopLeftRadius = 10f;
            card.style.borderTopRightRadius = 10f;
            card.style.borderBottomLeftRadius = 10f;
            card.style.borderBottomRightRadius = 10f;
            card.style.borderTopWidth = 1f;
            card.style.borderRightWidth = 1f;
            card.style.borderBottomWidth = 2f;
            card.style.borderLeftWidth = 1f;
            card.style.borderTopColor = new Color(0.92f, 0.74f, 0.30f, 0.45f);
            card.style.borderRightColor = PendingBorder;
            card.style.borderBottomColor = PendingBorder;
            card.style.borderLeftColor = PendingBorder;

            // Header row: short title + timer
            VisualElement header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.justifyContent = Justify.SpaceBetween;
            header.style.alignItems = Align.Center;
            header.style.marginBottom = 8f;

            Label titleLabel = new Label(shortTitle);
            titleLabel.style.fontSize = 16;
            titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            titleLabel.style.color = new Color(0.97f, 0.95f, 0.90f, 1f);
            header.Add(titleLabel);

            _timerLabel = new Label("0.0s");
            _timerLabel.style.fontSize = 15;
            _timerLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            _timerLabel.style.color = GoldColor;
            header.Add(_timerLabel);

            card.Add(header);

            // Visual timer progress bar
            VisualElement barTrack = new VisualElement();
            barTrack.style.height = 6f;
            barTrack.style.backgroundColor = new Color(0.16f, 0.18f, 0.24f, 1f);
            barTrack.style.borderTopLeftRadius = 3f;
            barTrack.style.borderTopRightRadius = 3f;
            barTrack.style.borderBottomLeftRadius = 3f;
            barTrack.style.borderBottomRightRadius = 3f;
            barTrack.style.overflow = Overflow.Hidden;
            barTrack.style.marginBottom = 10f;

            _timerBarFill = new VisualElement();
            _timerBarFill.style.height = Length.Percent(100);
            _timerBarFill.style.width = Length.Percent(100);
            _timerBarFill.style.backgroundColor = GoldColor;
            barTrack.Add(_timerBarFill);
            card.Add(barTrack);

            body = new VisualElement();
            card.Add(body);
            return card;
        }

        private void ResetRefs()
        {
            _timerBarFill = null;
            _timerLabel = null;
            _precisionButton = null;
            _keyTiles.Clear();
            _keyTileLabels.Clear();
            _precisionPips.Clear();
        }
    }
}
