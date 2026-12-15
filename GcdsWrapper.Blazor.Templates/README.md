# GCDS Wrapper for Blazor Templates

Project templates for creating .NET 10 Blazor applications with [`GcdsWrapper.Blazor`](https://www.nuget.org/packages/GcdsWrapper.Blazor).

## Install

```shell
dotnet new install GcdsWrapper.Blazor.Templates
```

## Create a bilingual basic page

```shell
dotnet new gcds-blazor-basic --name MyApp
cd MyApp
dotnet run
```

The generated standalone Blazor WebAssembly application provides `/en` and `/fr` routes, with `/` redirecting to `/en`. It includes the GC Design System header, search, breadcrumbs, basic content hierarchy, date modified, footer, language toggle, and pinned CSS Shortcuts stylesheet.

The template package and `GcdsWrapper.Blazor` are versioned independently. This template release references `GcdsWrapper.Blazor` 0.4.0.

## Customize

Replace the TODO content and localized metadata in `Pages/BasicPageEnglish.razor` and `Pages/BasicPageFrench.razor`. Update the search, breadcrumb, and contextual footer destinations in `Layout/MainLayout.razor`, and keep each page's date modified current as its content changes.

## Uninstall

```shell
dotnet new uninstall GcdsWrapper.Blazor.Templates
```
