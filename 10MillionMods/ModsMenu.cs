using System;
using System.Collections;
using System.IO;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _10MillionMods;

public class ModsMenu : MonoBehaviour
{
    private const float MainMenuButtonStep = 40f;
    private const float PauseMenuButtonStep = 41f;

    private const float RowWidthFactor = 1.67f;

    private const int FirstRowOffset = 2;

    private const int FramesUntilScaleDoesntChangeAnymore = 5;

    private const string MapDialogTitle = "Choose map image";
    private const string MapDialogFilter = "PNG image\0*.png\0\0";

    private class Section
    {
        public GameObject Panel;
        public GameObject Template;
        public Transform Rows;
        public GameObject[] HiddenWhileOpen;
        public float Step;
        public bool IsPause;
    }

    private static bool _confirmMineAll;

    private Section _mainSection;
    private Section _pauseSection;

    private MainMenuManager _mainBuiltFor;
    private PauseManager _pauseBuiltFor;

    private void Update()
    {
        CloseOnEscape(_mainSection);
        CloseOnEscape(_pauseSection);

        var mainMenu = MainMenuManager.Instance;
        if (mainMenu && mainMenu != _mainBuiltFor)
        {
            _mainBuiltFor = mainMenu;
            _mainSection = BuildMainMenuSection(mainMenu);
        }

        var pauseMenu = PauseManager.Instance;
        if (pauseMenu && pauseMenu != _pauseBuiltFor)
        {
            _pauseBuiltFor = pauseMenu;
            _pauseSection = BuildPauseMenuSection(pauseMenu);
        }
    }

    private static void CloseOnEscape(Section section)
    {
        if (section != null && section.Panel && section.Panel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            Show(section, false);
        }
    }

    private Section BuildMainMenuSection(MainMenuManager menu)
    {
        var buttons = menu.mainMenuCanvas.transform.Find("- Main Menu -/Menu Buttons");
        return Build(
            buttons,
            menu.settingsMenu,
            MainMenuButtonStep,
            new[] { menu.title, menu.mainMenu, menu.versionNumber },
            false,
            "Credits Button",
            "Quit Button");
    }

    private Section BuildPauseMenuSection(PauseManager menu)
    {
        var buttons = GetPrivateField<GameObject>(menu, "pauseMenuButtons");
        var settings = GetPrivateField<GameObject>(menu, "settingsMenu");
        return Build(
            buttons.transform,
            settings,
            PauseMenuButtonStep,
            new[] { buttons },
            true,
            "Save Button (1)",
            "Quit Save Button");
    }

    private static T GetPrivateField<T>(object instance, string name)
    {
        return (T) AccessTools.Field(instance.GetType(), name).GetValue(instance);
    }

    /// <summary>
    /// Adds a "Mods" button below the game's Settings button (pushing the buttons below it down)
    /// and a Mods panel that is a copy of the game's settings menu.
    /// </summary>
    private Section Build(
        Transform buttons,
        GameObject settingsMenu,
        float step,
        GameObject[] hiddenWhileOpen,
        bool isPause,
        params string[] buttonsToPushDown)
    {
        var section = new Section
        {
            Template = buttons.Find("Settings Button").gameObject,
            HiddenWhileOpen = hiddenWhileOpen,
            Step = step,
            IsPause = isPause,
        };

        foreach (var buttonName in buttonsToPushDown)
        {
            ((RectTransform) buttons.Find(buttonName)).anchoredPosition += Vector2.down * step;
        }

        var modsButton = MakeButton(section.Template, buttons, "Mods", () => Show(section, true));
        ((RectTransform) modsButton.transform).anchoredPosition += Vector2.down * step;
        StartCoroutine(MatchScale(modsButton, section.Template));

        section.Panel = CreatePanel(settingsMenu, section);
        section.Rows = CreateRowsContainer(section.Panel.transform);
        AddRows(section);
        return section;
    }

