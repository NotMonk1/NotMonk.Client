/*
 * NotMonk Client - GUI.cs
 *
 * Copyright (C) 2026 NotMonk
 *
 * This program is free software, you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see:
 * https://www.gnu.org/licenses/
 *
 * GPL v3.0:
 * https://www.gnu.org/licenses/gpl-3.0.en.html
 *
 * SOCIALS:
 * Discord: @notmonk.idi0t
 * YouTube: @notmonk1
 * GitHub: @notmonk
 * TikTok: @notmonk_the_idiot
 */
// This is like 30% vibe codded ima be honest
using BepInEx;
using GorillaNetworking;
using NotMonk_Client.Classes;
using NotMonk_Client.Mods;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using static NotMonk_Client.Menu.Settings;
using UIButton = UnityEngine.UI.Button;

namespace NotMonk_Client.Menu;

public sealed class GUI : MonoBehaviour
{
	private enum PaletteRole { Panel, Sidebar, Header, Button, ActiveButton, Accent, Text, MutedText, Outline, Backdrop }
	private enum FocusTarget { None, Search, TextBar, Red, Green, Blue }

	private sealed class PaletteImage
	{
		public Image Image;
		public PaletteRole Role;
	}

	private const int PageSize = 8;
	private static readonly string[] SidebarCategories =
	{
		"Main", "Settings", "Room Mods", "Movement Mods", "Safety Mods",
		"Visual Mods", "Fun Mods", "Advantage Mods", "Overpowered Mods",
		"Master Mods", "Debug", "Credits"
	};

	private readonly List<PaletteImage> paletteImages = new();
	private readonly List<UIButton> themedButtons = new();
	private readonly List<(Text Text, PaletteRole Role)> paletteTexts = new();
	private readonly List<RaycastResult> raycastResults = new();

	private GameObject root;
	private RectTransform menuPanel;
	private RectTransform dragArea;
	private RectTransform contentRoot;
	private EventSystem eventSystem;
	private BaseInputModule[] savedInputModules;
	private bool[] savedInputModuleStates;
	private bool inputModulesTemporarilyDisabled;
	private bool isDragging;
	private Vector2 dragOffset;

	private Text titleText;
	private Text categoryText;
	private Text pageText;
	private Sprite roundedSprite;
	private Texture2D roundedTexture;
	private int page;
	private string renderedCategory;
	private bool wasVisible;
	private bool oldCursorVisible;
	private CursorLockMode oldCursorLock;
	private float nextThemeRefresh;
	private bool Visible { get; set; }

	// Search bar
	private RectTransform searchBarRect;
	private Text searchLabel;
	private string searchQuery = "";

	// Utilities category fields
	private bool utilitiesSelected;
	private FocusTarget focusedInput = FocusTarget.None;
	private RectTransform textBarRect;
	private Text textBarLabel;
	private string textBarValue = "";
	private RectTransform redBoxRect;
	private RectTransform greenBoxRect;
	private RectTransform blueBoxRect;
	private Text redLabel;
	private Text greenLabel;
	private Text blueLabel;
	private string redValue = "0";
	private string greenValue = "0";
	private string blueValue = "0";

	private void Awake()
	{
		BuildRoundedSprite();
		BuildCanvas();
		SetVisible(false, false);
	}

	private void Update()
	{
		if (Keyboard.current != null && Keyboard.current.leftAltKey.wasPressedThisFrame)
			SetVisible(!Visible, true);

		if (!Visible) return;

		if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
		{
			if (focusedInput != FocusTarget.None)
				focusedInput = FocusTarget.None;
			else
			{
				SetVisible(false, true);
				if (Visible == true) { OpenMenuSound.PlaySound("menu_open.wav"); }
				if (Visible == false) { OpenMenuSound.PlaySound("menu_close.wav"); }

				return;
			}
		}

		HandleFocusedKeyboard();
		HandleMouseInput();

		if (Time.unscaledTime >= nextThemeRefresh)
		{
			nextThemeRefresh = Time.unscaledTime + 0.15f;
			ApplyCurrentTheme();
			RefreshContentIfCategoryChanged();
		}
	}

	private void OnDestroy()
	{
		RestoreInputModules();
		RestoreCursor();
		if (roundedSprite != null) Destroy(roundedSprite);
		if (roundedTexture != null) Destroy(roundedTexture);
	}

