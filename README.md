# maui-radiobutton-other-group-value-repro

In .NET MAUI, a layout's `RadioButtonGroup` takes the value of a checked `RadioButton` that belongs to another group. The view model bound to `SelectedValue` is overwritten, or a button gets checked that nobody picked.

Issue: not filed yet

## Run it

```shell
dotnet run -c Release
```

It needs the .NET SDK 11.0.100 or a later 11.0 SDK (`global.json`), but no workload, device or emulator. It is a console app.

Run one scenario with `dotnet run -c Release -- bug`. The scenarios are `bug`, `control` and `workaround`. `bug` exits with 0 only when every result is wrong. The other scenarios exit with 0 only when every result is right. With no argument, all of them run.

## Expected and actual

| Scenario | Case | Expected | Actual on 10.0.130 and 11.0.20 |
|---|---|---|---|
| `bug` | Another group's checked button is added to the 'size' layout | view model small | **view model wrap** |
| `bug` | Another group's button has the selected value | 'to' button checked False | **'to' button checked True** |
| `bug` | A nested layout has its own group and a checked button | view model small | **view model red** |
| `control` | The other group's button is not checked | view model small | view model small |
| `control` | The other group's button has another value | 'to' button checked False | 'to' button checked False |
| `control` | The nested group has no checked button | view model small | view model small |
| `workaround` | Each group has its own layout, side by side (checked button) | view model small | view model small |
| `workaround` | Each group has its own layout, side by side (same value) | 'to' button checked False | 'to' button checked False |

- The button in the other group sets its own `GroupName`, or sits in a nested layout with its own group. The [docs](https://learn.microsoft.com/dotnet/maui/user-interface/controls/radiobutton) say that the button's `GroupName` takes precedence over the layout's.
- `control` is the same code without the trigger: the other button is not checked, or has another value.
- `workaround`: give each group its own layout, side by side. No layout with a group contains another group.
- The buttons are built and added in C#.

## Versions

- `Microsoft.Maui.Controls` 11.0.20 (the default) on `net11.0`
- [CI](.github/workflows/repro.yml) runs each scenario on 10.0.130 and 11.0.20
- .NET SDK 11.0.100
- Another version: `dotnet run -c Release -p:MauiVersion=10.0.130`

## Why it happens

At tag 11.0.20:

`AddRadioButton` never compares the button's group with the layout's group ([`RadioButtonGroupController.cs` L99-L115](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L99-L115)). It writes the value of a checked button to `SelectedValue`, and checks a button whose value equals `SelectedValue`. Other paths in the same class do compare the group names, for example [L47](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L47) and [L81](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L81).

## Suggested fix

Not built into .NET MAUI and not tested.

```diff
 void AddRadioButton(RadioButton radioButton)
 {
 	UpdateGroupName(radioButton, _groupName);
+
+	if (radioButton.GroupName != _groupName)
+	{
+		return;
+	}
```
