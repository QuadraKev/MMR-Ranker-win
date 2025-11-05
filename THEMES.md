# Theme System Documentation

The Elo Ranking System now has three built-in themes with proper styling for all UI elements.

---

## Available Themes

### 1. Dark Theme (Default)
**Activation:** Settings → Theme → Dark

**Colors:**
- Background: `#1E1E1E` (Dark Gray)
- Panel: `#2D2D30` (Slightly Lighter Gray)
- Border: `#3F3F46` (Border Gray)
- Text: `#FFFFFF` (White)
- Buttons: `#3E3E42` (Button Gray)
- Button Hover: `#505050` (Lighter on hover)
- Menu Highlight: `#3E3E40`

**Best for:** General use, easy on the eyes

---

### 2. Light Theme
**Activation:** Settings → Theme → Light

**Colors:**
- Background: `#F0F0F0` (Light Gray)
- Panel: `#FFFFFF` (Pure White)
- Border: `#C8C8C8` (Gray Border)
- Text: `#000000` (Black)
- Buttons: `#E1E1E1` (Light Button)
- Button Hover: `#D2D2D2` (Slightly Darker on hover)
- Menu Highlight: `#E6E6E6`

**Best for:** Bright environments, high contrast

---

### 3. OLED Black Theme ⭐ NEW!
**Activation:** Settings → Theme → OLED Black

**Colors:**
- Background: `#000000` (Pure Black)
- Panel: `#121212` (Very Dark Gray)
- Border: `#282828` (Dark Border)
- Text: `#FFFFFF` (White)
- Buttons: `#202020` (Dark Button)
- Button Hover: `#323232` (Lighter on hover)
- Menu Highlight: `#282828`

**Best for:** 
- OLED displays (saves battery, no backlight bleed)
- Very dark environments
- Minimal eye strain in darkness

---

## What Was Fixed

### Theme Application Issues ✅

**Problem:** Menu items and some controls weren't respecting theme changes.

**Solution:**
1. Changed all `StaticResource` to `DynamicResource` - allows runtime theme updates
2. Added comprehensive `MenuItem` style with proper template
3. Added `Menu` and `Separator` styles
4. Created `UpdateTheme()` methods for all view controls
5. Fixed foreground/background inheritance

### Before vs After

**Before (Broken):**
- Menu dropdowns: Dark background in Light theme ❌
- Menu text: White in Light theme (unreadable) ❌
- Some elements: Didn't update when switching themes ❌

**After (Fixed):**
- Menu dropdowns: Match current theme ✅
- Menu text: Correct color for each theme ✅
- All elements: Update instantly when switching ✅

---

## Theme Persistence

Themes are saved in `program_settings.json`:

```json
{
  "Theme": "OLED",
  "GoogleApiKey": null,
  "GoogleCxId": null,
  "WindowWidth": 1200,
  "WindowHeight": 800,
  "WindowMaximized": false
}
```

The selected theme is automatically restored on next launch.

---

## How Themes Work

### 1. Resource Brushes
All colors are defined as dynamic resources in `MainWindow.xaml`:

```xml
<SolidColorBrush x:Key="BackgroundBrush" Color="#1E1E1E"/>
<SolidColorBrush x:Key="PanelBrush" Color="#2D2D30"/>
<SolidColorBrush x:Key="TextBrush" Color="#FFFFFF"/>
<!-- etc -->
```

### 2. DynamicResource Binding
Controls reference these brushes dynamically:

```xml
<Menu Background="{DynamicResource PanelBrush}"
      Foreground="{DynamicResource TextBrush}">
```

### 3. Theme Switching
When you select a theme, the code updates all brush resources:

```csharp
Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(0, 0, 0));
Resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
// etc...
```

### 4. Propagation
All controls using `DynamicResource` automatically update to the new colors!

---

## Customizing Themes

Want to create your own theme or adjust colors?

### Option 1: Edit the Code

In `MainWindow.xaml.cs`, add a new theme to the `ApplyTheme` method:

```csharp
else if (theme == "MyCustomTheme")
{
    Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(50, 20, 80)); // Purple
    Resources["PanelBrush"] = new SolidColorBrush(Color.FromRgb(70, 40, 100));
    Resources["BorderBrush"] = new SolidColorBrush(Color.FromRgb(100, 60, 120));
    Resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
    Resources["ButtonBrush"] = new SolidColorBrush(Color.FromRgb(90, 50, 110));
    Resources["ButtonHoverBrush"] = new SolidColorBrush(Color.FromRgb(110, 70, 130));
    Resources["MenuHighlightBrush"] = new SolidColorBrush(Color.FromRgb(100, 60, 120));
}
```

Then add a menu item in `MainWindow.xaml`:

```xml
<MenuItem Header="My Custom Theme" Click="ThemeCustom_Click"/>
```

And create the click handler:

```csharp
private void ThemeCustom_Click(object sender, RoutedEventArgs e)
{
    ApplyTheme("MyCustomTheme");
    settingsManager.Settings.Theme = "MyCustomTheme";
    settingsManager.SaveSettings();
}
```

### Option 2: Modify Existing Themes

Simply change the RGB values in the `ApplyTheme` method for your preferred theme.

---

## Color Reference

### Theme Color Requirements

Each theme needs these 7 brush resources:

| Resource | Purpose | Example (Dark) |
|----------|---------|----------------|
| `BackgroundBrush` | Main window background | `#1E1E1E` |
| `PanelBrush` | Panels, menus, tabs | `#2D2D30` |
| `BorderBrush` | Borders, separators | `#3F3F46` |
| `TextBrush` | All text | `#FFFFFF` |
| `ButtonBrush` | Button background | `#3E3E42` |
| `ButtonHoverBrush` | Button hover state | `#505050` |
| `MenuHighlightBrush` | Menu item highlight | `#3E3E40` |

Plus the static `AccentBrush` for primary actions: `#007ACC` (blue)

---

## Affected Elements

These UI elements respect the theme:

✅ Menu bar and all menu items  
✅ Menu dropdowns and submenus  
✅ Status bar  
✅ Tab headers  
✅ All buttons (primary and secondary)  
✅ Text labels  
✅ Progress bars  
✅ DataGrid (Rankings table)  
✅ TextBox (Console)  
✅ Borders and separators  
✅ All dialog windows  

Everything updates instantly when you switch themes!

---

## Tips

### For OLED Displays
- Use "OLED Black" theme to:
  - Save battery on OLED screens
  - Reduce burn-in risk
  - Minimize eye strain in darkness
  - Eliminate backlight bleed

### For Bright Environments
- Use "Light" theme for:
  - Daylight use
  - Well-lit offices
  - Better readability in sunlight

### For General Use
- Use "Dark" theme for:
  - Default experience
  - Balanced contrast
  - Most environments

---

## Troubleshooting

**Q: Theme isn't applying to a specific control?**  
A: Make sure it uses `DynamicResource` instead of `StaticResource` or hardcoded colors.

**Q: Theme resets on restart?**  
A: Check that `program_settings.json` has write permissions.

**Q: Want more themes?**  
A: Follow the "Customizing Themes" section above to add your own!

---

**Enjoy your perfectly-themed Elo Ranking System!** 🎨