	private void BuildRoundedSprite()
	{
		const int size = 64;
		const float radius = 12f;
		roundedTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
		{
			name = "NotMonkCustomMenuRoundedTexture",
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};

		for (int y = 0; y < size; y++)
			for (int x = 0; x < size; x++)
			{
				float px = x < radius ? radius - x : x >= size - radius ? x - (size - radius - 1) : 0f;
				float py = y < radius ? radius - y : y >= size - radius ? y - (size - radius - 1) : 0f;
				bool corner = px > 0f && py > 0f;
				float distance = corner ? Mathf.Sqrt(px * px + py * py) : 0f;
				roundedTexture.SetPixel(x, y, new Color(1f, 1f, 1f, !corner || distance <= radius ? 1f : 0f));
			}
		roundedTexture.Apply();
		roundedSprite = Sprite.Create(roundedTexture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(18, 18, 18, 18));
		roundedSprite.name = "NotMonkCustomMenuRoundedSprite";
	}

	private void BuildCanvas()
	{
		root = new GameObject("NotMonk Custom 2D Menu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		root.transform.SetParent(transform, false);
		Canvas canvas = root.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32760;

		CanvasScaler scaler = root.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1600, 900);
		scaler.matchWidthOrHeight = 0.5f;

		eventSystem = EventSystem.current;
		if (eventSystem == null)
		{
			GameObject eventSystemObject = new GameObject("NotMonk Client GUI EventSystem", typeof(EventSystem));
			DontDestroyOnLoad(eventSystemObject);
			eventSystem = eventSystemObject.GetComponent<EventSystem>();
		}

		RectTransform rootRect = root.GetComponent<RectTransform>();
		Stretch(rootRect);
		Image dim = CreateImage(rootRect, "Backdrop", PaletteRole.Backdrop, false);
		Stretch(dim.rectTransform);
		dim.color = new Color(0f, 0f, 0f, 0.28f);
		dim.raycastTarget = true;

		Image panel = CreateImage(rootRect, "MainPanel", PaletteRole.Panel, true);
		RectTransform panelRect = panel.rectTransform;
		panelRect.anchorMin = panelRect.anchorMax = new Vector2(.5f, .5f);
		panelRect.pivot = new Vector2(.5f, .5f);
		panelRect.sizeDelta = new Vector2(920, 590);
		panelRect.anchoredPosition = Vector2.zero;
		menuPanel = panelRect;

		dragArea = CreateRect(panelRect, "DragArea");
		dragArea.anchorMin = new Vector2(0, 1);
		dragArea.anchorMax = new Vector2(1, 1);
		dragArea.pivot = new Vector2(.5f, 1);
		dragArea.offsetMin = new Vector2(230, -78);
		dragArea.offsetMax = new Vector2(-18, 0);

		Image sidebar = CreateImage(panelRect, "Sidebar", PaletteRole.Sidebar, true);
		sidebar.rectTransform.anchorMin = new Vector2(0, 0);
		sidebar.rectTransform.anchorMax = new Vector2(0, 1);
		sidebar.rectTransform.pivot = new Vector2(0, .5f);
		sidebar.rectTransform.sizeDelta = new Vector2(220, 0);
		sidebar.rectTransform.anchoredPosition = Vector2.zero;

		titleText = CreateText(panelRect, "NOTMONK CLIENT", 20, FontStyle.Bold, PaletteRole.Text);
		SetTopLeft(titleText.rectTransform, new Vector2(24, -24), new Vector2(185, 34));
		Text subTitle = CreateText(panelRect, "GUI INTERFACE", 10, FontStyle.Bold, PaletteRole.MutedText);
		SetTopLeft(subTitle.rectTransform, new Vector2(25, -58), new Vector2(180, 20));

		Image separator = CreateImage(panelRect, "SidebarSeparator", PaletteRole.Outline, false);
		separator.rectTransform.anchorMin = new Vector2(0, 0);
		separator.rectTransform.anchorMax = new Vector2(0, 1);
		separator.rectTransform.pivot = new Vector2(0, .5f);
		separator.rectTransform.sizeDelta = new Vector2(1, -104);
		separator.rectTransform.anchoredPosition = new Vector2(220, -52);

		for (int i = 0; i < SidebarCategories.Length; i++)
		{
			string categoryName = SidebarCategories[i];
			UIButton categoryButton = CreateButton(panelRect, categoryName, 12, PaletteRole.Button, () =>
			{
				utilitiesSelected = false;
				focusedInput = FocusTarget.None;
				searchQuery = "";
				Main.SetCategory(categoryName);
				page = 0;
				BuildContent();
			});
			RectTransform rect = categoryButton.GetComponent<RectTransform>();
			rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
			rect.pivot = new Vector2(0, 1);
			rect.anchoredPosition = new Vector2(14, -94 - i * 34);
			rect.sizeDelta = new Vector2(192, 29);
		}

		UIButton utilitiesButton = CreateButton(panelRect, "Utilities", 12, PaletteRole.Button, () =>
		{
			utilitiesSelected = true;
			focusedInput = FocusTarget.None;
			page = 0;
			BuildContent();
		});
		RectTransform utilitiesRect = utilitiesButton.GetComponent<RectTransform>();
		utilitiesRect.anchorMin = utilitiesRect.anchorMax = new Vector2(0, 1);
		utilitiesRect.pivot = new Vector2(0, 1);
		utilitiesRect.anchoredPosition = new Vector2(14, -94 - SidebarCategories.Length * 34);
		utilitiesRect.sizeDelta = new Vector2(192, 29);

		Text footer = CreateText(panelRect, "LEFT ALT  /  CLOSE", 10, FontStyle.Bold, PaletteRole.MutedText);
		footer.alignment = TextAnchor.MiddleLeft;
		footer.rectTransform.anchorMin = footer.rectTransform.anchorMax = new Vector2(0, 0);
		footer.rectTransform.pivot = new Vector2(0, 0);
		footer.rectTransform.anchoredPosition = new Vector2(24, 18);
		footer.rectTransform.sizeDelta = new Vector2(180, 18);

		categoryText = CreateText(panelRect, "MAIN", 19, FontStyle.Bold, PaletteRole.Text);
		SetTopLeft(categoryText.rectTransform, new Vector2(246, -26), new Vector2(500, 30));

		Image searchBar = CreateImage(panelRect, "SearchBar", PaletteRole.Button, true);
		searchBarRect = searchBar.rectTransform;
		SetTopLeft(searchBarRect, new Vector2(246, -58), new Vector2(440, 30));
		searchBar.raycastTarget = true;
		searchLabel = CreateText(searchBarRect, "Search mods...", 12, FontStyle.Normal, PaletteRole.MutedText);
		Stretch(searchLabel.rectTransform);
		searchLabel.rectTransform.offsetMin = new Vector2(10, 0);
		searchLabel.rectTransform.offsetMax = new Vector2(-8, 0);
		searchLabel.alignment = TextAnchor.MiddleLeft;

		contentRoot = CreateRect(panelRect, "ContentRoot");
		contentRoot.anchorMin = Vector2.zero;
		contentRoot.anchorMax = Vector2.one;
		contentRoot.pivot = new Vector2(.5f, .5f);
		contentRoot.offsetMin = new Vector2(242, 72);
		contentRoot.offsetMax = new Vector2(-22, -100);

		UIButton previous = CreateButton(panelRect, "‹  PREVIOUS", 11, PaletteRole.Button, () => { page = Math.Max(0, page - 1); BuildContent(); });
		SetBottomButton(previous, 250, 24, 135, 34);
		UIButton next = CreateButton(panelRect, "NEXT  ›", 11, PaletteRole.Button, () => { page++; BuildContent(); });
		SetBottomButton(next, 390, 24, 115, 34);

		pageText = CreateText(panelRect, "PAGE 1 / 1", 10, FontStyle.Bold, PaletteRole.MutedText);
		pageText.alignment = TextAnchor.MiddleLeft;
		pageText.rectTransform.anchorMin = pageText.rectTransform.anchorMax = new Vector2(0, 0);
		pageText.rectTransform.pivot = new Vector2(0, 0);
		pageText.rectTransform.anchoredPosition = new Vector2(520, 24);
		pageText.rectTransform.sizeDelta = new Vector2(140, 34);

		ApplyCurrentTheme();
		BuildContent();
	}

