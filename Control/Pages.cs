using CommunityToolkit.Maui.Markup;
using Microsoft.Maui.Controls;

namespace Repro;

// The same getter as in Gap, written directly in the constructor. It has to fail the build.

class HeaderPage : ContentPage
{
	public HeaderPage(PersonViewModel person)
	{
		BindingContext = person;
		Content = new VerticalStackLayout
		{
			new Label().Bind(Label.TextProperty, static (CompanyViewModel company) => company.Name)
		};
	}
}
