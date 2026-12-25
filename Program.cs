using Microsoft.Maui.Controls;

ScenarioRunner.UseInlineDispatcher();

return ScenarioRunner.Run(args,
[
	new("bug", ShowsBug: true,
	[
		new("Another group's checked button is added to the 'size' layout", "view model small", () => GetSizeAfterAddingExtras(isExtraChecked: true)),
		new("Another group's button has the selected value", "'to' button checked False", () => IsDestinationCheckedByItself(destination: "Paris")),
		new("A nested layout has its own group and a checked button", "view model small", () => GetSizeAfterAddingNestedGroup(isColorChecked: true)),
	]),
	new("control", ShowsBug: false,
	[
		new("The other group's button is not checked", "view model small", () => GetSizeAfterAddingExtras(isExtraChecked: false)),
		new("The other group's button has another value", "'to' button checked False", () => IsDestinationCheckedByItself(destination: "Rome")),
		new("The nested group has no checked button", "view model small", () => GetSizeAfterAddingNestedGroup(isColorChecked: false)),
	]),
	new("workaround", ShowsBug: false,
	[
		new("Each group has its own layout, side by side (checked button)", "view model small", GetSizeWithSiblingLayouts),
		new("Each group has its own layout, side by side (same value)", "'to' button checked False", IsDestinationCheckedInSiblingLayouts),
	]),
]);

static string GetSizeAfterAddingExtras(bool isExtraChecked)
{
	var order = new Order { Size = "small" };
	var sizes = CreateGroup("size", order, nameof(Order.Size));
	sizes.Add(new RadioButton { Value = "small" });
	sizes.Add(new RadioButton { Value = "large" });
	sizes.Add(new RadioButton { Value = "wrap", GroupName = "extras", IsChecked = isExtraChecked });
	return $"view model {order.Size ?? "null"}";
}

static string IsDestinationCheckedByItself(string destination)
{
	var origins = CreateGroup("from", new Order { Origin = "Paris" }, nameof(Order.Origin));
	origins.Add(new RadioButton { Value = "Paris" });
	var destinationButton = new RadioButton { Value = destination, GroupName = "to" };
	origins.Add(destinationButton);
	return $"'to' button checked {destinationButton.IsChecked}";
}

static string GetSizeAfterAddingNestedGroup(bool isColorChecked)
{
	var order = new Order { Size = "small" };
	var sizes = CreateGroup("size", order, nameof(Order.Size));
	sizes.Add(new RadioButton { Value = "small" });

	var colors = new VerticalStackLayout();
	RadioButtonGroup.SetGroupName(colors, "color");
	colors.Add(new RadioButton { Value = "red", IsChecked = isColorChecked });
	sizes.Add(colors);
	return $"view model {order.Size ?? "null"}";
}

static string GetSizeWithSiblingLayouts()
{
	var order = new Order { Size = "small" };
	var sizes = CreateGroup("size", order, nameof(Order.Size));
	var extras = CreateGroup("extras");
	_ = new VerticalStackLayout { sizes, extras };
	sizes.Add(new RadioButton { Value = "small" });
	sizes.Add(new RadioButton { Value = "large" });
	extras.Add(new RadioButton { Value = "wrap", IsChecked = true });
	return $"view model {order.Size ?? "null"}";
}

static string IsDestinationCheckedInSiblingLayouts()
{
	var origins = CreateGroup("from", new Order { Origin = "Paris" }, nameof(Order.Origin));
	var destinations = CreateGroup("to");
	_ = new VerticalStackLayout { origins, destinations };
	origins.Add(new RadioButton { Value = "Paris" });
	var destinationButton = new RadioButton { Value = "Paris" };
	destinations.Add(destinationButton);
	return $"'to' button checked {destinationButton.IsChecked}";
}

// A group built in C#, with its name and its bound SelectedValue in place before the buttons are added
static VerticalStackLayout CreateGroup(string groupName, Order? order = null, string? selectedValuePath = null)
{
	var layout = new VerticalStackLayout { BindingContext = order };
	RadioButtonGroup.SetGroupName(layout, groupName);
	if (selectedValuePath is not null)
		layout.SetBinding(RadioButtonGroup.SelectedValueProperty, new Binding(selectedValuePath));

	return layout;
}

sealed class Order : ViewModel
{
	string? size, origin;

	public string? Size { get => size; set => Set(ref size, value); }
	public string? Origin { get => origin; set => Set(ref origin, value); }
}