    private static GameObject CreatePanel(GameObject settingsMenu, Section section)
    {
        var panel = Instantiate(settingsMenu, settingsMenu.transform.parent);
        panel.name = "Mods Menu";

        foreach (var script in panel.GetComponents<MonoBehaviour>())
        {
            // The panel's own canvas needs its raycaster to receive clicks.
            if (!(script is GraphicRaycaster))
            {
                Destroy(script);
            }
        }

        // Keep only the title, the back button and the dark backdrop.
        foreach (Transform child in panel.transform)
        {
            // Some objects are literally named with quotes, e.g. "Settings".
            var childName = child.name.Trim('"');
            if (childName == "Settings")
            {
                SetText(child.gameObject, "Mods");
            }
            else if (childName == "Back Button")
            {
                SetOnClick(child.GetComponent<Button>(), () => Show(section, false));
            }
            else if (childName != "Dark Shade")
            {
                Destroy(child.gameObject);
            }
        }

        return panel;
    }

    private static Transform CreateRowsContainer(Transform panel)
    {
        var rows = new GameObject("Rows", typeof(RectTransform)).GetComponent<RectTransform>();
        rows.SetParent(panel, false);
        return rows;
    }

    private void AddRows(Section section)
    {
        AddToggleRow(section, "Infinite skills", () => Plugin.InfiniteSkills, () => Plugin.InfiniteSkills ^= true);
        AddToggleRow(section, "Infinite pixels", () => Plugin.InfinitePixels, () => Plugin.InfinitePixels ^= true);
        AddToggleRow(section, "Infinite silver pixels", () => Plugin.InfiniteSilver, () => Plugin.InfiniteSilver ^= true);
        AddToggleRow(section, "Custom map", () => Plugin.CustomMap, () => Plugin.CustomMap ^= true);
        AddRow(section, () => $"Map file: {Path.GetFileName(Plugin.MapPath())} (browse)", BrowseForMap);
        AddToggleRow(section, "Always pierce", () => Plugin.AlwaysPierce, () => Plugin.AlwaysPierce ^= true);
        AddToggleRow(section, "Dog mode", () => Plugin.DogMode, () => Plugin.DogMode ^= true);
        if (section.IsPause)
        {
            AddRow(section, () => _confirmMineAll ? "Sure? Click to confirm" : "Mine all pixels", () =>
            {
                Plugin.Logger.LogInfo($"Mine all clicked, confirm pending: {_confirmMineAll}");
                if (!_confirmMineAll)
                {
                    _confirmMineAll = true;
                    return;
                }

                _confirmMineAll = false;
                MineAllPixels();
            });
        }

        AddRow(section, () => "Back", () => Show(section, false));
    }

    private static string _seedText;

    private static bool IsOpen(Section section) => section != null && section.Panel && section.Panel.activeSelf;

    // Small seed box in the top left corner, drawn with IMGUI. Only shown while the Mods panel is open.
    private void OnGUI()
    {
        if (!IsOpen(_mainSection) && !IsOpen(_pauseSection)) return;

        _seedText ??= Plugin.SeedSetting.Value == 0 ? "" : Plugin.SeedSetting.Value.ToString();

        GUI.Label(new Rect(10, 8, 260, 20), "World seed (empty = random)");
        var typed = GUI.TextField(new Rect(10, 28, 260, 22), _seedText, 10);
        var digits = new System.Text.StringBuilder();
        foreach (var c in typed)
        {
            if (char.IsDigit(c) || (c == '-' && digits.Length == 0)) digits.Append(c);
        }

        _seedText = digits.ToString();
        Plugin.SeedSetting.Value = int.TryParse(_seedText, out var seed) ? seed : 0;
    }

    private static void AddToggleRow(Section section, string name, Func<bool> isOn, Action toggle)
    {
        AddRow(section, () => $"{name}: {(isOn() ? "ON" : "OFF")}", toggle);
    }

