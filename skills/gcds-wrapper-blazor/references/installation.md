# Installation and configuration

## Select and inspect packages

`GcdsWrapper.Blazor` is the core package. `GcdsWrapper.Blazor.Markdown` is optional and depends on the core package. Both target .NET 10 and .NET 11.

Inspect the consuming project before adding or upgrading a package:

```shell
dotnet list YourApp/YourApp.csproj package
```

Install only what the application needs:

```shell
dotnet add YourApp/YourApp.csproj package GcdsWrapper.Blazor
dotnet add YourApp/YourApp.csproj package GcdsWrapper.Blazor.Markdown
```

When reproducibility matters, use the version requested by the user or already selected by the solution's package-management policy. Do not silently upgrade either package.

## Import namespaces

Add the core namespace to the consuming project's `_Imports.razor`:

```razor
@using GcdsWrapper.Blazor
```

When using the Markdown package, also add:

```razor
@using GcdsWrapper.Blazor.Markdown
```

Prefer a scoped import in an individual `.razor` file only when that matches the application's existing organization.

## Load GCDS browser assets

Render the core asset loader once near the interactive application root:

```razor
<GcdsAssets />
```

`GcdsAssets` imports the package's `_content/GcdsWrapper.Blazor/gcdsInterop.js` module after the first interactive render. That module adds the stylesheet and ES module for the GCDS version pinned by the installed wrapper. Loading is idempotent, but one intentional instance makes ownership clear.

Check these invariants:

- The asset loader and any wrappers that need callbacks are in an interactive Blazor render subtree. `OnAfterRenderAsync` does not run during static server-side rendering.
- The app is not separately loading a different `@gcds-core/components` release. Mixed versions can produce parameter, styling, and event mismatches.
- A content security policy permits the pinned `https://cdn.design-system.canada.ca` stylesheet and module. Confirm the exact blocked resource and directive in the browser console before changing CSP.
- Network-restricted applications have an explicitly designed asset-hosting approach; do not replace the package's loader or pin a different upstream version without explaining the compatibility tradeoff.

## Upgrade deliberately

Before upgrading, record the installed wrapper versions and inspect the wrapper release notes plus the upstream GCDS changes relevant to the target release. Keep the core and Markdown dependency relationship compatible. After upgrading:

1. Restore and build the consuming application.
2. Run its component and validation tests.
3. Exercise affected pages in a browser.
4. Check for duplicate or blocked assets and JavaScript console errors.
5. Recheck parameters, events, and structured values used by the application against the installed version.

