using Bunit;
using Microsoft.JSInterop;
using Xunit;

namespace GcdsWrapper.Blazor.Tests;

public sealed class ComponentRenderingTests
{
    private const string ModulePath = "./_content/GcdsWrapper.Blazor/gcdsInterop.js";

    [Fact]
    public async Task Button_DisposesListener_WhenBrowserDisconnects()
    {
        var context = new BunitContext();
        var module = context.JSInterop.SetupModule(ModulePath);
        var subscription = module.SetupModule("listen", _ => true);
        subscription.SetupVoid("dispose").SetException(new JSDisconnectedException("Disconnected"));
        context.Render<GcdsButton>(parameters => parameters.Add(button => button.OnClick, () => { }));

        await context.DisposeAsync();

        Assert.Single(subscription.Invocations["dispose"]);
    }

    [Fact]
    public void Assets_UsePinnedGcdsVersion()
    {
        Assert.Equal("1.9.0", GcdsVersion.Components);
        Assert.Equal(
            "https://cdn.design-system.canada.ca/@gcds-core/components@1.9.0/dist/gcds",
            GcdsVersion.CdnBase);
    }

    [Fact]
    public void Dialog_RendersClosedByDefaultAndAcceptsOpenAndLayoutChanges()
    {
        using var context = new BunitContext();
        var component = context.Render<GcdsDialog>(parameters => parameters
            .Add(dialog => dialog.Id, "review")
            .Add(dialog => dialog.DialogTitle, "Review application")
            .AddUnmatched("data-test", "example"));

        var dialog = component.Find("gcds-dialog");
        Assert.Equal("review", dialog.Id);
        Assert.Equal("Review application", dialog.GetAttribute("dialog-title"));
        Assert.Equal("example", dialog.GetAttribute("data-test"));
        Assert.False(dialog.HasAttribute("open"));
        Assert.Equal("md", dialog.GetAttribute("size"));
        Assert.Equal("centered", dialog.GetAttribute("layout"));

        component.Render(parameters => parameters
            .Add(item => item.Open, true)
            .Add(item => item.Size, "lg")
            .Add(item => item.Layout, "sheet"));

        Assert.True(dialog.HasAttribute("open"));
        Assert.Equal("lg", dialog.GetAttribute("size"));
        Assert.Equal("sheet", dialog.GetAttribute("layout"));
        component.Render(parameters => parameters.Add(item => item.Open, false));
        Assert.False(dialog.HasAttribute("open"));
        Assert.Empty(context.JSInterop.Invocations);
    }

    [Fact]
    public async Task Dialog_ForwardsEventsAndCloseValueAndDisposesSubscription()
    {
        var context = new BunitContext();
        var module = context.JSInterop.SetupModule(ModulePath);
        var subscription = module.SetupModule("listenEvents", _ => true);
        subscription.SetupVoid("dispose").SetVoidResult();
        var events = new List<GcdsEventArgs>();
        var component = context.Render<GcdsDialog>(parameters => parameters
            .Add(dialog => dialog.DialogTitle, "Review")
            .Add(dialog => dialog.OnOpen, events.Add)
            .Add(dialog => dialog.OnCancel, events.Add)
            .Add(dialog => dialog.OnClose, events.Add));

        var registration = Assert.Single(module.Invocations["listenEvents"]);
        string[] names = ["gcdsOpen", "gcdsCancel", "gcdsClose"];
        Assert.Equal(names, Assert.IsType<string[]>(registration.Arguments[1]));
        await component.Instance.HandleGcdsEvent("gcdsOpen", null);
        await component.Instance.HandleGcdsEvent("gcdsCancel", null);
        await component.Instance.HandleGcdsEvent("gcdsClose", "null");
        Assert.Equal(names, events.Select(args => args.Name));
        Assert.Null(events.Last().GetDetail<string>());
        await component.Instance.HandleGcdsEvent("gcdsClose", "\"confirm\"");
        Assert.Equal("confirm", events.Last().GetDetail<string>());

        await context.DisposeAsync();
        Assert.Single(subscription.Invocations["dispose"]);
    }

    [Fact]
    public async Task Dialog_UpdatesBoundOpenOnlyWhenVisibilityChanges()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var module = context.JSInterop.SetupModule(ModulePath);
        var changes = new List<bool>();
        var component = context.Render<GcdsDialog>(parameters => parameters
            .Add(dialog => dialog.DialogTitle, "Review")
            .Add(dialog => dialog.OpenChanged, changes.Add));

