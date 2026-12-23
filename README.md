# markup-analyzer-helper-methods-repro

CommunityToolkit.Maui.Markup has two analyzer rules, `MCTM001` and `MCTM002`. They turn a typed binding that takes the wrong `BindingContext` type into a build error. They don't check a binding that a page builds in its own method or property. The app builds with no warnings, then throws `InvalidOperationException` when the page is created.

Bug report: [CommunityToolkit/Maui.Markup#597](https://github.com/CommunityToolkit/Maui.Markup/issues/597)

## Run it

```shell
git clone --recurse-submodules https://github.com/TheCodeTraveler/markup-analyzer-helper-methods-repro && cd markup-analyzer-helper-methods-repro && ./verify.sh
```

You need a .NET 11 SDK (11.0.1xx) and bash. On Windows, use Git Bash (not tested yet). You don't need a .NET MAUI workload, a device or an emulator.

## The mistake

The header's getter takes a `CompanyViewModel`. The page's `BindingContext` is a `PersonViewModel`.

```csharp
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
```

The `Gap` project does this once with a method, `CreateHeader()`, and once with a property, `Header`.

## Expected and actual

| Project | Where the getter is | Expected | Actual |
|---|---|---|---|
| `Gap` | in the page's own method or property | build error `MCTM001` | builds with 0 warnings, then throws `InvalidOperationException` |
| `Control` | directly in the constructor | build error | 1 `MCTM001` error |

`Control` shows that the analyzer is on. `verify.sh` exits with 0 only when both actual results happen. [CI](../../actions/workflows/repro.yml) runs the same script.

## The analyzer stays silent on purpose

When it can't prove the type, it reports nothing, because a false report would break the build of correct code. So this is a missing check, not a wrong report.

Here it doesn't follow a binding [from a method or property](https://github.com/CommunityToolkit/Maui.Markup/blob/211986b4d731f798389515c433184f1968e584e6/src/CommunityToolkit.Maui.Markup.Analyzers/BindingContextResolver.cs#L198-L207) to the constructor that calls it.

## Versions

- [CommunityToolkit/Maui.Markup](https://github.com/CommunityToolkit/Maui.Markup) at [`211986b`](https://github.com/CommunityToolkit/Maui.Markup/commit/211986b4d731f798389515c433184f1968e584e6) on `main`, as a submodule. The analyzer isn't in a NuGet release yet.
- `Microsoft.Maui.Controls` 11.0.20 on `net11.0` (set by Maui.Markup)
- .NET SDK 11.0.100 or a later 11.0.1xx patch (`global.json`)

To try the newest `main`: run `git submodule update --remote`, then `./verify.sh`. When the analyzer reports this mistake, `Gap` no longer builds and the script exits with 1.