	private void SetVisible(bool visible, bool updateCursor)
	{
		if (visible && !Visible && updateCursor)
		{
			oldCursorVisible = Cursor.visible;
			oldCursorLock = Cursor.lockState;
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			TemporarilyDisableInputModules();
		}
		else if (!visible && Visible)
		{
			RestoreInputModules();
			if (updateCursor) RestoreCursor();
			focusedInput = FocusTarget.None;
		}
		Visible = visible;
		if (root != null) root.SetActive(visible);
		wasVisible = visible;
	}

	private void TemporarilyDisableInputModules()
	{
		if (eventSystem == null || inputModulesTemporarilyDisabled) return;
		savedInputModules = eventSystem.GetComponents<BaseInputModule>();
		savedInputModuleStates = new bool[savedInputModules.Length];
		for (int i = 0; i < savedInputModules.Length; i++)
		{
			savedInputModuleStates[i] = savedInputModules[i] != null && savedInputModules[i].enabled;
			if (savedInputModules[i] != null) savedInputModules[i].enabled = false;
		}
		inputModulesTemporarilyDisabled = true;
	}

	private void RestoreInputModules()
	{
		if (!inputModulesTemporarilyDisabled) return;
		if (savedInputModules != null && savedInputModuleStates != null)
		{
			int count = Math.Min(savedInputModules.Length, savedInputModuleStates.Length);
			for (int i = 0; i < count; i++)
				if (savedInputModules[i] != null) savedInputModules[i].enabled = savedInputModuleStates[i];
		}
		savedInputModules = null;
		savedInputModuleStates = null;
		inputModulesTemporarilyDisabled = false;
	}

