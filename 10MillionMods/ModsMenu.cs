using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace _10MillionMods;

public class ModsMenu : MonoBehaviour
{
    private GameObject _panel;
    private GameObject _buttonTemplate;
    private Transform _rowsParent;
    private MainMenuManager _builtFor;

    private void Update()
    {
        if (_panel && _panel.activeSelf && Input.GetKeyDown(KeyCode.Escape)) Close();
        var menu = MainMenuManager.Instance;
        if (!menu || menu == _builtFor) return;
        _builtFor = menu;
        Build();
    }

    // ReSharper disable Unity.PerformanceAnalysis
    private void Build()
    {
        var buttons = MainMenuManager.Instance.mainMenuCanvas.transform.Find("- Main Menu -/Menu Buttons");
        var settingsButton = buttons.Find("Settings Button");
        _buttonTemplate = settingsButton.gameObject;
        foreach (var name in new[] {"Credits Button", "Quit Button"})
        {
            ((RectTransform) buttons.Find(name)).anchoredPosition += Vector2.down * 40;
        }
        var modsButton = MakeButton(settingsButton.gameObject, buttons, "Mods", Open);
        ((RectTransform) modsButton.transform).anchoredPosition += Vector2.down * 40;

        _panel = Instantiate(MainMenuManager.Instance.settingsMenu, MainMenuManager.Instance.settingsMenu.transform.parent);
        _panel.name = "Mods Menu";

        foreach (var script in _panel.GetComponents<MonoBehaviour>())
        {
            if (!(script is GraphicRaycaster)) Destroy(script);
        }
        foreach (Transform child in _panel.transform)
        {
            var name = child.name.Trim('"');
            if (name == "Settings") SetText(child.gameObject, "Mods");
            else if (name == "Back Button") SetOnClick(child.GetComponent<Button>(), Close);
            else if (name != "Dark Shade") Destroy(child.gameObject);
        }

        var rows = new GameObject("Rows", typeof(RectTransform)).GetComponent<RectTransform>();
        rows.SetParent(_panel.transform, false);
        _rowsParent = rows;

        AddRow(0, () => "Infinite skills: " + OnOff(Plugin.InfiniteSkills), () => Plugin.InfiniteSkills ^= true);
        AddRow(1, () => "Infinite pixels: " + OnOff(Plugin.InfinitePixels), () => Plugin.InfinitePixels ^= true);
        AddRow(2, () => "Infinite silver pixels: " + OnOff(Plugin.InfiniteSilver), () => Plugin.InfiniteSilver ^= true);
        AddRow(3, () => "Custom map: " + OnOff(Plugin.CustomMap), () => Plugin.CustomMap ^= true);
        AddRow(4, () => "Map file: " + Path.GetFileName(Plugin.MapPath()) + " (browse)", Browse);
        AddRow(5, () => "Dog mode: " + OnOff(Plugin.DogMode), () => Plugin.DogMode ^= true);
        AddRow(6, () => "Seed:      ", () => { }); // the text field is drawn over this row in OnGUI
        AddRow(7, () => "Back", Close);
    }

    private void AddRow(int index, Func<string> label, Action click)
    {
        var button = MakeButton(_buttonTemplate, _rowsParent, label(), null);
        ((RectTransform) button.transform).sizeDelta = new Vector2(300, 37);
        SetOnClick(button.GetComponent<Button>(), () =>
        {
            click();
            SetText(button, label());
        });
    }

    private static GameObject MakeButton(GameObject template, Transform parent, string text, UnityAction click)
    {
        var copy = Instantiate(template, parent);
        SetText(copy, text);
        SetOnClick(copy.GetComponent<Button>(), click);
        return copy;
    }

    private static void SetOnClick(Button button, UnityAction click)
    {
        for (var i = 0; i < button.onClick.GetPersistentEventCount(); i++)
        {
            button.onClick.SetPersistentListenerState(i, UnityEventCallState.Off);
        }
        if (click != null) button.onClick.AddListener(click);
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
            if (!(script is TMP_Text)) Destroy(script); // the game's localisation script would overwrite our text
        }
        label.text = text;
    }

    private static string OnOff(bool value) => value ? "ON" : "OFF";

    private void OnGUI()
    {
        if (!_panel || !_panel.activeSelf || _rowsParent.childCount < 7) return;
        var corners = new Vector3[4];
        ((RectTransform) _rowsParent.GetChild(6)).GetWorldCorners(corners);
        var left = corners[0].x;
        var right = corners[2].x;
        var rect = new Rect(left + (right - left) * 0.62f, Screen.height - corners[1].y + 4, (right - left) * 0.36f, corners[1].y - corners[0].y - 8);
        GUI.skin.textField.fontSize = Mathf.Max(12, (int) (rect.height * 0.55f));
        GUI.skin.textField.alignment = TextAnchor.MiddleCenter;
        Plugin.SeedSetting.Value = GUI.TextField(rect, Plugin.SeedSetting.Value, 32);
    }

    private void Open() => Show(true);

    private void Close() => Show(false);

    private void Show(bool open)
    {
        MainMenuManager.Instance.title.SetActive(!open);
        MainMenuManager.Instance.mainMenu.SetActive(!open);
        MainMenuManager.Instance.versionNumber.SetActive(!open);
        _panel.SetActive(open);
        if (open) LayoutRows();
    }

    private void LayoutRows()
    {
        var scale = _buttonTemplate.transform.lossyScale / _panel.transform.lossyScale.x;
        _rowsParent.localScale = new Vector3(scale.x, scale.y, 1);
        for (var i = 0; i < _rowsParent.childCount; i++)
        {
            ((RectTransform) _rowsParent.GetChild(i)).anchoredPosition = new Vector2(0, 80 - i * 40); // 40 apart: the same spacing as the main menu buttons
        }
    }

    private void Browse()
    {
        var file = Marshal.AllocHGlobal(2048); // 1024 chars
        var filter = Marshal.StringToHGlobalUni("PNG image\0*.png\0\0");
        var title = Marshal.StringToHGlobalUni("Choose map image");
        for (var i = 0; i < 2048; i++) Marshal.WriteByte(file, i, 0);
        var ofn = new OpenFileName
        {
            structSize = Marshal.SizeOf(typeof(OpenFileName)),
            owner = GetActiveWindow(),
            filter = filter,
            file = file,
            maxFile = 1024,
            title = title,
            flags = 0x1000 | 0x800 | 0x8, // file must exist, path must exist, keep working directory
        };
        if (GetOpenFileName(ref ofn)) Plugin.MapPathSetting.Value = Marshal.PtrToStringUni(file);
        else Plugin.Logger.LogInfo($"File dialog closed, error code {CommDlgExtendedError()}");
        Marshal.FreeHGlobal(file);
        Marshal.FreeHGlobal(filter);
        Marshal.FreeHGlobal(title);
    }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode)]
    private static extern bool GetOpenFileName(ref OpenFileName ofn);

    [DllImport("comdlg32.dll")]
    private static extern int CommDlgExtendedError();

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [StructLayout(LayoutKind.Sequential)]
    private struct OpenFileName
    {
        public int structSize;
        public IntPtr owner, instance, filter, customFilter;
        public int maxCustomFilter, filterIndex;
        public IntPtr file;
        public int maxFile;
        public IntPtr fileTitle;
        public int maxFileTitle;
        public IntPtr initialDir, title;
        public int flags;
        public short fileOffset, fileExtension;
        public IntPtr defExt, customData, hook, templateName, reserved;
        public int reserved2, flagsEx;
    }
}
