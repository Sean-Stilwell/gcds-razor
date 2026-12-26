using Bunit;
using GcdsWrapper.Demo.Components.Docs;
using GcdsWrapper.Demo.Components.Layout;
using GcdsWrapper.Demo.Components.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Text.Json;
using Xunit;
using AgentSkillPage = GcdsWrapper.Demo.Components.Pages.AgentSkill;

namespace GcdsWrapper.Blazor.Tests;

public sealed class DocsCatalogTests
{
    [Fact]
    public void Catalogue_ContainsEveryPublicWrapperExactlyOnce()
    {
        var expected = typeof(GcdsAssets).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(GcdsAssets).Namespace)
            .Where(type => !type.IsAbstract && typeof(IComponent).IsAssignableFrom(type))
            .ToHashSet();
        var actual = DocsCatalog.All.Select(item => item.WrapperType).ToArray();

        Assert.Equal(44, DocsCatalog.All.Count);
        Assert.Equal(actual.Length, actual.Distinct().Count());
        Assert.True(expected.SetEquals(actual));
    }

    [Fact]
    public void Catalogue_HasCompleteUniqueBilingualMetadata()
    {
        Assert.Equal(DocsCatalog.All.Count, DocsCatalog.All.Select(item => item.Key).Distinct().Count());
        Assert.Distinct(DocsCatalog.All.Select(item => item.Title.English), StringComparer.OrdinalIgnoreCase);
        Assert.Distinct(DocsCatalog.All.Select(item => item.Title.French), StringComparer.OrdinalIgnoreCase);
        Assert.Equal(DocsCatalog.All.Count, DocsCatalog.All.Select(item => item.Slug.English).Distinct().Count());
        Assert.Equal(DocsCatalog.All.Count, DocsCatalog.All.Select(item => item.Slug.French).Distinct().Count());

        Assert.All(DocsCatalog.All, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.Title.English));
            Assert.False(string.IsNullOrWhiteSpace(item.Title.French));
            Assert.False(string.IsNullOrWhiteSpace(item.SnippetEnglish));
            Assert.False(string.IsNullOrWhiteSpace(item.SnippetFrench));
            Assert.False(string.IsNullOrWhiteSpace(item.Notes.English));
            Assert.False(string.IsNullOrWhiteSpace(item.Notes.French));
            Assert.StartsWith("https://", item.OfficialUrlFor(DocsLanguage.English));
            Assert.StartsWith("https://", item.OfficialUrlFor(DocsLanguage.French));
            Assert.True(typeof(IComponent).IsAssignableFrom(item.ExampleType));
            Assert.NotNull(item.ExampleType.GetConstructor(Type.EmptyTypes));
            if (!item.IsAssetLoader)
                Assert.NotEmpty(DocsApiReader.Read(item));
        });
    }

    [Fact]
    public void Routes_ResolveBothLanguagesAndPreserveEquivalentComponent()
    {
        var input = DocsCatalog.FindByKey("input")!;

        Assert.Same(input, DocsCatalog.Find(DocsLanguage.English, input.Slug.English));
        Assert.Same(input, DocsCatalog.Find(DocsLanguage.French, input.Slug.French));
        Assert.Equal("/en/components/input", input.RouteFor(DocsLanguage.English));
        Assert.Equal("/fr/composants/champ-saisie", input.RouteFor(DocsLanguage.French));
        Assert.Same(input, DocsCatalog.FindByPath("fr/composants/champ-saisie"));
    }

    [Theory]
    [InlineData(DocsLanguage.English, "en", "View file requirements", "File requirements", "Got it")]
    [InlineData(DocsLanguage.French, "fr", "Voir les exigences", "Exigences relatives au fichier", "Compris")]
    public void DialogExample_ConnectsLocalizedTriggerAndActions(
        DocsLanguage language, string lang, string openLabel, string title, string closeLabel)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("dialog")!;
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(descriptor.RouteFor(language));
        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));

        var trigger = component.Find(".docs-preview > gcds-button[data-gcds-open]");
        var dialog = component.Find(".docs-preview > gcds-dialog");
        Assert.Equal(openLabel, trigger.TextContent);
        Assert.Equal(dialog.Id, trigger.GetAttribute("data-gcds-open"));
        Assert.Equal(title, dialog.GetAttribute("dialog-title"));
        Assert.Equal(lang, dialog.GetAttribute("lang"));
        Assert.NotNull(dialog.QuerySelector("gcds-text[slot='body']"));
        Assert.Equal(closeLabel, dialog.QuerySelector("gcds-button[slot='footer'][data-gcds-close='ok']")?.TextContent);
        Assert.Contains(title, descriptor.SnippetFor(language));
        Assert.Equal(["OnOpen", "OnCancel", "OnClose"], descriptor.Events);
    }

    [Fact]
    public void Tag_HasBilingualRoutesExampleAndStableOfficialReference()
    {
        var tag = DocsCatalog.FindByKey("tag")!;

        Assert.Equal(typeof(GcdsTag), tag.WrapperType);
        Assert.Equal("/en/components/tag", tag.RouteFor(DocsLanguage.English));
        Assert.Equal("/fr/composants/etiquette-contenu", tag.RouteFor(DocsLanguage.French));
        Assert.Contains("GcdsTag", tag.SnippetEnglish);
        Assert.Contains("GcdsTag", tag.SnippetFrench);
        Assert.Contains("gcds-tag/readme.md", tag.OfficialUrlFor(DocsLanguage.English));
        Assert.Equal(
            tag.OfficialUrlFor(DocsLanguage.English),
            tag.OfficialUrlFor(DocsLanguage.French));
    }

    [Theory]
    [InlineData(DocsLanguage.English, "Approved")]
    [InlineData(DocsLanguage.French, "Approuvé")]
    public void TagExample_RendersLocalizedConfiguredTag(DocsLanguage language, string expectedText)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("tag")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var tag = component.Find(".docs-preview gcds-tag");

        Assert.Equal("green", tag.GetAttribute("color"));
        Assert.Equal("regular", tag.GetAttribute("size"));
        Assert.Equal("top", tag.GetAttribute("tooltip-position"));
        Assert.Equal(expectedText, tag.TextContent);
    }

    [Fact]
    public void Signature_ListsClickEventForLinkedVariant()
    {
        var signature = DocsCatalog.FindByKey("signature")!;

        Assert.Contains("OnClick", signature.Events);
        Assert.Contains("HasLink", signature.SnippetEnglish);
        Assert.Contains("HasLink", signature.SnippetFrench);
    }

    [Fact]
    public void FormApi_UsesBindValueAndRetainsAdditionalAttributes()
    {
        var parameters = DocsApiReader.Read(DocsCatalog.FindByKey("input")!);

        Assert.Contains(parameters, parameter => parameter.Name == "@bind-Value");
        Assert.Contains(parameters, parameter => parameter.Name == "AdditionalAttributes");
        Assert.DoesNotContain(parameters, parameter => parameter.Name is "Value" or "ValueChanged" or "ValueExpression");
    }

    [Theory]
    [InlineData(DocsLanguage.English, "en-CA", "Components", "Component documentation")]
    [InlineData(DocsLanguage.French, "fr-CA", "Composants", "Documentation des composants")]
    public void SideNavigation_SortsComponentsByLocalizedTitleAndMarksCurrentRoute(
        DocsLanguage language, string culture, string groupLabel, string navLabel)
    {
        using var context = CreateContext();
        var current = DocsCatalog.FindByKey("button")!;

        var component = context.Render<DocsSideNavigation>(parameters => parameters
            .Add(item => item.Language, language)
            .Add(item => item.Current, current));

        var group = Assert.Single(component.FindAll("gcds-nav-group"));
        Assert.Equal(groupLabel, group.GetAttribute("menu-label"));
        Assert.Equal("true", group.GetAttribute("open"));

        var links = group.QuerySelectorAll("gcds-nav-link");
        var comparer = StringComparer.Create(CultureInfo.GetCultureInfo(culture), ignoreCase: true);
        var expected = DocsCatalog.All.OrderBy(item => item.TitleFor(language), comparer);
        Assert.Equal(expected.Select(item => (item.TitleFor(language), item.RouteFor(language))),
            links.Select(link => (link.TextContent.Trim(), new Uri(link.GetAttribute("href")!).AbsolutePath)));
        Assert.Contains(links, link =>
            link.GetAttribute("href")?.EndsWith(current.RouteFor(language), StringComparison.Ordinal) == true &&
            link.GetAttribute("current") == "true");
        Assert.Equal(navLabel, component.Find("nav").GetAttribute("aria-label"));
    }

    [Fact]
    public void Disclaimer_AppliesIsolatedCssScopeToNativeRoot()
    {
        using var context = CreateContext();

        var component = context.Render<Disclaimer>();
        var root = component.Find("div.disclaimer");

        Assert.Contains(root.Attributes, attribute => attribute.Name.StartsWith("b-", StringComparison.Ordinal));
        Assert.NotNull(root.QuerySelector("gcds-container"));
    }

    [Theory]
    [InlineData(false, "Copyright © 2026", "MIT License")]
    [InlineData(true, "Droit d’auteur © 2026", "licence MIT")]
    public void Footer_ProvidesLocalizedProjectAndPackageLinks(
        bool isFrench,
        string expectedCopyright,
        string expectedLicense)
    {
        using var context = CreateContext();

        var component = context.Render<DocsFooter>(parameters => parameters.Add(footer => footer.IsFrench, isFrench));
        var footer = component.Find("footer.docs-footer");
        var links = footer.QuerySelectorAll("gcds-link");
        var buttons = footer.QuerySelectorAll("gcds-button");

        Assert.Contains(expectedCopyright, footer.TextContent);
        Assert.Equal(2, links.Length);
        Assert.Equal("Sean Stilwell", links[0].TextContent.Trim());
        Assert.Equal(expectedLicense, links[1].TextContent.Trim());
        Assert.Equal("https://github.com/Sean-Stilwell/gcds-razor/blob/main/LICENSE", links[1].GetAttribute("href"));
        Assert.Equal(2, buttons.Length);
        Assert.NotNull(footer.QuerySelector(".footer-content"));
        Assert.Equal("0", footer.QuerySelector("gcds-text")?.GetAttribute("margin-bottom"));
        Assert.Equal("NuGet", buttons[0].TextContent.Trim());
        Assert.Equal("https://www.nuget.org/packages/GcdsWrapper.Blazor/", buttons[0].GetAttribute("href"));
        Assert.Equal("GitHub", buttons[1].TextContent.Trim());
        Assert.Equal("https://github.com/Sean-Stilwell/gcds-razor", buttons[1].GetAttribute("href"));
        Assert.All(buttons, button =>
        {
            Assert.Equal("_blank", button.GetAttribute("target"));
            Assert.Equal("noopener noreferrer", button.GetAttribute("rel"));
        });
    }

    [Fact]
    public void Layout_RendersSharedFooterAfterPageContent()
    {
        using var context = CreateContext();

        var component = context.Render<DocsLayout>(parameters => parameters
            .Add(layout => layout.Body, builder => builder.AddMarkupContent(0, "<p id=\"page-content\">Page content</p>")));

        var contentAndFooter = component.FindAll("#page-content, footer.docs-footer");

        Assert.Equal("page-content", contentAndFooter[0].Id);
        Assert.Equal("footer", contentAndFooter[1].LocalName);
    }

    [Fact]
    public void ComponentPage_RendersPreviewUsageApiBindingAndUpstreamLink()
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("en/components/input");

        var component = context.Render<ComponentReference>(parameters => parameters.Add(page => page.Slug, "input"));

        Assert.NotEmpty(component.FindAll(".docs-preview gcds-input"));
        Assert.Contains("@bind-Value", component.Markup);
        Assert.Contains("EditForm", component.Markup);
        Assert.Contains("AdditionalAttributes", component.Markup);
        Assert.Contains("https://design-system.canada.ca/en/components/input/", component.Markup);
    }

    [Theory]
    [InlineData(DocsLanguage.English, "Name", "Required", "Default", "Declared by", "Yes", "No")]
    [InlineData(DocsLanguage.French, "Nom", "Obligatoire", "Valeur par défaut", "Déclaré par", "Oui", "Non")]
    public void ComponentPage_RendersLocalizedApiWithGcdsTable(
        DocsLanguage language,
        string nameHeader,
        string requiredHeader,
        string defaultHeader,
        string declaredByHeader,
        string yes,
        string no)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("input")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var table = component.Find("gcds-table");
        using var columns = JsonDocument.Parse(table.GetAttribute("columns")!);
        using var rows = JsonDocument.Parse(table.GetAttribute("data")!);

        Assert.Equal(nameHeader, columns.RootElement[0].GetProperty("header").GetString());
        Assert.True(columns.RootElement[0].GetProperty("rowHeader").GetBoolean());
        Assert.Equal("Type", columns.RootElement[1].GetProperty("header").GetString());
        Assert.Equal(requiredHeader, columns.RootElement[2].GetProperty("header").GetString());
        Assert.Equal(defaultHeader, columns.RootElement[3].GetProperty("header").GetString());
        Assert.Equal(declaredByHeader, columns.RootElement[4].GetProperty("header").GetString());
        Assert.Contains(rows.RootElement.EnumerateArray(), row =>
            row.GetProperty("required").GetString() == yes);
        Assert.Contains(rows.RootElement.EnumerateArray(), row =>
            row.GetProperty("required").GetString() == no);
        Assert.Empty(component.FindAll("table.docs-api"));
    }

    [Theory]
    [InlineData("en/components")]
    [InlineData("fr/composants")]
    public void Layout_KeepsCorePackageAsHomeLink(string route)
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(route);

        var layout = context.Render<DocsLayout>(parameters => parameters
            .Add(item => item.Body, builder => builder.AddContent(0, "Home")));

        var home = layout.Find("gcds-nav-link[slot='home']");
        Assert.Equal("GCDS Blazor Wrapper", home.TextContent.Trim());
        Assert.Equal(navigation.Uri, home.GetAttribute("href"));
        Assert.Equal("true", home.GetAttribute("current"));
    }

    [Theory]
    [InlineData("en/components", "We also offer the following tools for this package:", "/en/markdown", "/en/templates", "/en/agent-skill")]
    [InlineData("fr/composants", "Nous proposons également les outils suivants pour ce paquet:", "/fr/markdown", "/fr/modeles", "/fr/competence-agent")]
    public void ComponentIndex_LinksToLocalizedToolsBeforeInstallation(
        string route, string introduction, string markdown, string templates, string skill)
    {
        using var context = CreateContext();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        var page = context.Render<ComponentIndex>();

        Assert.StartsWith(introduction, page.Find("gcds-button + gcds-text").TextContent.TrimStart());
        Assert.Equal(new[] { markdown, templates, skill }, page.FindAll("gcds-button + gcds-text ul li gcds-link")
            .Select(link => new Uri(link.GetAttribute("href")!).AbsolutePath));
    }

    [Theory]
    [InlineData("en/components", "Install the package from NuGet:", "Duplicate instances do not add duplicate assets")]
    [InlineData("fr/composants", "Installez le paquet à partir de NuGet :", "Plusieurs instances n’ajoutent pas les ressources en double")]
    public void ComponentIndex_IncludesLocalizedInstallationInstructions(
        string route,
        string expectedIntroduction,
        string expectedAssetNote)
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(route);

        var component = context.Render<ComponentIndex>();
        var snippets = component.FindAll(".docs-code code").Select(code => code.TextContent).ToArray();

        Assert.Contains("dotnet add YourApp/YourApp.csproj package GcdsWrapper.Blazor", snippets);
        Assert.Contains("dotnet add YourApp/YourApp.csproj reference GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj", snippets);
        Assert.Contains("@using GcdsWrapper.Blazor", snippets);
        Assert.Contains("<GcdsAssets />", snippets);
        Assert.Contains(expectedIntroduction, component.Markup);
        Assert.Contains(expectedAssetNote, component.Markup);
    }

    [Fact]
    public void ComponentIndex_RerendersWhenLanguageRouteChanges()
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("en/components");
        var component = context.Render<ComponentIndex>();

        Assert.Contains("GCDS Blazor components", component.Markup);
        Assert.Empty(component.FindAll("gcds-card"));

        navigation.NavigateTo("fr/composants");

        component.WaitForAssertion(() =>
        {
            Assert.Contains("Composants Blazor GCDS", component.Markup);
            Assert.Empty(component.FindAll("gcds-card"));
            Assert.DoesNotContain("GCDS Blazor components", component.Markup);
        });
    }

    [Theory]
    [InlineData("en/templates", "GCDS Blazor project templates", "Customize your app")]
    [InlineData("fr/modeles", "Modèles de projet Blazor GCDS", "Personnaliser votre application")]
    public void TemplatesPage_RendersLocalizedSetupAndCustomization(string route, string heading, string customization)
    {
        using var context = CreateContext();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        var page = context.Render<GcdsWrapper.Demo.Components.Pages.Templates>();

        Assert.Equal(heading, page.Find("gcds-heading[tag='h1']").TextContent.Trim());
        Assert.Contains(customization, page.Markup);
        Assert.Contains("Pages/BasicPageEnglish.razor", page.Markup);
        Assert.Contains("Pages/BasicPageFrench.razor", page.Markup);
        Assert.Contains("Layout/MainLayout.razor", page.Markup);
        Assert.Contains("https://www.nuget.org/packages/GcdsWrapper.Blazor.Templates/", page.Markup);
        Assert.Equal(new[]
        {
            "dotnet new install GcdsWrapper.Blazor.Templates",
            "dotnet new gcds-blazor-basic --name MyApp\ncd MyApp\ndotnet run",
            "dotnet new gcds-blazor-basic --name MyApp --framework net11.0",
            "dotnet new uninstall GcdsWrapper.Blazor.Templates"
        }, page.FindAll(".docs-code code").Select(code => code.TextContent.Trim().ReplaceLineEndings("\n")));
    }

    [Theory]
    [InlineData("en/agent-skill", "GCDS Wrapper agent skill", "Example requests")]
    [InlineData("fr/competence-agent", "Compétence d’agent GCDS pour Blazor", "Exemples de demandes")]
    public void AgentSkillPage_RendersLocalizedInstallationAndGuidance(
        string route,
        string expectedHeading,
        string expectedExamplesHeading)
    {
        using var context = CreateContext();
        context.Services.GetRequiredService<NavigationManager>().NavigateTo(route);

        var page = context.Render<AgentSkillPage>();

        Assert.Equal(expectedHeading, page.Find("gcds-heading[tag='h1']").TextContent.Trim());
        Assert.Contains(expectedExamplesHeading, page.Markup);
        Assert.Contains("GcdsWrapper.Blazor.Markdown", page.Markup);
        Assert.Contains("https://agentskills.io/specification", page.Markup);
        Assert.Contains("/skills/gcds-wrapper-blazor", page.Markup);
        Assert.Contains(page.FindAll(".docs-code code"), code =>
            code.TextContent.Contains("gh skill install Sean-Stilwell/gcds-razor gcds-wrapper-blazor", StringComparison.Ordinal) &&
            code.TextContent.Contains("--agent codex --scope project", StringComparison.Ordinal) &&
            code.TextContent.Contains("--agent github-copilot --scope project", StringComparison.Ordinal) &&
            code.TextContent.Contains("--agent claude-code --scope project", StringComparison.Ordinal));
        Assert.Contains("gcds-wrapper-blazor/SKILL.md", page.Markup);
    }

    [Theory]
    [InlineData("en/agent-skill", "http://localhost/fr/competence-agent", "Agent skill")]
    [InlineData("fr/competence-agent", "http://localhost/en/agent-skill", "Compétence d’agent")]
    [InlineData("en/templates", "http://localhost/fr/modeles", "Templates")]
    [InlineData("fr/modeles", "http://localhost/en/templates", "Modèles")]
    public void Layout_PreservesStandalonePageWhenSwitchingLanguage(
        string route,
        string expectedHref,
        string expectedLinkText)
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(route);

        var layout = context.Render<DocsLayout>(parameters => parameters
            .Add(item => item.Body, builder => builder.AddContent(0, expectedLinkText)));

        Assert.Equal(expectedHref, layout.Find("gcds-lang-toggle").GetAttribute("href"));
        var currentLink = layout.FindAll("gcds-nav-link")
            .Single(link => link.TextContent.Trim() == expectedLinkText);
        Assert.Equal("true", currentLink.GetAttribute("current"));
        Assert.Equal("false", layout.FindAll("gcds-nav-link").First().GetAttribute("current"));
    }

    [Fact]
    public void NoticeExample_FormatsContentWithGcdsText()
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("en/components/notice");

        var component = context.Render<ComponentReference>(parameters => parameters.Add(page => page.Slug, "notice"));
        var text = component.Find(".docs-preview gcds-notice gcds-text");

        Assert.Equal("Important information.", text.TextContent.Trim());
        Assert.Contains("<GcdsText>Important information.</GcdsText>",
            DocsCatalog.FindByKey("notice")!.SnippetEnglish);
    }

    [Theory]
    [InlineData(DocsLanguage.English, "#name", "Enter your name", "#email", "Enter a valid email address", "errors")]
    [InlineData(DocsLanguage.French, "#nom", "Saisissez votre nom", "#courriel", "Saisissez une adresse courriel valide", "erreurs")]
    public void ErrorSummaryExample_RendersTwoErrorsAndMatchingUsage(
        DocsLanguage language,
        string firstHref,
        string firstLabel,
        string secondHref,
        string secondLabel,
        string variableName)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("error-summary")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var summary = component.Find(".docs-preview gcds-error-summary");
        using var errorLinks = JsonDocument.Parse(summary.GetAttribute("error-links")!);
        var snippet = descriptor.SnippetFor(language);

        Assert.Equal(JsonValueKind.Object, errorLinks.RootElement.ValueKind);
        Assert.Equal(2, errorLinks.RootElement.EnumerateObject().Count());
        Assert.Equal(firstLabel, errorLinks.RootElement.GetProperty(firstHref).GetString());
        Assert.Equal(secondLabel, errorLinks.RootElement.GetProperty(secondHref).GetString());
        Assert.Contains($"ErrorLinks=\"@{variableName}\"", snippet);
        Assert.Contains($"private readonly Dictionary<string, string> {variableName}", snippet);
        Assert.Contains($"[\"{firstHref}\"]", snippet);
        Assert.Contains($"[\"{secondHref}\"]", snippet);
        Assert.Contains(firstLabel, snippet);
        Assert.Contains(secondLabel, snippet);
    }

    [Theory]
    [InlineData(DocsLanguage.English, "GC application guide", "Government of Canada")]
    [InlineData(DocsLanguage.French, "Guide de demande du GC", "Gouvernement du Canada")]
    public void CardExample_RendersRichTitleSlotAndTextFallback(
        DocsLanguage language,
        string expectedTitle,
        string expectedAbbreviation)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("card")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var page = context.Render<ComponentReference>(parameters =>
            parameters.Add(component => component.Slug, descriptor.SlugFor(language)));
        var card = page.Find(".docs-preview gcds-card");
        var title = page.Find(".docs-preview gcds-card > span[slot='title']");
        var snippet = descriptor.SnippetFor(language);

        Assert.Equal(expectedTitle, card.GetAttribute("card-title"));
        Assert.Equal(expectedTitle, title.TextContent);
        Assert.Equal(expectedAbbreviation, title.QuerySelector("abbr")?.GetAttribute("title"));
        Assert.Contains("slot=\"title\"", snippet);
        Assert.Contains("CardTitle=", snippet);
    }

    [Theory]
    [InlineData(DocsLanguage.English, "Home", "Components")]
    [InlineData(DocsLanguage.French, "Accueil", "Composants")]
    public void BreadcrumbsExample_RendersTwoLinksAndMatchingUsage(
        DocsLanguage language,
        string firstLabel,
        string secondLabel)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("breadcrumbs")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var items = component.FindAll(".docs-preview gcds-breadcrumbs-item");
        var snippet = language == DocsLanguage.French
            ? descriptor.SnippetFrench
            : descriptor.SnippetEnglish;

        Assert.Equal(2, items.Count);
        Assert.Equal(["#home", "#components"], items.Select(item => item.GetAttribute("href")));
        Assert.Equal([firstLabel, secondLabel], items.Select(item => item.TextContent.Trim()));
        Assert.Contains($">{firstLabel}</GcdsBreadcrumbsItem>", snippet);
        Assert.Contains($">{secondLabel}</GcdsBreadcrumbsItem>", snippet);
    }

    [Theory]
    [InlineData("container")]
    [InlineData("details")]
    [InlineData("grid")]
    [InlineData("grid-col")]
    [InlineData("label")]
    public void ContentExamples_FormatTextWithGcdsText(string key)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey(key)!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(DocsLanguage.English));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.Slug.English));

        Assert.NotEmpty(component.FindAll($".docs-preview gcds-{key} gcds-text"));
        Assert.Contains("<GcdsText>", descriptor.SnippetEnglish);
    }

    [Fact]
    public void TableExample_ProvidesRenderableColumnsRowsAndSampleCode()
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("table")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(DocsLanguage.English));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.Slug.English));
        var table = component.Find(".docs-preview gcds-table");
        using var columns = JsonDocument.Parse(table.GetAttribute("columns")!);
        using var rows = JsonDocument.Parse(table.GetAttribute("data")!);

        Assert.Equal("name", columns.RootElement[0].GetProperty("field").GetString());
        Assert.Equal("Name", columns.RootElement[0].GetProperty("header").GetString());
        Assert.Equal(3, rows.RootElement.GetArrayLength());
        Assert.Equal("Alice Martin", rows.RootElement[0].GetProperty("name").GetString());
        Assert.Contains("private readonly object[] rows", descriptor.SnippetEnglish);
        Assert.Contains("private readonly object[] lignes", descriptor.SnippetFrench);
    }

    [Fact]
    public void StepperExample_ProvidesCurrentStepHeadingText()
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("stepper")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(DocsLanguage.English));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.Slug.English));
        var stepper = component.Find(".docs-preview gcds-stepper");

        Assert.Equal("Review your application", stepper.TextContent.Trim());
        Assert.Contains(">Review your application</GcdsStepper>", descriptor.SnippetEnglish);
        Assert.Contains(">Vérifiez votre demande</GcdsStepper>", descriptor.SnippetFrench);
    }

    [Theory]
    [InlineData(DocsLanguage.English, "en")]
    [InlineData(DocsLanguage.French, "fr")]
    public void TopicMenuExample_UsesPageLanguage(DocsLanguage language, string expected)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("topic-menu")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));

        Assert.Equal(expected,
            component.Find(".docs-preview gcds-topic-menu").GetAttribute("lang"));
        Assert.Contains($"Lang=\"{expected}\"", descriptor.SnippetFor(language));
    }

    [Theory]
    [InlineData(DocsLanguage.English, "en")]
    [InlineData(DocsLanguage.French, "fr")]
    public void BrandingExamples_UsePageLanguage(DocsLanguage language, string expected)
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();

        foreach (var key in new[] { "header", "footer", "signature" })
        {
            var descriptor = DocsCatalog.FindByKey(key)!;
            navigation.NavigateTo(descriptor.RouteFor(language));

            var component = context.Render<ComponentReference>(parameters =>
                parameters.Add(page => page.Slug, descriptor.SlugFor(language)));

            Assert.Equal(expected, component.Find($".docs-preview gcds-{key}").GetAttribute("lang"));
            Assert.Contains($"Lang=\"{expected}\"", descriptor.SnippetFor(language));
        }
    }

    [Theory]
    [InlineData(DocsLanguage.English, "GC Design System", "Components", "#components")]
    [InlineData(DocsLanguage.French, "Système de design GC", "Composants", "#composants")]
    public void FooterExample_IncludesContextualHeadingAndLinks(
        DocsLanguage language,
        string expectedHeading,
        string expectedLinkLabel,
        string expectedHref)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("footer")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var footer = component.Find(".docs-preview gcds-footer");
        using var links = JsonDocument.Parse(footer.GetAttribute("contextual-links")!);

        Assert.Equal(expectedHeading, footer.GetAttribute("contextual-heading"));
        Assert.Equal(expectedHref, links.RootElement.GetProperty(expectedLinkLabel).GetString());
        Assert.Contains("ContextualHeading=", descriptor.SnippetFor(language));
        Assert.Contains("ContextualLinks=", descriptor.SnippetFor(language));
    }

    [Theory]
    [InlineData("side-nav")]
    [InlineData("top-nav")]
    public void NavigationUsageExamples_IncludeHomeAndRegularLinks(string key)
    {
        var descriptor = DocsCatalog.FindByKey(key)!;

        foreach (var snippet in new[] { descriptor.SnippetEnglish, descriptor.SnippetFrench })
        {
            Assert.Equal(2, snippet.Split("<GcdsNavLink", StringSplitOptions.None).Length - 1);
            Assert.Contains("slot=\"home\"", snippet);
        }
    }

    [Theory]
    [InlineData(DocsLanguage.English, "Home", "/", "/services")]
    [InlineData(DocsLanguage.French, "Accueil", "/fr", "/fr/services")]
    public void TopNavExample_RendersUsageSampleLinks(
        DocsLanguage language,
        string expectedHomeLabel,
        string expectedHomeHref,
        string expectedServiceHref)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("top-nav")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var links = component.FindAll(".docs-preview gcds-top-nav gcds-nav-link");

        Assert.Equal(2, links.Count);
        Assert.Equal("home", links[0].GetAttribute("slot"));
        Assert.Equal(expectedHomeLabel, links[0].TextContent.Trim());
        Assert.Equal(expectedHomeHref, links[0].GetAttribute("href"));
        Assert.Equal(expectedServiceHref, links[1].GetAttribute("href"));
    }

    [Theory]
    [InlineData(DocsLanguage.English, "British Columbia", "Quebec")]
    [InlineData(DocsLanguage.French, "Colombie-Britannique", "Québec")]
    public void SelectExample_ListsAllProvincesAndTerritories(
        DocsLanguage language,
        string expectedBritishColumbia,
        string expectedQuebec)
    {
        using var context = CreateContext();
        var descriptor = DocsCatalog.FindByKey("select")!;
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo(descriptor.RouteFor(language));

        var component = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, descriptor.SlugFor(language)));
        var options = component.FindAll(".docs-preview gcds-select option");

        Assert.Equal(13, options.Count);
        Assert.Equal(
            ["ab", "bc", "mb", "nb", "nl", "nt", "ns", "nu", "on", "pe", "qc", "sk", "yt"],
            options.Select(option => option.GetAttribute("value")));
        Assert.Equal(expectedBritishColumbia, options.Single(option => option.GetAttribute("value") == "bc").TextContent);
        Assert.Equal(expectedQuebec, options.Single(option => option.GetAttribute("value") == "qc").TextContent);
    }

    [Theory]
    [InlineData("checkboxes", "GcdsCheckboxOption[]", "string[]?", "Options=\"@")]
    [InlineData("radios", "GcdsRadioOption[]", "string?", "Options=\"@")]
    [InlineData("select", "(string Value, string Label)[]", "string?", "@foreach")]
    public void ChoiceUsageExamples_DefineOptionsAndBoundValues(
        string key,
        string expectedOptionsType,
        string expectedValueType,
        string expectedOptionsMarkup)
    {
        var descriptor = DocsCatalog.FindByKey(key)!;

        foreach (var snippet in new[] { descriptor.SnippetEnglish, descriptor.SnippetFrench })
        {
            Assert.Contains(expectedOptionsType, snippet);
            Assert.Contains(expectedValueType, snippet);
            Assert.Contains(expectedOptionsMarkup, snippet);
            Assert.Contains("@bind-Value", snippet);
            Assert.Contains("@code", snippet);
        }
    }

    [Fact]
    public void ChoiceAndFileExamples_UseValidInitialAttributes()
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();

        var checkboxesDescriptor = DocsCatalog.FindByKey("checkboxes")!;
        navigation.NavigateTo(checkboxesDescriptor.RouteFor(DocsLanguage.English));
        var checkboxesPage = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, checkboxesDescriptor.Slug.English));
        var checkboxes = checkboxesPage.Find(".docs-preview gcds-checkboxes");
        using var checkboxOptions = JsonDocument.Parse(checkboxes.GetAttribute("options")!);

        Assert.Equal(["topics-email", "topics-phone"],
            checkboxOptions.RootElement.EnumerateArray().Select(option => option.GetProperty("id").GetString()));
        Assert.All(checkboxOptions.RootElement.EnumerateArray(), option =>
        {
            Assert.False(option.TryGetProperty("hint", out _));
            Assert.False(option.TryGetProperty("checked", out _));
        });
        Assert.Equal("[\"email\"]", checkboxes.GetAttribute("value"));

        var radiosDescriptor = DocsCatalog.FindByKey("radios")!;
        navigation.NavigateTo(radiosDescriptor.RouteFor(DocsLanguage.English));
        var radiosPage = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, radiosDescriptor.Slug.English));
        var radios = radiosPage.Find(".docs-preview gcds-radios");
        using var radioOptions = JsonDocument.Parse(radios.GetAttribute("options")!);

        Assert.Equal(["contact-email", "contact-phone"],
            radioOptions.RootElement.EnumerateArray().Select(option => option.GetProperty("id").GetString()));
        Assert.All(radioOptions.RootElement.EnumerateArray(), option =>
        {
            Assert.False(option.TryGetProperty("hint", out _));
            Assert.False(option.TryGetProperty("checked", out _));
        });
        Assert.Equal("email", radios.GetAttribute("value"));

        var uploaderDescriptor = DocsCatalog.FindByKey("file-uploader")!;
        navigation.NavigateTo(uploaderDescriptor.RouteFor(DocsLanguage.English));
        var uploaderPage = context.Render<ComponentReference>(parameters =>
            parameters.Add(page => page.Slug, uploaderDescriptor.Slug.English));
        var uploader = uploaderPage.Find(".docs-preview gcds-file-uploader");

        Assert.Equal("documents", uploader.GetAttribute("uploader-id"));
        Assert.Null(uploader.GetAttribute("value"));
    }

    [Fact]
    public void DateInputExample_UsesAutocompleteAndStartsWithBlankDateFields()
    {
        using var context = CreateContext();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        var descriptor = DocsCatalog.FindByKey("date-input")!;
        navigation.NavigateTo(descriptor.RouteFor(DocsLanguage.English));

        var page = context.Render<ComponentReference>(parameters =>
            parameters.Add(component => component.Slug, descriptor.Slug.English));
        var dateInput = page.Find(".docs-preview gcds-date-input");

        Assert.Null(dateInput.GetAttribute("value"));
        Assert.Equal("bday", dateInput.GetAttribute("autocomplete"));
        Assert.Contains("Autocomplete=\"bday\"", descriptor.SnippetEnglish);
        Assert.Contains("Autocomplete=\"bday\"", descriptor.SnippetFrench);
    }

    [Fact]
    public void RootRoute_SelectsFrenchFromBrowserPreference()
    {
        using var context = CreateContext();
        context.JSInterop.Setup<string>("gcdsWrapperDocs.preferredLanguage").SetResult("fr");
        var navigation = context.Services.GetRequiredService<NavigationManager>();

        context.Render<RootRedirect>();

        Assert.EndsWith("/fr/composants", navigation.Uri);
    }

    [Fact]
    public void RootRoute_FallsBackToEnglishForUnsupportedPreference()
    {
        using var context = CreateContext();
        context.JSInterop.Setup<string>("gcdsWrapperDocs.preferredLanguage").SetResult("es");
        var navigation = context.Services.GetRequiredService<NavigationManager>();

        context.Render<RootRedirect>();

        Assert.EndsWith("/en/components", navigation.Uri);
    }

    private static BunitContext CreateContext()
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        return context;
    }
}
