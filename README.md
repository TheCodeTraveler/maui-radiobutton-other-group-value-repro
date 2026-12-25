# maui-radiobutton-other-group-value-repro

In .NET MAUI, a layout's `RadioButtonGroup` takes over a `RadioButton` that belongs to another group. The view model bound to `SelectedValue` gets the other group's value, or a button gets checked that nobody picked.

Issue: https://github.com/dotnet/maui/issues/42440

## Run it

```shell
dotnet run -c Release
```

It is a console app. It needs the .NET SDK 11.0.100 or a later 11.0 SDK (`global.json`), but no workload, device or emulator.

Run one scenario with `dotnet run -c Release -- bug`. The scenarios are `regression`, `bug`, `control` and `workaround`. `regression` and `bug` exit with 0 only when every result is exactly the wrong one in the table. 10.0.20 doesn't have the regression, so there `regression` exits with 0 only when the result is right. The other scenarios exit with 0 only when every result is right. With no argument, all of them run.

## Expected and actual

| Scenario | Case | Expected | Actual on 10.0.20 | Actual on 10.0.130 and 11.0.20 |
|---|---|---|---|---|
| `regression` | XAML page: a list of colors with its own group, inside the size group | view model small, red | view model small, red | **view model red, red** |
| `bug` | XAML page: a button of the 'to' group has the value selected in the 'from' group | 'to' button checked False | **'to' button checked True** | **'to' button checked True** |
| `bug` | C#: a checked button of another group is added to the size group | view model small | **view model wrap** | **view model wrap** |
| `control` | XAML page: the list of colors, no color selected | view model small, null | view model small, null | view model small, null |
| `control` | XAML page: the 'to' button has another value | 'to' button checked False | 'to' button checked False | 'to' button checked False |
| `control` | C#: the added button of another group is not checked | view model small | view model small | view model small |
| `workaround` | XAML page: the list of colors is next to the size group, not inside it | view model small, red | view model small, red | view model small, red |
| `workaround` | XAML page: the 'to' button is next to the 'from' group, not inside it | 'to' button checked False | 'to' button checked False | 'to' button checked False |

- `regression` is a page whose view model holds the size "small" and the color "red". Showing the page changes the size to "red". It works on 10.0.20. We ran the same case on more versions: 8.0.100 to 10.0.20 are right, 10.0.30 is the first that is wrong.
- `bug` has two cases that are wrong on 10.0.20 too, and on 8.0.100.
- A button belongs to another group when it sets its own `GroupName`, or sits in a nested layout with its own group. The [docs](https://learn.microsoft.com/dotnet/maui/user-interface/controls/radiobutton#explicit-grouping-with-the-radiobuttongroupgroupname-attached-property) say that the button's `GroupName` takes precedence over the layout's.
- `control` is the same code without the trigger: the other group has no checked button, or the button has another value.
- `workaround`: put the groups next to each other, so that no layout with a group contains another group.
- The pages are loaded with `LoadFromXaml`, which stands in for `InitializeComponent()`. The `BindingContext` is set after it. We also ran the pages of `regression` and `bug` as compiled XAML (`XamlC` and `SourceGen`) on 11.0.20, with the same results.

## Versions

- `Microsoft.Maui.Controls` 11.0.20 (the default) on `net11.0`
- [CI](.github/workflows/repro.yml) runs each scenario on 10.0.20, 10.0.130 and 11.0.20
- .NET SDK 11.0.100
- Another version: `dotnet run -c Release -p:MauiVersion=10.0.130`

## Why it happens

At tag 11.0.20:

`AddRadioButton` never compares the button's group with the layout's group ([`RadioButtonGroupController.cs` L99-L115](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L99-L115)). It writes the value of a checked button to `SelectedValue`, and checks a button whose value equals `SelectedValue`. Other paths in the same class do compare the names, for example [L47](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L47) and [L81](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs#L81).

Up to 10.0.20 that ran for a button that was added to the layout itself, or that came with a nested layout. [dotnet/maui#33343](https://github.com/dotnet/maui/pull/33343) (10.0.30) made it run for every button that is added anywhere inside the layout later, such as the rows of a nested `BindableLayout`.

## Suggested fix

Leave a button alone when it belongs to another group:

```diff
+++ b/src/Controls/src/Core/RadioButton/RadioButtonGroupController.cs
@@ -100,6 +100,11 @@
 		{
 			UpdateGroupName(radioButton, _groupName);
 
+			if (radioButton.GroupName != _groupName)
+			{
+				return;
+			}
+
 			if (radioButton.IsChecked)
 			{
 				_layout.SetValue(RadioButtonGroup.SelectedValueProperty, radioButton.Value);
```

Tested by building .NET MAUI with [`proposed-fix.patch`](proposed-fix.patch), which also adds unit tests:

- With the change, every wrong result above becomes the expected one.
- The new unit tests fail without the change. With it, all of `Controls.Core.UnitTests` passes: 6,839 tests on 11.0.20 and 10,007 on `main` (c508a27).
- It was not run on a device.
- Not covered: a nested layout whose `GroupName` is bound. Buttons that are in it before the name arrives get the outer layout's name and keep it, with and without the change.
