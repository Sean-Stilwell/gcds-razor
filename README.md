# GCDS Wrapper for Blazor

![Main package NuGet Version](https://img.shields.io/nuget/v/GcdsWrapper.Blazor)
![Main package NuGet Downloads](https://img.shields.io/nuget/dt/GcdsWrapper.Blazor)
![Main package GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/Sean-Stilwell/gcds-razor/.github%2Fworkflows%2Fci.yml)

Thin, idiomatic Blazor wrappers for the official [GC Design System (GCDS) components](https://design-system.canada.ca/en/). The library maps Razor parameters and events to the upstream web components; it does not reimplement their markup or styles.

This version targets **.NET 10** and pins `@gcds-core/components` **1.8.0**.

The repository also contains `GcdsWrapper.Blazor.Markdown`, an independently versioned package that renders Markdown using these wrappers and accessible semantic HTML.

## What is included

- A Blazor component for every custom element in the pinned GCDS release
- Typed parameters for commonly used GCDS attributes, with unmatched attributes passed through
- `EditForm` integration, two-way binding, and validation for GCDS form controls
- Blazor callbacks for GCDS custom events
- Automatic, idempotent loading of the pinned GCDS stylesheet and JavaScript module
- A bilingual interactive documentation site in `GcdsWrapper.Demo`

Available wrappers include:

`GcdsAlert`, `GcdsBreadcrumbs`, `GcdsBreadcrumbsItem`, `GcdsButton`, `GcdsCard`, `GcdsCheckboxes`, `GcdsContainer`, `GcdsDateInput`, `GcdsDateModified`, `GcdsDetails`, `GcdsErrorMessage`, `GcdsErrorSummary`, `GcdsFieldset`, `GcdsFileUploader`, `GcdsFooter`, `GcdsGrid`, `GcdsGridCol`, `GcdsHeader`, `GcdsHeading`, `GcdsHint`, `GcdsIcon`, `GcdsInput`, `GcdsLabel`, `GcdsLangToggle`, `GcdsLink`, `GcdsNavGroup`, `GcdsNavLink`, `GcdsNotice`, `GcdsPagination`, `GcdsRadios`, `GcdsSearch`, `GcdsSelect`, `GcdsSideNav`, `GcdsSignature`, `GcdsSrOnly`, `GcdsStepper`, `GcdsTable`, `GcdsTag`, `GcdsText`, `GcdsTextarea`, `GcdsTopNav`, and `GcdsTopicMenu`.

## Installation

Install the package from NuGet:

```shell
dotnet add YourApp/YourApp.csproj package GcdsWrapper.Blazor
```

When developing against this repository, reference the library project directly instead:

```shell
dotnet add YourApp/YourApp.csproj reference GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj
```

Add the namespace to your app's `_Imports.razor`:

```razor
@using GcdsWrapper.Blazor
```

Render `GcdsAssets` once near the root of the app, such as in `App.razor`:

```razor
<GcdsAssets />
```

`GcdsAssets` loads the official stylesheet and ES module from the GCDS CDN. Loading is idempotent, so duplicate instances do not add duplicate assets.

## Basic usage

Component parameters use PascalCase and are emitted as the corresponding kebab-case GCDS attributes. For example, `CardTitleTag` becomes `card-title-tag`.

```razor
<GcdsAlert Heading="Service update" AlertRole="info">
    Scheduled maintenance begins at 8 p.m.
</GcdsAlert>

<GcdsCard CardTitle="GC application guide"
          CardTitleTag="h2"
          Href="/guide"
          Description="Learn how to submit an application.">
    <span slot="title"><abbr title="Government of Canada">GC</abbr> application guide</span>
</GcdsCard>

<GcdsBreadcrumbs>
    <GcdsBreadcrumbsItem Href="/">Home</GcdsBreadcrumbsItem>
    <GcdsBreadcrumbsItem Href="/services">Services</GcdsBreadcrumbsItem>
</GcdsBreadcrumbs>
```

Use `AdditionalAttributes` for native attributes or upstream GCDS attributes that do not yet have a typed parameter.
Named slots can be supplied as child markup. The card's `title` slot accepts rich content while `CardTitle` provides its text fallback.

## Forms and validation

The form wrappers derive from Blazor's `InputBase<TValue>`, so they support `@bind-Value`, `EditContext` field notifications, data-annotation validation, and GCDS validation events.

- `GcdsInput`, `GcdsSelect`, `GcdsTextarea`, `GcdsRadios`, `GcdsDateInput`, and `GcdsSearch` bind to `string?`.
- `GcdsCheckboxes` and `GcdsFileUploader` bind to `string[]?`.

`GcdsDateInput.Autocomplete` supports the upstream `on`, `off`, `bday`, and `cc-exp` values.

```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />

    <GcdsInput Id="email"
               Name="email"
               Label="Email address"
               Type="GcdsInputType.Email"
               Required
               @bind-Value="model.Email" />

    <GcdsSelect Id="province"
                Name="province"
                Label="Province"
                DefaultValue="Select a province"
                @bind-Value="model.Province">
        <option value="on">Ontario</option>
        <option value="qc">Quebec</option>
    </GcdsSelect>

    <GcdsTextarea Id="summary"
                  Name="summary"
                  Label="Summary"
                  Required
                  @bind-Value="model.Summary" />

    <GcdsDateInput Name="birth-date"
                   Legend="Birth date"
                   Autocomplete="bday"
                   @bind-Value="model.BirthDate" />

    <GcdsButton Type="GcdsButtonType.Submit">Save</GcdsButton>
</EditForm>
```

Checkbox, radio, and autocomplete data can be supplied with `GcdsCheckboxOption`, `GcdsRadioOption`, and `GcdsSuggestionOption`. Structured properties such as options, table columns, and table data also accept the JSON string supported by GCDS or a serializable .NET object.

## Events

Wrappers expose supported custom events as Blazor callbacks, including `OnBlur`, `OnChange`, `OnClick`, `OnDismiss`, `OnFocus`, `OnInput`, `OnRemoveFile`, `OnSubmit`, `OnTableStateChange`, and validation callbacks. General wrapper events use `GcdsEventArgs`, whose detail can be deserialized to a .NET type.

```razor
<GcdsAlert Heading="Saved" OnDismiss="HandleDismiss">
    Changes saved.
</GcdsAlert>

@code {
    private void HandleDismiss(GcdsEventArgs args)
    {
        // args.Name is "gcdsDismiss".
        // Use args.GetDetail<T>() when the event includes detail.
    }
}
```

Form wrappers provide strongly typed value callbacks where applicable, such as `OnInput`, `OnChange`, `OnSubmit`, and `OnSuggestionSelected`.

## Interactive documentation

Run the bilingual WebAssembly documentation site:

```shell
dotnet run --project GcdsWrapper.Demo/GcdsWrapper.Demo.csproj
```

Open `/en/components` or `/fr/composants`. Each component page provides a live example, Razor usage, reflected parameter metadata, supported events, and a link to the matching official GCDS guidance.

The Markdown package is documented at `/en/markdown` and `/fr/markdown`.

## Markdown package

![Markdown package NuGet Version](https://img.shields.io/nuget/v/GcdsWrapper.Blazor.Markdown)
![Markdown package NuGet Downloads](https://img.shields.io/nuget/dt/GcdsWrapper.Blazor.Markdown)
![Markdown package GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/Sean-Stilwell/gcds-razor/.github%2Fworkflows%2Fmarkdown-ci.yml)

Install the optional Markdown renderer separately:

```shell
dotnet add YourApp/YourApp.csproj package GcdsWrapper.Blazor.Markdown
```

Add `@using GcdsWrapper.Blazor.Markdown` to `_Imports.razor`, continue rendering `<GcdsAssets />` once, and pass Markdown text to the component:

```razor
<GcdsMarkdown Value="@markdown" HeadingLevelOffset="1" />

@code {
    private const string markdown = """
        # Service guide

        Read the **application instructions** before [starting](/apply).
        """;
}
```

Raw HTML is ignored unless `AllowHtml` is explicitly enabled. Enabled HTML is not sanitized and must only come from a completely trusted source.

## Agent skill

This repository includes a portable [Agent Skills](https://agentskills.io/) skill for AI coding agents working in applications that consume either NuGet package. It covers installation, configuration, component and form usage, Markdown rendering, troubleshooting, upgrades, and application review.

Install it into the current project with GitHub CLI, selecting the agent you use:

```shell
gh skill install Sean-Stilwell/gcds-razor gcds-wrapper-blazor --agent codex --scope project
gh skill install Sean-Stilwell/gcds-razor gcds-wrapper-blazor --agent github-copilot --scope project
gh skill install Sean-Stilwell/gcds-razor gcds-wrapper-blazor --agent claude-code --scope project
```

For a manual installation, copy the complete [`skills/gcds-wrapper-blazor`](skills/gcds-wrapper-blazor) directory into the consuming project's `.agents/skills/`, `.github/skills/`, or `.claude/skills/` directory. Keep the `gcds-wrapper-blazor` directory itself so the installed path ends with `gcds-wrapper-blazor/SKILL.md`.

## Development

```shell
dotnet restore GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj
dotnet build GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj
dotnet test --project GcdsWrapper.Blazor.Tests/GcdsWrapper.Blazor.Tests.csproj
dotnet test --project GcdsWrapper.Blazor.Markdown.Tests/GcdsWrapper.Blazor.Markdown.Tests.csproj
dotnet format GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj --verify-no-changes
```

To create and verify the release packages:

```shell
dotnet pack GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj -c Release -o artifacts
```

## Releasing

Releases are created automatically when a supported semantic version tag is pushed. Update the `<Version>` in `GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj`, commit that change, then create and push an exactly matching tag:

```shell
git tag v0.1.1
git push origin v0.1.1
```

The release workflow tests and verifies the package before publishing it to NuGet.org. After publication succeeds, it creates a GitHub Release with generated release notes and attaches the `.nupkg` and `.snupkg` files. Tags with a prerelease suffix, such as `v0.2.0-beta.1`, publish prerelease packages and are marked as prereleases on GitHub.

Markdown releases use an independent version from `GcdsWrapper.Blazor.Markdown/GcdsWrapper.Blazor.Markdown.csproj` and `markdown-v*.*.*` tags, for example:

```shell
git tag markdown-v0.1.0
git push origin markdown-v0.1.0
```

The GitHub Pages workflow publishes the static demo from the released commit after the NuGet release workflow succeeds. It can also be run manually when a documentation-only deployment is needed.

## Updating GCDS

The upstream version is centralized in `GcdsVersion.Components`. Change that constant only after reviewing the [GCDS changelog](https://github.com/cds-snc/gcds-components/blob/main/CHANGELOG.md), then build the library, run the tests, and exercise the demo against the new assets.