        var registration = Assert.Single(module.Invocations["listenEvents"]);
        Assert.Equal(["gcdsOpen", "gcdsClose"], Assert.IsType<string[]>(registration.Arguments[1]));
        await component.Instance.HandleGcdsEvent("gcdsOpen", null);
        component.Render(parameters => parameters.Add(dialog => dialog.Open, true));
        await component.Instance.HandleGcdsEvent("gcdsOpen", null);
        await component.Instance.HandleGcdsEvent("gcdsCancel", null);
        Assert.Equal([true], changes);
        await component.Instance.HandleGcdsEvent("gcdsClose", "null");
        Assert.Equal([true, false], changes);
    }

    [Fact]
    public async Task Dialog_CanBeOpenedAndClosedByReference()
    {
        using var context = new BunitContext();
        var module = context.JSInterop.SetupModule(ModulePath);
        module.SetupVoid("setDialogOpen", _ => true).SetVoidResult();
        var component = context.Render<GcdsDialog>(parameters =>
            parameters.Add(dialog => dialog.DialogTitle, "Review"));

        await component.Instance.OpenDialogAsync();
        await component.Instance.CloseDialogAsync();

        Assert.Equal([true, false], module.Invocations["setDialogOpen"]
            .Select(call => Assert.IsType<bool>(call.Arguments[1])));
        Assert.Single(context.JSInterop.Invocations["import"]);
    }

    [Fact]
    public void Tag_RendersConfiguredAttributesAndContent()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var component = context.Render<GcdsTag>(parameters => parameters
            .Add(tag => tag.Color, "green")
            .Add(tag => tag.Size, "small")
            .Add(tag => tag.TooltipPosition, "bottom")
            .AddChildContent("Approved"));
        var tag = component.Find("gcds-tag");

        Assert.Equal("green", tag.GetAttribute("color"));
        Assert.Equal("small", tag.GetAttribute("size"));
        Assert.Equal("bottom", tag.GetAttribute("tooltip-position"));
        Assert.Equal("Approved", tag.TextContent);
    }

    [Fact]
    public async Task LinkedSignature_ForwardsGcdsClick()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var module = context.JSInterop.SetupModule(ModulePath);
        GcdsEventArgs? received = null;

        var component = context.Render<GcdsSignature>(parameters => parameters
            .Add(signature => signature.HasLink, true)
            .Add(signature => signature.OnClick, args => received = args));

        var registration = Assert.Single(module.Invocations["listenEvents"]);
        Assert.Equal(["gcdsClick"], Assert.IsType<string[]>(registration.Arguments[1]));

        await component.Instance.HandleGcdsEvent("gcdsClick", null);

        Assert.True(component.Find("gcds-signature").HasAttribute("has-link"));
        Assert.NotNull(received);
        Assert.Equal("gcdsClick", received.Name);
    }

    [Fact]
    public void Card_RendersRichTitleSlotWithTextFallback()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var component = context.Render<GcdsCard>(parameters => parameters
            .Add(card => card.CardTitle, "GC application guide")
            .Add(card => card.Href, "/guide")
            .AddChildContent(builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "slot", "title");
                builder.OpenElement(2, "abbr");
                builder.AddAttribute(3, "title", "Government of Canada");
                builder.AddContent(4, "GC");
                builder.CloseElement();
                builder.AddContent(5, " application guide");
                builder.CloseElement();
            }));

        var card = component.Find("gcds-card");
        var title = component.Find("gcds-card > span[slot='title']");

        Assert.Equal("GC application guide", card.GetAttribute("card-title"));
        Assert.Equal("Government of Canada", title.QuerySelector("abbr")?.GetAttribute("title"));
        Assert.Equal("GC application guide", title.TextContent);
    }

    [Fact]
    public void BrandingComponents_RenderEnglishLanguageByDefault()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.Equal("en", context.Render<GcdsHeader>().Find("gcds-header").GetAttribute("lang"));
        Assert.Equal("en", context.Render<GcdsFooter>().Find("gcds-footer").GetAttribute("lang"));
        Assert.Equal("en", context.Render<GcdsSignature>().Find("gcds-signature").GetAttribute("lang"));
    }

    [Fact]
    public void BrandingComponents_RenderSelectedFrenchLanguage()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var header = context.Render<GcdsHeader>(parameters => parameters.Add(item => item.Lang, "fr"));
        var footer = context.Render<GcdsFooter>(parameters => parameters.Add(item => item.Lang, "fr"));
        var signature = context.Render<GcdsSignature>(parameters => parameters.Add(item => item.Lang, "fr"));

        Assert.Equal("fr", header.Find("gcds-header").GetAttribute("lang"));
        Assert.Equal("fr", footer.Find("gcds-footer").GetAttribute("lang"));
        Assert.Equal("fr", signature.Find("gcds-signature").GetAttribute("lang"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("EN")]
    [InlineData("de")]
    public void BrandingComponents_RejectUnsupportedLanguage(string language)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            context.Render<GcdsHeader>(parameters => parameters.Add(item => item.Lang, language)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            context.Render<GcdsFooter>(parameters => parameters.Add(item => item.Lang, language)));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            context.Render<GcdsSignature>(parameters => parameters.Add(item => item.Lang, language)));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("fr")]
    public void TopicMenu_RendersSelectedLanguage(string language)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var component = context.Render<GcdsTopicMenu>(parameters => parameters
            .Add(item => item.Lang, language));

        Assert.Equal(language, component.Find("gcds-topic-menu").GetAttribute("lang"));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("fr")]
    public void PaginationAndStepper_RenderSelectedLanguage(string language)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var pagination = context.Render<GcdsPagination>(parameters => parameters
            .Add(item => item.Label, "Results")
            .Add(item => item.Lang, language));
        var stepper = context.Render<GcdsStepper>(parameters => parameters
            .Add(item => item.CurrentStep, 2)
            .Add(item => item.TotalSteps, 4)
            .Add(item => item.Lang, language));

        Assert.Equal(language, pagination.Find("gcds-pagination").GetAttribute("lang"));
        Assert.Equal(language, stepper.Find("gcds-stepper").GetAttribute("lang"));
    }
}
