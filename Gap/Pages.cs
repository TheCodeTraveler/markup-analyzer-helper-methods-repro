using CommunityToolkit.Maui.Markup;
using Microsoft.Maui.Controls;

namespace Repro;

// Each page builds part of its Content in its own member, and the getter in that member can't read the page's BindingContext

class MethodHeaderPage : ContentPage
{
	public MethodHeaderPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new VerticalStackLayout
		{
			CreateHeader()
		};
	}

	Label CreateHeader() => new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name);
}

class PropertyHeaderPage : ContentPage
{
	public PropertyHeaderPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new VerticalStackLayout
		{
			Header
		};
	}

	Label Header => new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name);
}