    private static void AddRow(Section section, Func<string> label, Action onClick)
    {
        var button = MakeButton(section.Template, section.Rows, label(), null);

        // The Rows container already carries the template's on-screen scale.
        button.transform.localScale = Vector3.one;

        var templateSize = ((RectTransform) section.Template.transform).sizeDelta;
        ((RectTransform) button.transform).sizeDelta = new Vector2(templateSize.x * RowWidthFactor, templateSize.y);

        SetOnClick(button.GetComponent<Button>(), () =>
        {
            onClick();
            SetText(button, label());
        });
    }

    /// <summary>
    /// After leaving a save the game plays its intro animation on the menu buttons, so the Settings button is still
    /// at scale 0 when we copy it. Wait until its scale has settled, then give the copy the same scale.
    /// </summary>
    private static IEnumerator MatchScale(GameObject copy, GameObject original)
    {
        var lastScale = -1f;
        var stableFrames = 0;
        while (copy && original && stableFrames < FramesUntilScaleDoesntChangeAnymore)
        {
            var scale = original.transform.localScale.x;
            var isSettled = scale > 0 && Mathf.Approximately(scale, lastScale);
            stableFrames = isSettled ? stableFrames + 1 : 0;
            lastScale = scale;
            yield return null;
        }

        if (copy && original)
        {
            copy.transform.localScale = original.transform.localScale;
        }
    }

    private static GameObject MakeButton(GameObject template, Transform parent, string text, UnityAction onClick)
    {
        var copy = Instantiate(template, parent);
        SetText(copy, text);
        SetOnClick(copy.GetComponent<Button>(), onClick);
        return copy;
    }

    private static void SetOnClick(Button button, UnityAction onClick)
    {
        // Disable the listeners copied from the template button.
        for (var i = 0; i < button.onClick.GetPersistentEventCount(); i++)
        {
            button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
        }

        if (onClick != null)
        {
            button.onClick.AddListener(onClick);
        }
    }

    private static void SetText(GameObject parent, string text)
    {
        var label = parent.GetComponentInChildren<TMP_Text>();
        if (label == null)
        {
            parent.GetComponentInChildren<Text>().text = text;
            return;
        }

        foreach (var script in label.GetComponents<MonoBehaviour>())
        {
            // The game's localisation script would overwrite our text.
            if (!(script is TMP_Text))
            {
                Destroy(script);
            }
        }

        label.text = text;
    }

    private static void MineAllPixels()
    {
        var world = WorldManager.Instance;
        if (!world || world.worldTiles == null) return;

        var size = world.worldSize;
        var count = 0;
        for (var x = 0; x < size; x++)
        {
            for (var y = 0; y < size; y++)
            {
                var type = world.worldTiles[x, y].type;
                // 0 = empty, 1000 = indestructible (white).
                if (type == 0 || type == 1000) continue;
                world.BreakTile(x, y);
                count++;
            }
        }

        Plugin.Logger.LogInfo($"Mined {count} pixels");
    }

    private static void Show(Section section, bool open)
    {
        // Reset any pending confirmation when the panel is opened or closed.
        _confirmMineAll = false;

        foreach (var hidden in section.HiddenWhileOpen)
        {
            hidden.SetActive(!open);
        }

        section.Panel.SetActive(open);
        if (open)
        {
            LayoutRows(section);
        }
    }
    private static void LayoutRows(Section section)
    {
        var scale = section.Template.transform.lossyScale / section.Panel.transform.lossyScale.x;
        section.Rows.localScale = new Vector3(scale.x, scale.y, 1);

        var spacing = section.Step / section.Template.transform.localScale.y;
        for (var i = 0; i < section.Rows.childCount; i++)
        {
            var row = (RectTransform) section.Rows.GetChild(i);
            row.anchoredPosition = new Vector2(0, (FirstRowOffset - i) * spacing);
        }
    }

    private static void BrowseForMap()
    {
        var path = NativeFileDialog.Open(MapDialogTitle, MapDialogFilter, out var errorCode);
        if (path != null)
        {
            Plugin.MapPathSetting.Value = path;
        }
        else
        {
            Plugin.Logger.LogInfo($"File dialog closed, error code {errorCode}");
        }
    }
}