	private void HandleMouseInput()
	{
		Mouse mouse = Mouse.current;
		if (mouse == null || eventSystem == null || menuPanel == null) return;
		Vector2 mousePosition = mouse.position.ReadValue();

		if (mouse.leftButton.wasPressedThisFrame)
		{
			if (utilitiesSelected && TryFocusUtilityInput(mousePosition)) return;
			if (!utilitiesSelected && searchBarRect != null && RectTransformUtility.RectangleContainsScreenPoint(searchBarRect, mousePosition, null))
			{
				focusedInput = FocusTarget.Search;
				return;
			}
			focusedInput = FocusTarget.None;

			if (dragArea != null && RectTransformUtility.RectangleContainsScreenPoint(dragArea, mousePosition, null))
			{
				RectTransform rootRect = root.GetComponent<RectTransform>();
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRect, mousePosition, null, out Vector2 localMouse))
				{
					dragOffset = menuPanel.anchoredPosition - localMouse;
					isDragging = true;
				}
				return;
			}
			TryInvokeButtonAt(mousePosition);
		}

		if (isDragging && mouse.leftButton.isPressed)
		{
			RectTransform rootRect = root.GetComponent<RectTransform>();
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rootRect, mousePosition, null, out Vector2 localMouse))
				menuPanel.anchoredPosition = localMouse + dragOffset;
		}
		if (mouse.leftButton.wasReleasedThisFrame) isDragging = false;
	}

	private bool TryFocusUtilityInput(Vector2 position)
	{
		if (textBarRect != null && RectTransformUtility.RectangleContainsScreenPoint(textBarRect, position, null))
		{
			focusedInput = FocusTarget.TextBar;
			UpdateUtilityLabels();
			return true;
		}
		if (redBoxRect != null && RectTransformUtility.RectangleContainsScreenPoint(redBoxRect, position, null))
		{
			focusedInput = FocusTarget.Red;
			UpdateUtilityLabels();
			return true;
		}
		if (greenBoxRect != null && RectTransformUtility.RectangleContainsScreenPoint(greenBoxRect, position, null))
		{
			focusedInput = FocusTarget.Green;
			UpdateUtilityLabels();
			return true;
		}
		if (blueBoxRect != null && RectTransformUtility.RectangleContainsScreenPoint(blueBoxRect, position, null))
		{
			focusedInput = FocusTarget.Blue;
			UpdateUtilityLabels();
			return true;
		}
		return false;
	}

	private void HandleFocusedKeyboard()
	{
		Keyboard keyboard = Keyboard.current;
		if (keyboard == null || focusedInput == FocusTarget.None) return;

		if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
		{
			focusedInput = FocusTarget.None;
			UpdateUtilityLabels();
			if (searchLabel != null)
				searchLabel.text = string.IsNullOrEmpty(searchQuery) ? "Search mods..." : "> " + searchQuery;
			return;
		}

		if (focusedInput == FocusTarget.Search)
		{
			string old = searchQuery;
			HandleStringInput(keyboard, ref searchQuery, 48, false);

			if (old != searchQuery)
			{
				page = 0;
				BuildContent();
			}

			if (searchLabel != null)
			{
				searchLabel.text = focusedInput == FocusTarget.Search
					? "> " + searchQuery
					: string.IsNullOrEmpty(searchQuery) ? "Search mods..." : "> " + searchQuery;
			}
		}
		if (focusedInput == FocusTarget.TextBar)
		{
			HandleStringInput(keyboard, ref textBarValue, 64, true);
			UpdateUtilityLabels();
			return;
		}
		if (focusedInput == FocusTarget.Red) { HandleRgbInput(keyboard, ref redValue); UpdateUtilityLabels(); }
		else if (focusedInput == FocusTarget.Green) { HandleRgbInput(keyboard, ref greenValue); UpdateUtilityLabels(); }
		else if (focusedInput == FocusTarget.Blue) { HandleRgbInput(keyboard, ref blueValue); UpdateUtilityLabels(); }
	}

	private static void HandleStringInput(Keyboard keyboard, ref string value, int maxLength, bool allowBasicPunctuation)
	{
		if (keyboard.backspaceKey.wasPressedThisFrame)
		{
			if (value.Length > 0) value = value.Substring(0, value.Length - 1);
			return;
		}
		if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
		{
			return;
		}
		bool shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
		foreach (KeyControl key in keyboard.allKeys)
		{
			if (!key.wasPressedThisFrame || value.Length >= maxLength) continue;
			string name = key.keyCode.ToString();
			if (name.Length == 1 && char.IsLetter(name[0]))
				value += shift ? char.ToUpperInvariant(name[0]) : char.ToLowerInvariant(name[0]);
			else if (name.StartsWith("Digit", StringComparison.Ordinal) && name.Length == 6)
				value += name[name.Length - 1];
			else if (name.StartsWith("Numpad", StringComparison.Ordinal) && name.Length == 7)
				value += name[name.Length - 1];
			else if (allowBasicPunctuation && name == "Space") value += " ";
			else if (allowBasicPunctuation && name == "Minus") value += shift ? "_" : "-";
			else if (allowBasicPunctuation && name == "Period") value += ".";
			else if (allowBasicPunctuation && name == "Comma") value += ",";
		}
	}

	private static void HandleRgbInput(Keyboard keyboard, ref string value)
	{
		if (keyboard.backspaceKey.wasPressedThisFrame)
		{
			if (value.Length > 0) value = value.Substring(0, value.Length - 1);
			return;
		}
		if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame) return;
		foreach (KeyControl key in keyboard.allKeys)
		{
			if (!key.wasPressedThisFrame || value.Length >= 1) continue;
			string name = key.keyCode.ToString();
			char digit = '\0';
			if (name.StartsWith("Digit", StringComparison.Ordinal) && name.Length == 6) digit = name[5];
			else if (name.StartsWith("Numpad", StringComparison.Ordinal) && name.Length == 7) digit = name[6];
			if (char.IsDigit(digit)) value += digit;
		}
	}

	private void TryInvokeButtonAt(Vector2 screenPosition)
	{
		PointerEventData pointer = new PointerEventData(eventSystem) { position = screenPosition };
		raycastResults.Clear();
		eventSystem.RaycastAll(pointer, raycastResults);
		foreach (RaycastResult hit in raycastResults)
		{
			if (hit.gameObject == null || !hit.gameObject.transform.IsChildOf(root.transform)) continue;
			UIButton button = hit.gameObject.GetComponentInParent<UIButton>();
			if (button == null || !button.isActiveAndEnabled || !button.IsInteractable()) continue;
			button.onClick.Invoke();
			return;
		}
	}

	private void RestoreCursor()
	{
		if (!wasVisible) return;
		Cursor.visible = oldCursorVisible;
		Cursor.lockState = oldCursorLock;
		wasVisible = false;
	}

	private void RefreshContentIfCategoryChanged()
	{
		if (utilitiesSelected) return;
		string name = Main.CurrentCategory?.name ?? "Main";
		if (!string.Equals(name, renderedCategory, StringComparison.Ordinal))
		{
			page = 0;
			BuildContent();
		}
	}

	private void BuildContent()
	{
		if (contentRoot == null) return;
		for (int i = contentRoot.childCount - 1; i >= 0; i--) Destroy(contentRoot.GetChild(i).gameObject);

		textBarRect = redBoxRect = greenBoxRect = blueBoxRect = null;
		textBarLabel = redLabel = greenLabel = blueLabel = null;

		if (utilitiesSelected)
		{
			renderedCategory = "Utilities";
			categoryText.text = "UTILITIES";
			pageText.text = "GUI ONLY";
			searchBarRect.gameObject.SetActive(false);
			BuildUtilitiesContent();
			ApplyCurrentTheme();
			return;
		}

		searchBarRect.gameObject.SetActive(true);
		ButtonCategory category = Main.CurrentCategory;
		if (category == null) return;
		renderedCategory = category.name;
		categoryText.text = category.name.ToUpperInvariant();

		List<(ButtonInfo item, string label)> results = new();
		foreach (ButtonInfo item in category.buttons ?? Array.Empty<ButtonInfo>())
		{
			if (item == null) continue;
			string label;
			try { label = item.GetDisplayText(); }
			catch { label = item.buttonText; }
			label = StripRichText(label ?? item.buttonText ?? "-");
			if (string.IsNullOrWhiteSpace(searchQuery) || label.IndexOf(searchQuery.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
				results.Add((item, label));
		}

		int pages = Math.Max(1, (results.Count + PageSize - 1) / PageSize);
		page = Mathf.Clamp(page, 0, pages - 1);
		pageText.text = $"PAGE {page + 1} / {pages}";
		int start = page * PageSize;
		int end = Math.Min(results.Count, start + PageSize);

		if (results.Count == 0)
		{
			Text empty = CreateText(contentRoot, "No matching mods found.", 14, FontStyle.Normal, PaletteRole.MutedText);
			empty.alignment = TextAnchor.MiddleCenter;
			Stretch(empty.rectTransform);
		}

		for (int i = start; i < end; i++)
		{
			ButtonInfo item = results[i].item;
			string label = results[i].label;
			bool isToggle = item.mode == ButtonMode.Toggle;
			string shown = isToggle ? ((item.enabled ? "●  " : "○  ") + label) : label;
			Text text;
			RectTransform rect;
			if (item.mode == ButtonMode.Label)
			{
				// A label is plain text, not a disabled-looking button.
				text = CreateText(contentRoot, shown, 13, FontStyle.Normal, PaletteRole.Text);
				rect = text.rectTransform;
				Stretch(rect);
				rect.offsetMin = new Vector2(14, 0);
				rect.offsetMax = new Vector2(-12, 0);
			}
			else
			{
				UIButton row = CreateButton(contentRoot, shown, 13, isToggle && item.enabled ? PaletteRole.ActiveButton : PaletteRole.Button, () =>
				{
					if (UnityInput.Current.GetKey(KeyCode.R) && Buttons.ToggleFavorite(item)) BuildContent();
					else if (item.mode != ButtonMode.Incremental) { Main.Toggle(item); BuildContent(); }
				});
				rect = row.GetComponent<RectTransform>();
				text = row.GetComponentInChildren<Text>();
				text.alignment = TextAnchor.MiddleLeft; text.rectTransform.offsetMin = new Vector2(14, 0); text.rectTransform.offsetMax = new Vector2(-12, 0);
			}
			rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(1, 1); rect.pivot = new Vector2(.5f, 1);
			rect.sizeDelta = new Vector2(0, 38); rect.anchoredPosition = new Vector2(0, -((i - start) * 44));
			text.horizontalOverflow = HorizontalWrapMode.Wrap;

			if (item.mode == ButtonMode.Incremental)
			{
				rect.offsetMax = new Vector2(-84, rect.offsetMax.y);
				UIButton minus = CreateButton(contentRoot, "−", 16, PaletteRole.Button, () => { Main.Toggle(item, false); BuildContent(); });
				RectTransform minusRect = minus.GetComponent<RectTransform>();
				minusRect.anchorMin = minusRect.anchorMax = new Vector2(1, 1); minusRect.pivot = new Vector2(1, 1);
				minusRect.sizeDelta = new Vector2(36, 38); minusRect.anchoredPosition = new Vector2(-42, -((i - start) * 44));
				UIButton plus = CreateButton(contentRoot, "+", 16, PaletteRole.Button, () => { Main.Toggle(item, true); BuildContent(); });
				RectTransform plusRect = plus.GetComponent<RectTransform>();
				plusRect.anchorMin = plusRect.anchorMax = new Vector2(1, 1); plusRect.pivot = new Vector2(1, 1);
				plusRect.sizeDelta = new Vector2(36, 38); plusRect.anchoredPosition = new Vector2(0, -((i - start) * 44));
			}
			if (isToggle && item.enabled) text.color = CurrentAccent();
		}

		searchLabel.text = string.IsNullOrEmpty(searchQuery) ? (focusedInput == FocusTarget.Search ? "Type to search..." : "Search mods...") : "> " + searchQuery;
		ApplyCurrentTheme();
	}

	private void BuildUtilitiesContent()
	{
		CreateUtilityField("TextBar", "Text", textBarValue, new Vector2(10, -12), new Vector2(620, 42), out textBarRect, out textBarLabel, FocusTarget.TextBar);

		CreateUtilityButton("Join", new Vector2(10, -72), new Vector2(200, 40), () => JoinMethod(textBarValue));
		CreateUtilityButton("Name", new Vector2(224, -72), new Vector2(200, 40), () => NameMethod(textBarValue));

		CreateUtilityField("RedBox", "R  " + redValue, redValue, new Vector2(10, -144), new Vector2(100, 40), out redBoxRect, out redLabel, FocusTarget.Red);
		CreateUtilityField("GreenBox", "G  " + greenValue, greenValue, new Vector2(124, -144), new Vector2(100, 40), out greenBoxRect, out greenLabel, FocusTarget.Green);
		CreateUtilityField("BlueBox", "B  " + blueValue, blueValue, new Vector2(238, -144), new Vector2(100, 40), out blueBoxRect, out blueLabel, FocusTarget.Blue);

		CreateUtilityButton("Color", new Vector2(10, -208), new Vector2(324, 40), () =>
		{
			int.TryParse(redValue, out int r);
			int.TryParse(greenValue, out int g);
			int.TryParse(blueValue, out int b);
			ColorMethod(r, g, b);
		});

		Text info = CreateText(contentRoot, "RGB fields accept one digit each (0-9). Click a field, type, then press Enter or click a button.", 11, FontStyle.Normal, PaletteRole.MutedText);
		info.rectTransform.anchorMin = new Vector2(0, 1); info.rectTransform.anchorMax = new Vector2(1, 1);
		info.rectTransform.pivot = new Vector2(.5f, 1); info.rectTransform.anchoredPosition = new Vector2(0, -270);
		info.rectTransform.sizeDelta = new Vector2(0, 28);
		UpdateUtilityLabels();
	}

	private void CreateUtilityField(string objectName, string label, string value, Vector2 position, Vector2 size,
		out RectTransform fieldRect, out Text fieldLabel, FocusTarget focus)
	{
		Image image = CreateImage(contentRoot, objectName, PaletteRole.Button, true);
		fieldRect = image.rectTransform;
		fieldRect.anchorMin = fieldRect.anchorMax = new Vector2(0, 1);
		fieldRect.pivot = new Vector2(0, 1);
		fieldRect.anchoredPosition = position;
		fieldRect.sizeDelta = size;
		image.raycastTarget = true;
		fieldLabel = CreateText(fieldRect, label, 13, FontStyle.Normal, PaletteRole.Text);
		Stretch(fieldLabel.rectTransform);
		fieldLabel.rectTransform.offsetMin = new Vector2(10, 0);
		fieldLabel.rectTransform.offsetMax = new Vector2(-8, 0);
		fieldLabel.alignment = focus == FocusTarget.TextBar ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
	}

	private void CreateUtilityButton(string label, Vector2 position, Vector2 size, Action action)
	{
		UIButton button = CreateButton(contentRoot, label, 13, PaletteRole.Button, action);
		RectTransform rect = button.GetComponent<RectTransform>();
		rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
		rect.pivot = new Vector2(0, 1);
		rect.anchoredPosition = position;
		rect.sizeDelta = size;
	}

	private void UpdateUtilityLabels()
	{
		if (textBarLabel != null)
			textBarLabel.text = focusedInput == FocusTarget.TextBar ? "> " + textBarValue : (string.IsNullOrEmpty(textBarValue) ? "Click to enter text..." : textBarValue);
		if (redLabel != null) redLabel.text = (focusedInput == FocusTarget.Red ? "> R  " : "R  ") + redValue;
		if (greenLabel != null) greenLabel.text = (focusedInput == FocusTarget.Green ? "> G  " : "G  ") + greenValue;
		if (blueLabel != null) blueLabel.text = (focusedInput == FocusTarget.Blue ? "> B  " : "B  ") + blueValue;
	}

	private void JoinMethod(string text)
	{
		PhotonNetworkController.Instance.AttemptToAutoJoinSpecificRoom(text, JoinType.Solo);
	}

	private void NameMethod(string text)
	{
		Important.ChangeName(text);
	}

	private void ColorMethod(int r, int g, int b)
	{
		float red = r / 9f;
		float green = g / 9f;
		float blue = b / 9f;

		GorillaTagger.Instance.UpdateColor(red, green, blue);

		GorillaTagger.Instance.myVRRig.SendRPC(
			"RPC_InitializeNoobMaterial",
			Photon.Pun.RpcTarget.All,
			red,
			green,
			blue
		);
	}

	private UIButton CreateButton(Transform parent, string label, int fontSize, PaletteRole role, Action action)
	{
		GameObject go = new GameObject("Button - " + label, typeof(RectTransform), typeof(Image), typeof(UIButton));
		go.transform.SetParent(parent, false);
		Image image = go.GetComponent<Image>();
		image.sprite = roundedSprite;
		image.type = Image.Type.Sliced;
		image.raycastTarget = true;
		paletteImages.Add(new PaletteImage { Image = image, Role = role });
		UIButton button = go.GetComponent<UIButton>();
		button.transition = Selectable.Transition.None;
		button.onClick.AddListener(() => action?.Invoke());
		themedButtons.Add(button);
		Text text = CreateText(go.transform, label, fontSize, FontStyle.Normal, PaletteRole.Text);
		Stretch(text.rectTransform);
		text.rectTransform.offsetMin = new Vector2(10, 0);
		text.rectTransform.offsetMax = new Vector2(-8, 0);
		text.alignment = TextAnchor.MiddleCenter;
		text.raycastTarget = false;
		return button;
	}

	private Text CreateText(Transform parent, string value, int size, FontStyle style, PaletteRole role)
	{
		GameObject go = new GameObject("Text - " + value, typeof(RectTransform), typeof(Text));
		go.transform.SetParent(parent, false);
		Text text = go.GetComponent<Text>();
		text.text = value;
		text.font = Settings.currentFont != null ? Settings.currentFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		text.fontSize = size;
		text.fontStyle = style;
		text.color = Color.white;
		text.alignment = TextAnchor.MiddleLeft;
		text.horizontalOverflow = HorizontalWrapMode.Overflow;
		text.verticalOverflow = VerticalWrapMode.Truncate;
		text.raycastTarget = false;
		paletteTexts.Add((text, role));
		return text;
	}

	private Image CreateImage(Transform parent, string name, PaletteRole role, bool rounded)
	{
		GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
		go.transform.SetParent(parent, false);
		Image image = go.GetComponent<Image>();
		if (rounded) { image.sprite = roundedSprite; image.type = Image.Type.Sliced; }
		paletteImages.Add(new PaletteImage { Image = image, Role = role });
		return image;
	}

	private RectTransform CreateRect(Transform parent, string name)
	{
		GameObject go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return go.GetComponent<RectTransform>();
	}

	private static void Stretch(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
	}

	private static void SetTopLeft(RectTransform rect, Vector2 position, Vector2 size)
	{
		rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
		rect.pivot = new Vector2(0, 1);
		rect.anchoredPosition = position;
		rect.sizeDelta = size;
	}

	private static void SetBottomButton(UIButton button, float x, float y, float width, float height)
	{
		RectTransform rect = button.GetComponent<RectTransform>();
		rect.anchorMin = rect.anchorMax = new Vector2(0, 0);
		rect.pivot = new Vector2(0, 0);
		rect.anchoredPosition = new Vector2(x, y);
		rect.sizeDelta = new Vector2(width, height);
	}

	private Color CurrentAccent()
	{
		if (buttonColors != null && buttonColors.Length > 1 && buttonColors[1] != null)
		{
			try { return buttonColors[1].GetColor(0); } catch { }
		}
		if (themes == null || themes.Length == 0) return new Color32(124, 255, 155, 255);
		return themes[Mathf.Clamp(themeIndex, 0, themes.Length - 1)].enabledButtonPrimary;
	}

	private void ApplyCurrentTheme()
	{
		if (themes == null || themes.Length == 0) return;
		MenuTheme theme = themes[Mathf.Clamp(themeIndex, 0, themes.Length - 1)];
		Color panelColor = SafeGradientColor(backgroundColor, theme.backgroundPrimary);
		Color disabledColor = buttonColors != null && buttonColors.Length > 0
			? SafeGradientColor(buttonColors[0], theme.disabledButtonPrimary) : theme.disabledButtonPrimary;
		Color outlineColorNow = SafeGradientColor(Settings.outlineColor, theme.outline);
		Color accent = CurrentAccent();
		Color textColor = textColors != null && textColors.Length > 0 ? textColors[0] : theme.enabledText;

		foreach (PaletteImage entry in paletteImages)
		{
			if (entry.Image == null) continue;
			switch (entry.Role)
			{
				case PaletteRole.Panel: entry.Image.color = WithAlpha(panelColor, 0.97f); break;
				case PaletteRole.Sidebar: entry.Image.color = WithAlpha(outlineColorNow, 0.96f); break;
				case PaletteRole.Header: entry.Image.color = accent; break;
				case PaletteRole.Button: entry.Image.color = WithAlpha(disabledColor, 0.98f); break;
				case PaletteRole.ActiveButton: entry.Image.color = WithAlpha(accent, 0.26f); break;
				case PaletteRole.Accent: entry.Image.color = accent; break;
				case PaletteRole.Text: entry.Image.color = textColor; break;
				case PaletteRole.MutedText: entry.Image.color = WithAlpha(textColor, 0.58f); break;
				case PaletteRole.Outline: entry.Image.color = WithAlpha(outlineColorNow, 0.85f); break;
				case PaletteRole.Backdrop: entry.Image.color = new Color(0f, 0f, 0f, 0.28f); break;
			}
		}
		foreach (UIButton button in themedButtons)
		{
			if (button == null) continue;
			ColorBlock colors = button.colors;
			colors.normalColor = Color.white; colors.highlightedColor = Color.white; colors.pressedColor = Color.white;
			colors.selectedColor = Color.white; colors.disabledColor = Color.gray;
			button.colors = colors;
		}
		foreach ((Text text, PaletteRole role) in paletteTexts)
		{
			if (text == null) continue;
			text.color = role == PaletteRole.MutedText ? WithAlpha(textColor, 0.58f) : role == PaletteRole.Accent || text == titleText ? accent : textColor;
		}
		if (titleText != null) titleText.color = accent;
		if (categoryText != null) categoryText.color = textColor;
	}

	private static Color SafeGradientColor(ExtGradient gradient, Color fallback)
	{
		if (gradient == null) return fallback;
		try { return gradient.GetColor(0); } catch { return fallback; }
	}

	private static Color WithAlpha(Color color, float alpha) { color.a = alpha; return color; }

	private static string StripRichText(string value)
	{
		if (string.IsNullOrEmpty(value)) return string.Empty;
		StringBuilder builder = new StringBuilder(value.Length);
		bool insideTag = false;
		foreach (char character in value)
		{
			if (character == '<') { insideTag = true; continue; }
			if (character == '>') { insideTag = false; continue; }
			if (!insideTag) builder.Append(character);
		}
		return builder.ToString();
	}
}