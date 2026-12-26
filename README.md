# GCDS Wrapper for Blazor

![GitHub License](https://img.shields.io/github/license/Sean-Stilwell/gcds-razor)

Thin, idiomatic Blazor wrappers for the official [GC Design System (GCDS) components](https://design-system.canada.ca/en/). The library maps Razor parameters and events to the upstream web components; it does not reimplement their markup or styles.

The core and Markdown packages target **.NET 10 and .NET 11**. The wrapper pins `@gcds-core/components` **1.9.0**.

The repository also contains `GcdsWrapper.Blazor.Markdown`, an independently versioned package that renders Markdown using these wrappers and accessible semantic HTML.

`GcdsWrapper.Blazor.Templates` is an independently versioned .NET template package for starting applications with the wrapper already configured.

## Main Package (GcdsWrapper.Blazor)

![Main package NuGet Version](https://img.shields.io/nuget/v/GcdsWrapper.Blazor)
![Main package NuGet Downloads](https://img.shields.io/nuget/dt/GcdsWrapper.Blazor)
![Main package GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/Sean-Stilwell/gcds-razor/.github%2Fworkflows%2Fci.yml)

### What is included

- A Blazor component for every custom element in the pinned GCDS release
- Typed parameters for commonly used GCDS attributes, with unmatched attributes passed through
- `EditForm` integration, two-way binding, and validation for GCDS form controls
- Blazor callbacks for GCDS custom events
- Automatic, idempotent loading of the pinned GCDS stylesheet and JavaScript module
- A bilingual interactive documentation site in `GcdsWrapper.Demo`

Available wrappers include:

`GcdsAlert`, `GcdsBreadcrumbs`, `GcdsBreadcrumbsItem`, `GcdsButton`, `GcdsCard`, `GcdsCheckboxes`, `GcdsContainer`, `GcdsDateInput`, `GcdsDateModified`, `GcdsDetails`, `GcdsDialog`, `GcdsErrorMessage`, `GcdsErrorSummary`, `GcdsFieldset`, `GcdsFileUploader`, `GcdsFooter`, `GcdsGrid`, `GcdsGridCol`, `GcdsHeader`, `GcdsHeading`, `GcdsHint`, `GcdsIcon`, `GcdsInput`, `GcdsLabel`, `GcdsLangToggle`, `GcdsLink`, `GcdsNavGroup`, `GcdsNavLink`, `GcdsNotice`, `GcdsPagination`, `GcdsRadios`, `GcdsSearch`, `GcdsSelect`, `GcdsSideNav`, `GcdsSignature`, `GcdsSrOnly`, `GcdsStepper`, `GcdsTable`, `GcdsTag`, `GcdsText`, `GcdsTextarea`, `GcdsTopNav`, and `GcdsTopicMenu`.

### Installation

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

### Basic usage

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

### Forms and validation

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

### Events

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

## Basic page project template (GcdsWrapper.Blazor.Templates)

Install the template package and create a standalone Blazor WebAssembly application based on the official GCDS basic page. The default target is .NET 10.

```shell
dotnet new install GcdsWrapper.Blazor.Templates
dotnet new gcds-blazor-basic --name MyApp
cd MyApp
dotnet run
```

Choose a target explicitly with `--framework net10.0` or `--framework net11.0`. For example, use `dotnet new gcds-blazor-basic --name MyApp --framework net11.0` with the .NET 11 SDK.

The generated application has English and French pages at `/en` and `/fr`; `/` redirects to `/en`. It includes a working language toggle, localized metadata, header, search, breadcrumbs, accessible heading hierarchy, date modified, and full footer. Search URLs, breadcrumb links, footer links, content, metadata, and the date modified are intentionally marked for customization.

The template package is versioned separately from the wrapper package and pins the `GcdsWrapper.Blazor` version it was tested against. Upgrade that package reference deliberately after reviewing the wrapper and upstream GCDS release notes.

Uninstall the templates with:

```shell
dotnet new uninstall GcdsWrapper.Blazor.Templates
```

## Markdown package (GcdsWrapper.Blazor.Markdown)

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

## Interactive documentation

Run the bilingual WebAssembly documentation site on either framework. GitHub Pages uses the .NET 10 build.

```shell
dotnet run --project GcdsWrapper.Demo/GcdsWrapper.Demo.csproj -f net10.0
dotnet run --project GcdsWrapper.Demo/GcdsWrapper.Demo.csproj -f net11.0
```

Open `/en/components` or `/fr/composants`. Each component page provides a live example, Razor usage, reflected parameter metadata, supported events, and a link to the matching official GCDS guidance.

The Markdown package is documented at `/en/markdown` and `/fr/markdown`.

## Development

Install the .NET 10 and 11 SDKs for both runtimes. The .NET 11 SDK builds the repository. Each test command runs both targets by default. Append `-f net10.0` or `-f net11.0` to select one.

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
dotnet pack GcdsWrapper.Blazor.Markdown/GcdsWrapper.Blazor.Markdown.csproj -c Release -o artifacts
dotnet pack GcdsWrapper.Blazor.Templates/GcdsWrapper.Blazor.Templates.csproj -c Release -o artifacts
```

## Releasing

Publish the core package before releasing Markdown or Templates against a new core version. The template pack step pins the version from the root `version.txt` in generated applications.

Release Please maintains independent release PRs for the core, Markdown, and Templates packages. Use [Conventional Commit](https://www.conventionalcommits.org/) prefixes in commit messages, or in PR titles when squash merging:

- `fix:` proposes a patch release.
- `feat:` proposes a minor release.
- `feat!:`, `fix!:`, or a `BREAKING CHANGE:` footer proposes a major release.
- `docs:`, `test:`, and `chore:` changes do not create a release by themselves.

Changes under `GcdsWrapper.Blazor/` contribute to the core release. Changes under `GcdsWrapper.Blazor.Markdown/` and `GcdsWrapper.Blazor.Templates/` contribute to their independently versioned releases. When releasable changes reach `main`, Release Please creates or updates the applicable release PR. Review that PR and merge it after CI passes; the merge updates the project version and changelog, creates the GitHub Release, and pushes the matching `v*.*.*`, `markdown-v*.*.*`, or `templates-v*.*.*` tag.

To request a specific version instead of the version inferred from Conventional Commits, add a commit footer such as:

```text
Release-As: 1.0.0
```

The tag-triggered release workflows test and verify each package before publishing it to NuGet.org. Core and Markdown releases attach `.nupkg` and `.snupkg` files to their GitHub Releases; the content-only Templates release attaches its `.nupkg`. Manually pushed tags remain supported for exceptional or prerelease releases. The tag version must exactly match the corresponding project version; prerelease tags such as `v0.5.0-beta.1` are marked as prereleases.

Release Please uses the `RELEASE_PLEASE_TOKEN` Actions secret so its PRs and tags trigger the normal CI and publishing workflows. Configure that secret with a fine-grained personal access token limited to this repository and grant it read/write access to contents, pull requests, and issues. Repository Actions settings must also allow GitHub Actions to create pull requests.

Core releases use `v*.*.*` tags. Markdown releases use `markdown-v*.*.*` tags. Template releases use `templates-v*.*.*` tags.

The GitHub Pages workflow publishes the static demo from the released commit after the NuGet release workflow succeeds. It can also be run manually when a documentation-only deployment is needed.

## Updating GCDS

The upstream version is centralized in `GcdsVersion.Components`. Change that constant only after reviewing the [GCDS changelog](https://github.com/cds-snc/gcds-components/blob/main/CHANGELOG.md), then build the library, run the tests, and exercise the demo against the new assets.
