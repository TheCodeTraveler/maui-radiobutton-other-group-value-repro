using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

ScenarioRunner.UseInlineDispatcher();

// 10.0.20 is the control for the regression: there the same page gives the right result
var isRegressedVersion = ScenarioRunner.MauiVersion >= new Version(10, 0, 30);

return ScenarioRunner.Run(args,
[
	new("regression", ShowsBug: isRegressedVersion,
	[
		new("XAML page: a list of colors with its own group, inside the size group", "view model small, red", () => ShowOrderPage(nestedOrderPage, selectedColor: "red"), "view model red, red"),
	]),
	new("bug", ShowsBug: true,
	[
		new("XAML page: a button of the 'to' group has the value selected in the 'from' group", "'to' button checked False", () => ShowTripPage(nestedTripPage, destination: "Paris"), "'to' button checked True"),
		new("C#: a checked button of another group is added to the size group", "view model small", () => GetSizeAfterAddingExtra(isExtraChecked: true), "view model wrap"),
	]),
	new("control", ShowsBug: false,
	[
		new("XAML page: the list of colors, no color selected", "view model small, null", () => ShowOrderPage(nestedOrderPage, selectedColor: null)),
		new("XAML page: the 'to' button has another value", "'to' button checked False", () => ShowTripPage(nestedTripPage, destination: "Rome")),
		new("C#: the added button of another group is not checked", "view model small", () => GetSizeAfterAddingExtra(isExtraChecked: false)),
	]),
	new("workaround", ShowsBug: false,
	[
		new("XAML page: the list of colors is next to the size group, not inside it", "view model small, red", () => ShowOrderPage(siblingOrderPage, selectedColor: "red")),
		new("XAML page: the 'to' button is next to the 'from' group, not inside it", "'to' button checked False", () => ShowTripPage(siblingTripPage, destination: "Paris")),
	]),
]);

static string ShowOrderPage(string markup, string? selectedColor)
{
	var order = new Order { Size = "small", Color = selectedColor };
	LoadPage(markup, order);
	return $"view model {order.Size ?? "null"}, {order.Color ?? "null"}";
}

static string ShowTripPage(string markup, string destination)
{
	var page = LoadPage(string.Format(markup, destination), bindingContext: null);
	var destinationButton = page.GetVisualTreeDescendants().OfType<RadioButton>().Single(button => button.GroupName is "to");
	return $"'to' button checked {destinationButton.IsChecked}";
}

static string GetSizeAfterAddingExtra(bool isExtraChecked)
{
	var order = new Order { Size = "small" };
	var sizes = new VerticalStackLayout { BindingContext = order };
	RadioButtonGroup.SetGroupName(sizes, "size");
	sizes.SetBinding(RadioButtonGroup.SelectedValueProperty, new Binding(nameof(Order.Size)));
	sizes.Add(new RadioButton { Value = "small" });
	sizes.Add(new RadioButton { Value = "wrap", GroupName = "extras", IsChecked = isExtraChecked });
	return $"view model {order.Size ?? "null"}";
}

// As in a page's constructor: InitializeComponent(), then BindingContext
static ContentPage LoadPage(string markup, object? bindingContext)
{
	var page = new ContentPage().LoadFromXaml($"""
		<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui" xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
		{markup}
		</ContentPage>
		""");
	page.BindingContext = bindingContext;
	return page;
}

sealed class Order : ViewModel
{
	string? size, color;

	public string? Size { get => size; set => Set(ref size, value); }
	public string? Color { get => color; set => Set(ref color, value); }
	public string[] Colors { get; } = ["blue", "red"];
}

partial class Program
{
	const string nestedOrderPage = """
		<VerticalStackLayout RadioButtonGroup.GroupName="size" RadioButtonGroup.SelectedValue="{Binding Size}">
			<RadioButton Content="Small" Value="small" />
			<RadioButton Content="Large" Value="large" />

			<VerticalStackLayout RadioButtonGroup.GroupName="color" RadioButtonGroup.SelectedValue="{Binding Color}"
			                     BindableLayout.ItemsSource="{Binding Colors}">
				<BindableLayout.ItemTemplate>
					<DataTemplate>
						<RadioButton Content="{Binding}" Value="{Binding}" />
					</DataTemplate>
				</BindableLayout.ItemTemplate>
			</VerticalStackLayout>
		</VerticalStackLayout>
		""";

	const string siblingOrderPage = """
		<VerticalStackLayout>
			<VerticalStackLayout RadioButtonGroup.GroupName="size" RadioButtonGroup.SelectedValue="{Binding Size}">
				<RadioButton Content="Small" Value="small" />
				<RadioButton Content="Large" Value="large" />
			</VerticalStackLayout>

			<VerticalStackLayout RadioButtonGroup.GroupName="color" RadioButtonGroup.SelectedValue="{Binding Color}"
			                     BindableLayout.ItemsSource="{Binding Colors}">
				<BindableLayout.ItemTemplate>
					<DataTemplate>
						<RadioButton Content="{Binding}" Value="{Binding}" />
					</DataTemplate>
				</BindableLayout.ItemTemplate>
			</VerticalStackLayout>
		</VerticalStackLayout>
		""";

	const string nestedTripPage = """
		<VerticalStackLayout RadioButtonGroup.GroupName="from" RadioButtonGroup.SelectedValue="Paris">
			<RadioButton Content="From Paris" Value="Paris" />
			<RadioButton Content="To {0}" Value="{0}" GroupName="to" />
		</VerticalStackLayout>
		""";

	const string siblingTripPage = """
		<VerticalStackLayout>
			<VerticalStackLayout RadioButtonGroup.GroupName="from" RadioButtonGroup.SelectedValue="Paris">
				<RadioButton Content="From Paris" Value="Paris" />
			</VerticalStackLayout>
			<RadioButton Content="To {0}" Value="{0}" GroupName="to" />
		</VerticalStackLayout>
		""";
}
