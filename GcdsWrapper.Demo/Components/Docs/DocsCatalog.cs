using GcdsWrapper.Demo.Components.Examples;
using GcdsWrapper.Blazor;
using Microsoft.AspNetCore.Components;
using System.Globalization;
using System.Reflection;

namespace GcdsWrapper.Demo.Components.Docs;

internal static class DocsCatalog
{
    private static readonly string[] FormEvents = ["OnInput", "OnChange", "OnValid", "OnInvalid", "OnFocus", "OnBlur"];
    private const string CardSnippetEnglish = """
        <GcdsCard
            CardTitle="GC application guide"
            Href="/guide"
            Description="Learn how to submit an application.">
            <span slot="title"><abbr title="Government of Canada">GC</abbr> application guide</span>
        </GcdsCard>
        """;
    private const string CardSnippetFrench = """
        <GcdsCard
            CardTitle="Guide de demande du GC"
            Href="/guide"
            Description="Apprenez comment soumettre une demande.">
            <span slot="title">Guide de demande du <abbr title="Gouvernement du Canada">GC</abbr></span>
        </GcdsCard>
        """;
    private const string DateInputSnippetEnglish = """
        <GcdsDateInput
            Name="date"
            Legend="Birth date"
            Autocomplete="bday"
            @bind-Value="model.Date" />
        """;
    private const string DateInputSnippetFrench = """
        <GcdsDateInput
            Name="date"
            Legend="Date de naissance"
            Autocomplete="bday"
            @bind-Value="model.Date" />
        """;
    private const string DialogReference = "https://github.com/cds-snc/gcds-components/blob/57695e876881bfc8a8ae95a008f54cae666e1ebc/packages/web/src/components/gcds-dialog/readme.md";
    private const string DialogSnippetEnglish = """
        <GcdsButton data-gcds-open="file-requirements">View file requirements</GcdsButton>
        <GcdsDialog Id="file-requirements" Lang="en" DialogTitle="File requirements">
            <GcdsText slot="body">Upload a PDF file of 5 MB or less.</GcdsText>
            <GcdsButton slot="footer" data-gcds-close="ok">Got it</GcdsButton>
        </GcdsDialog>
        """;
    private const string DialogSnippetFrench = """
        <GcdsButton data-gcds-open="file-requirements">Voir les exigences</GcdsButton>
        <GcdsDialog Id="file-requirements" Lang="fr" DialogTitle="Exigences relatives au fichier">
            <GcdsText slot="body">Téléversez un fichier PDF de 5 Mo ou moins.</GcdsText>
            <GcdsButton slot="footer" data-gcds-close="ok">Compris</GcdsButton>
        </GcdsDialog>
        """;
    private const string ErrorSummarySnippetEnglish = """
        <GcdsErrorSummary ErrorLinks="@errors" />

        @code {
            private readonly Dictionary<string, string> errors = new()
            {
                ["#name"] = "Enter your name",
                ["#email"] = "Enter a valid email address"
            };
        }
        """;
    private const string ErrorSummarySnippetFrench = """
        <GcdsErrorSummary ErrorLinks="@erreurs" />

        @code {
            private readonly Dictionary<string, string> erreurs = new()
            {
                ["#nom"] = "Saisissez votre nom",
                ["#courriel"] = "Saisissez une adresse courriel valide"
            };
        }
        """;
    private const string TableSnippetEnglish = """
        <GcdsTable Columns="@columns" Data="@rows" Sort />

        @code {
            private readonly object[] columns =
            [
                new { field = "name", header = "Name", rowHeader = true },
                new { field = "status", header = "Status", rowHeader = false }
            ];

            private readonly object[] rows =
            [
                new { name = "Alice Martin", status = "Active" },
                new { name = "Benoît Roy", status = "Pending" },
                new { name = "Chen Li", status = "Complete" }
            ];
        }
        """;
    private const string TableSnippetFrench = """
        <GcdsTable Columns="@colonnes" Data="@lignes" Sort />

        @code {
            private readonly object[] colonnes =
            [
                new { field = "name", header = "Nom", rowHeader = true },
                new { field = "status", header = "Statut", rowHeader = false }
            ];

            private readonly object[] lignes =
            [
                new { name = "Alice Martin", status = "Actif" },
                new { name = "Benoît Roy", status = "En attente" },
                new { name = "Chen Li", status = "Terminé" }
            ];
        }
        """;
    private const string FooterSnippetEnglish = """
        <GcdsFooter
            Lang="en"
            Display="compact"
            ContextualHeading="GC Design System"
            ContextualLinks="@contextualLinks" />

        @code {
            private readonly Dictionary<string, string> contextualLinks = new()
            {
                ["Components"] = "#components",
                ["Styles"] = "#styles",
                ["Resources"] = "#resources"
            };
        }
        """;
    private const string FooterSnippetFrench = """
        <GcdsFooter
            Lang="fr"
            Display="compact"
            ContextualHeading="Système de design GC"
            ContextualLinks="@liensContextuels" />

        @code {
            private readonly Dictionary<string, string> liensContextuels = new()
            {
                ["Composants"] = "#composants",
                ["Styles"] = "#styles",
                ["Ressources"] = "#ressources"
            };
        }
        """;
    private const string SideNavSnippetEnglish = """
        <GcdsSideNav Label="Documentation">
            <GcdsNavLink Href="/" slot="home">Home</GcdsNavLink>
            <GcdsNavLink Href="/components">Components</GcdsNavLink>
        </GcdsSideNav>
        """;
    private const string SideNavSnippetFrench = """
        <GcdsSideNav Label="Documentation">
            <GcdsNavLink Href="/fr" slot="home">Accueil</GcdsNavLink>
            <GcdsNavLink Href="/fr/composants">Composants</GcdsNavLink>
        </GcdsSideNav>
        """;
    private const string TopNavSnippetEnglish = """
        <GcdsTopNav Label="Main navigation">
            <GcdsNavLink Href="/" slot="home">Home</GcdsNavLink>
            <GcdsNavLink Href="/services">Services</GcdsNavLink>
        </GcdsTopNav>
        """;
    private const string TopNavSnippetFrench = """
        <GcdsTopNav Label="Navigation principale">
            <GcdsNavLink Href="/fr" slot="home">Accueil</GcdsNavLink>
            <GcdsNavLink Href="/fr/services">Services</GcdsNavLink>
        </GcdsTopNav>
        """;
    private const string BreadcrumbsSnippetEnglish = """
        <GcdsBreadcrumbs>
            <GcdsBreadcrumbsItem Href="#home">Home</GcdsBreadcrumbsItem>
            <GcdsBreadcrumbsItem Href="#components">Components</GcdsBreadcrumbsItem>
        </GcdsBreadcrumbs>
        """;
    private const string BreadcrumbsSnippetFrench = """
        <GcdsBreadcrumbs>
            <GcdsBreadcrumbsItem Href="#home">Accueil</GcdsBreadcrumbsItem>
            <GcdsBreadcrumbsItem Href="#components">Composants</GcdsBreadcrumbsItem>
        </GcdsBreadcrumbs>
        """;
    private const string CheckboxesSnippetEnglish = """
        <GcdsCheckboxes
            Name="topics"
            Legend="Topics"
            Options="@topicOptions"
            @bind-Value="selectedTopics" />

        @code {
            private readonly GcdsCheckboxOption[] topicOptions =
            [
                new("topics-email", "Email", "email"),
                new("topics-phone", "Telephone", "phone")
            ];

            private string[]? selectedTopics = ["email"];
        }
        """;
    private const string CheckboxesSnippetFrench = """
        <GcdsCheckboxes
            Name="sujets"
            Legend="Sujets"
            Options="@optionsSujets"
            @bind-Value="sujetsSelectionnes" />

        @code {
            private readonly GcdsCheckboxOption[] optionsSujets =
            [
                new("sujets-courriel", "Courriel", "courriel"),
                new("sujets-telephone", "Téléphone", "telephone")
            ];

            private string[]? sujetsSelectionnes = ["courriel"];
        }
        """;
    private const string RadiosSnippetEnglish = """
        <GcdsRadios
            Name="contact"
            Legend="Contact method"
            Options="@contactOptions"
            @bind-Value="contactMethod" />

        @code {
            private readonly GcdsRadioOption[] contactOptions =
            [
                new("contact-email", "Email", "email"),
                new("contact-phone", "Telephone", "phone")
            ];

            private string? contactMethod = "email";
        }
        """;
    private const string RadiosSnippetFrench = """
        <GcdsRadios
            Name="contact"
            Legend="Mode de communication"
            Options="@optionsContact"
            @bind-Value="modeContact" />

        @code {
            private readonly GcdsRadioOption[] optionsContact =
            [
                new("contact-courriel", "Courriel", "courriel"),
                new("contact-telephone", "Téléphone", "telephone")
            ];

            private string? modeContact = "courriel";
        }
        """;
    private const string SelectSnippetEnglish = """
        <GcdsSelect
            Id="province"
            Name="province"
            Label="Province"
            DefaultValue="Select a province"
            @bind-Value="selectedProvince">
            @foreach (var province in provinces)
            {
                <option value="@province.Value">@province.Label</option>
            }
        </GcdsSelect>

        @code {
            private readonly (string Value, string Label)[] provinces =
            [
                ("ab", "Alberta"),
                ("bc", "British Columbia")
            ];

            private string? selectedProvince;
        }
        """;
    private const string SelectSnippetFrench = """
        <GcdsSelect
            Id="province"
            Name="province"
            Label="Province"
            DefaultValue="Sélectionnez une province"
            @bind-Value="provinceSelectionnee">
            @foreach (var province in provinces)
            {
                <option value="@province.Value">@province.Label</option>
            }
        </GcdsSelect>

        @code {
            private readonly (string Value, string Label)[] provinces =
            [
                ("ab", "Alberta"),
                ("bc", "Colombie-Britannique")
            ];

            private string? provinceSelectionnee;
        }
        """;

    public static readonly IReadOnlyList<DocsComponentDescriptor> All =
    [
        D<GcdsAssets, GcdsAssetsExample>("assets", "Assets", "Ressources", "assets", "ressources", DocsCategory.Supporting,
            "assets", "ressources", "<GcdsAssets />", "<GcdsAssets />", [], asset: true),
        D<GcdsAlert, GcdsAlertExample>("alert", "Alert", "Alerte", "alert", "alerte", DocsCategory.Feedback,
            "alert", "alerte", "<GcdsAlert Heading=\"Service update\">Message</GcdsAlert>", "<GcdsAlert Heading=\"Mise à jour du service\">Message</GcdsAlert>", ["OnDismiss"]),
        D<GcdsBreadcrumbs, GcdsBreadcrumbsExample>("breadcrumbs", "Breadcrumbs", "Chemin de navigation", "breadcrumbs", "chemin-de-navigation", DocsCategory.Navigation,
            "breadcrumbs", "chemin-de-navigation", BreadcrumbsSnippetEnglish, BreadcrumbsSnippetFrench, []),
        D<GcdsBreadcrumbsItem, GcdsBreadcrumbsItemExample>("breadcrumbs-item", "Breadcrumbs item", "Élément du chemin de navigation", "breadcrumbs-item", "element-chemin-de-navigation", DocsCategory.Supporting,
            "breadcrumbs", "chemin-de-navigation", "<GcdsBreadcrumbsItem Href=\"/\">Home</GcdsBreadcrumbsItem>", "<GcdsBreadcrumbsItem Href=\"/\">Accueil</GcdsBreadcrumbsItem>", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsButton, GcdsButtonExample>("button", "Button", "Bouton", "button", "bouton", DocsCategory.Forms,
            "button", "bouton", "<GcdsButton Role=\"GcdsButtonRole.Primary\">Save</GcdsButton>", "<GcdsButton Role=\"GcdsButtonRole.Primary\">Enregistrer</GcdsButton>", ["OnClick"]),
        D<GcdsCard, GcdsCardExample>("card", "Card", "Carte", "card", "carte", DocsCategory.Layout,
            "card", "carte", CardSnippetEnglish, CardSnippetFrench, ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsCheckboxes, GcdsCheckboxesExample>("checkboxes", "Checkboxes", "Cases à cocher", "checkboxes", "cases-cocher", DocsCategory.Forms,
            "checkboxes", "cases-cocher", CheckboxesSnippetEnglish, CheckboxesSnippetFrench, FormEvents, bind: true),
        D<GcdsContainer, GcdsContainerExample>("container", "Container", "Conteneur", "container", "conteneur", DocsCategory.Layout,
            "container", "conteneur", "<GcdsContainer Size=\"md\"><GcdsText>Container content</GcdsText></GcdsContainer>", "<GcdsContainer Size=\"md\"><GcdsText>Contenu du conteneur</GcdsText></GcdsContainer>", []),
        D<GcdsDateInput, GcdsDateInputExample>("date-input", "Date input", "Champ de date", "date-input", "champ-date", DocsCategory.Forms,
            "date-input", "champ-date", DateInputSnippetEnglish, DateInputSnippetFrench, FormEvents, bind: true),
        D<GcdsDateModified, GcdsDateModifiedExample>("date-modified", "Date modified", "Date de modification", "date-modified", "date-de-modification", DocsCategory.Data,
            "date-modified", "date-de-modification", "<GcdsDateModified>2026-08-26</GcdsDateModified>", "<GcdsDateModified>2026-08-26</GcdsDateModified>", []),
        D<GcdsDetails, GcdsDetailsExample>("details", "Details", "Détails", "details", "details", DocsCategory.Layout,
            "details", "details", "<GcdsDetails DetailsTitle=\"More information\"><GcdsText>Helpful details.</GcdsText></GcdsDetails>", "<GcdsDetails DetailsTitle=\"Renseignements supplémentaires\"><GcdsText>Détails utiles.</GcdsText></GcdsDetails>", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsDialog, GcdsDialogExample>("dialog", "Dialog", "Boîte de dialogue", "dialog", "boite-de-dialogue", DocsCategory.Feedback,
            DialogReference, DialogReference, DialogSnippetEnglish, DialogSnippetFrench, ["OnOpen", "OnCancel", "OnClose"]),
        D<GcdsErrorMessage, GcdsErrorMessageExample>("error-message", "Error message", "Message d’erreur", "error-message", "message-derreur", DocsCategory.Feedback,
            "error-message", "message-derreur", "<GcdsErrorMessage>Enter a value.</GcdsErrorMessage>", "<GcdsErrorMessage>Saisissez une valeur.</GcdsErrorMessage>", []),
        D<GcdsErrorSummary, GcdsErrorSummaryExample>("error-summary", "Error summary", "Résumé des erreurs", "error-summary", "resume-de-erreurs", DocsCategory.Feedback,
            "error-summary", "resume-de-erreurs", ErrorSummarySnippetEnglish, ErrorSummarySnippetFrench, ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsFieldset, GcdsFieldsetExample>("fieldset", "Fieldset", "Groupe de champs", "fieldset", "groupe-champs", DocsCategory.Forms,
            "fieldset", "groupe-champs", "<GcdsFieldset Legend=\"Contact\" LegendSize=\"h2\">...</GcdsFieldset>", "<GcdsFieldset Legend=\"Coordonnées\" LegendSize=\"h2\">...</GcdsFieldset>", []),
        D<GcdsFileUploader, GcdsFileUploaderExample>("file-uploader", "File uploader", "Téléverseur de fichiers", "file-uploader", "televerseur-fichiers", DocsCategory.Forms,
            "file-uploader", "televerseur-fichiers", "<GcdsFileUploader Id=\"files\" Name=\"files\" Label=\"Documents\" @bind-Value=\"model.Files\" />", "<GcdsFileUploader Id=\"fichiers\" Name=\"fichiers\" Label=\"Documents\" @bind-Value=\"model.Fichiers\" />", [.. FormEvents, "OnRemoveFile"], bind: true),
        D<GcdsFooter, GcdsFooterExample>("footer", "Footer", "Pied de page", "footer", "pied-de-page", DocsCategory.Branding,
            "footer", "pied-de-page", FooterSnippetEnglish, FooterSnippetFrench, ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsGrid, GcdsGridExample>("grid", "Grid", "Grille", "grid", "grille", DocsCategory.Layout,
            "grid", "grille", "<GcdsGrid Columns=\"1fr 1fr\"><GcdsText>First column</GcdsText><GcdsText>Second column</GcdsText></GcdsGrid>", "<GcdsGrid Columns=\"1fr 1fr\"><GcdsText>Première colonne</GcdsText><GcdsText>Deuxième colonne</GcdsText></GcdsGrid>", []),
        D<GcdsGridCol, GcdsGridColExample>("grid-col", "Grid column", "Colonne de grille", "grid-col", "colonne-grille", DocsCategory.Supporting,
            "grid", "grille", "<GcdsGridCol Desktop=\"6\"><GcdsText>Grid column</GcdsText></GcdsGridCol>", "<GcdsGridCol Desktop=\"6\"><GcdsText>Colonne de grille</GcdsText></GcdsGridCol>", []),
        D<GcdsHeader, GcdsHeaderExample>("header", "Header", "En-tête", "header", "en-tete", DocsCategory.Branding,
            "header", "en-tete", "<GcdsHeader Lang=\"en\" LangHref=\"/fr\" SkipToHref=\"#main\" />", "<GcdsHeader Lang=\"fr\" LangHref=\"/en\" SkipToHref=\"#main\" />", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsHeading, GcdsHeadingExample>("heading", "Heading", "Titre", "heading", "titre", DocsCategory.Layout,
            "heading", "titre", "<GcdsHeading Tag=\"h2\">Section heading</GcdsHeading>", "<GcdsHeading Tag=\"h2\">Titre de section</GcdsHeading>", []),
        D<GcdsHint, GcdsHintExample>("hint", "Hint", "Indice", "hint", "indice", DocsCategory.Supporting,
            "input", "champ-saisie", "<GcdsHint>Helpful context.</GcdsHint>", "<GcdsHint>Contexte utile.</GcdsHint>", []),
        D<GcdsIcon, GcdsIconExample>("icon", "Icon", "Icône", "icon", "icone", DocsCategory.Layout,
            "icon", "icone", "<GcdsIcon Name=\"info-circle\" Label=\"Information\" />", "<GcdsIcon Name=\"info-circle\" Label=\"Information\" />", []),
        D<GcdsInput, GcdsInputExample>("input", "Input", "Champ de saisie", "input", "champ-saisie", DocsCategory.Forms,
            "input", "champ-saisie", "<GcdsInput Id=\"email\" Name=\"email\" Label=\"Email address\" @bind-Value=\"model.Email\" />", "<GcdsInput Id=\"courriel\" Name=\"courriel\" Label=\"Adresse courriel\" @bind-Value=\"model.Courriel\" />", [.. FormEvents, "OnSuggestionSelected"], bind: true),
        D<GcdsLabel, GcdsLabelExample>("label", "Label", "Étiquette de champ", "label", "etiquette", DocsCategory.Supporting,
            "input", "champ-saisie", "<GcdsLabel Label=\"Email address\" LabelFor=\"email\"><GcdsText>Email address</GcdsText></GcdsLabel>", "<GcdsLabel Label=\"Adresse courriel\" LabelFor=\"courriel\"><GcdsText>Adresse courriel</GcdsText></GcdsLabel>", []),
        D<GcdsLangToggle, GcdsLangToggleExample>("lang-toggle", "Language toggle", "Bascule de langue", "language-toggle", "bascule-langue", DocsCategory.Navigation,
            "language-toggle", "bascule-de-langue", "<GcdsLangToggle Href=\"/fr\" Lang=\"/fr\" />", "<GcdsLangToggle Href=\"/en\" Lang=\"/en\" />", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsLink, GcdsLinkExample>("link", "Link", "Lien", "link", "lien", DocsCategory.Navigation,
            "link", "lien", "<GcdsLink Href=\"/guide\">Read the guide</GcdsLink>", "<GcdsLink Href=\"/guide\">Lire le guide</GcdsLink>", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsNavGroup, GcdsNavGroupExample>("nav-group", "Navigation group", "Groupe de navigation", "nav-group", "groupe-navigation", DocsCategory.Supporting,
            "side-navigation", "navigation-laterale", "<GcdsNavGroup MenuLabel=\"Guides\" OpenTrigger=\"Guides\">...</GcdsNavGroup>", "<GcdsNavGroup MenuLabel=\"Guides\" OpenTrigger=\"Guides\">...</GcdsNavGroup>", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsNavLink, GcdsNavLinkExample>("nav-link", "Navigation link", "Lien de navigation", "nav-link", "lien-navigation", DocsCategory.Supporting,
            "side-navigation", "navigation-laterale", "<GcdsNavLink Href=\"/components\">Components</GcdsNavLink>", "<GcdsNavLink Href=\"/composants\">Composants</GcdsNavLink>", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsNotice, GcdsNoticeExample>("notice", "Notice", "Avis", "notice", "avis", DocsCategory.Feedback,
            "notice", "avis", "<GcdsNotice NoticeRole=\"info\" NoticeTitle=\"Note\" NoticeTitleTag=\"h2\"><GcdsText>Important information.</GcdsText></GcdsNotice>", "<GcdsNotice NoticeRole=\"info\" NoticeTitle=\"Remarque\" NoticeTitleTag=\"h2\"><GcdsText>Renseignements importants.</GcdsText></GcdsNotice>", []),
        D<GcdsPagination, GcdsPaginationExample>("pagination", "Pagination", "Pagination", "pagination", "pagination", DocsCategory.Navigation,
            "pagination", "pagination", "<GcdsPagination Label=\"Results\" CurrentPage=\"2\" TotalPages=\"5\" Url=\"/results?page={}\" />", "<GcdsPagination Label=\"Résultats\" CurrentPage=\"2\" TotalPages=\"5\" Url=\"/resultats?page={}\" />", ["OnClick", "OnFocus", "OnBlur"]),
        D<GcdsRadios, GcdsRadiosExample>("radios", "Radios", "Boutons radio", "radios", "boutons-radio", DocsCategory.Forms,
            "radios", "boutons-radio", RadiosSnippetEnglish, RadiosSnippetFrench, FormEvents, bind: true),
        D<GcdsSearch, GcdsSearchExample>("search", "Search", "Recherche", "search", "recherche", DocsCategory.Forms,
            "search", "recherche", "<GcdsSearch Id=\"site-search\" Name=\"q\" @bind-Value=\"query\" />", "<GcdsSearch Id=\"recherche-site\" Name=\"q\" @bind-Value=\"requete\" />", [.. FormEvents, "OnSubmit"], bind: true),
        D<GcdsSelect, GcdsSelectExample>("select", "Select", "Liste de sélection", "select", "liste-selection", DocsCategory.Forms,
            "select", "liste-selection", SelectSnippetEnglish, SelectSnippetFrench, FormEvents, bind: true),
        D<GcdsSideNav, GcdsSideNavExample>("side-nav", "Side navigation", "Barre de navigation latérale", "side-navigation", "barre-de-navigation-laterale", DocsCategory.Navigation,
            "side-navigation", "barre-de-navigation-laterale", SideNavSnippetEnglish, SideNavSnippetFrench, []),
        D<GcdsSignature, GcdsSignatureExample>("signature", "Signature", "Signature", "signature", "signature", DocsCategory.Branding,
            "signature", "signature", "<GcdsSignature Lang=\"en\" Type=\"signature\" Variant=\"colour\" HasLink />", "<GcdsSignature Lang=\"fr\" Type=\"signature\" Variant=\"colour\" HasLink />", ["OnClick"]),
        D<GcdsSrOnly, GcdsSrOnlyExample>("sr-only", "Screenreader-only", "Lecteur d’écran seulement", "screenreader-only", "lecteur-ecran-seulement", DocsCategory.Supporting,
            "screenreader-only", "lecteur-ecran-seulement", "<GcdsSrOnly>Additional context</GcdsSrOnly>", "<GcdsSrOnly>Contexte supplémentaire</GcdsSrOnly>", []),
        D<GcdsStepper, GcdsStepperExample>("stepper", "Stepper", "Indicateur d’étapes", "stepper", "indicateur-detape", DocsCategory.Data,
            "stepper", "indicateur-detape", "<GcdsStepper CurrentStep=\"2\" TotalSteps=\"4\">Review your application</GcdsStepper>", "<GcdsStepper CurrentStep=\"2\" TotalSteps=\"4\">Vérifiez votre demande</GcdsStepper>", []),
        D<GcdsTable, GcdsTableExample>("table", "Table", "Tableau", "table", "tableau", DocsCategory.Data,
            "table", "tableau", TableSnippetEnglish, TableSnippetFrench, ["OnTableStateChange"]),
        D<GcdsTag, GcdsTagExample>("tag", "Tag", "Étiquette de contenu", "tag", "etiquette-contenu", DocsCategory.Layout,
            "https://github.com/cds-snc/gcds-components/blob/ce31341accbf4c5d902d32eb9c095e81297fb717/packages/web/src/components/gcds-tag/readme.md",
            "https://github.com/cds-snc/gcds-components/blob/ce31341accbf4c5d902d32eb9c095e81297fb717/packages/web/src/components/gcds-tag/readme.md",
            "<GcdsTag Color=\"green\" Size=\"regular\" TooltipPosition=\"top\">Approved</GcdsTag>",
            "<GcdsTag Color=\"green\" Size=\"regular\" TooltipPosition=\"top\">Approuvé</GcdsTag>", []),
        D<GcdsText, GcdsTextExample>("text", "Text", "Texte", "text", "texte", DocsCategory.Layout,
            "text", "texte", "<GcdsText>Body text.</GcdsText>", "<GcdsText>Corps du texte.</GcdsText>", []),
        D<GcdsTextarea, GcdsTextareaExample>("textarea", "Textarea", "Zone de texte", "textarea", "zone-texte", DocsCategory.Forms,
            "textarea", "zone-texte", "<GcdsTextarea Id=\"summary\" Name=\"summary\" Label=\"Summary\" @bind-Value=\"model.Summary\" />", "<GcdsTextarea Id=\"resume\" Name=\"resume\" Label=\"Résumé\" @bind-Value=\"model.Resume\" />", FormEvents, bind: true),
        D<GcdsTopNav, GcdsTopNavExample>("top-nav", "Top navigation", "Barre de navigation supérieure", "top-navigation", "barre-de-navigation-superieure", DocsCategory.Navigation,
            "top-navigation", "barre-de-navigation-superieure", TopNavSnippetEnglish, TopNavSnippetFrench, []),
        D<GcdsTopicMenu, GcdsTopicMenuExample>("topic-menu", "Theme and topic menu", "Menu thématique", "theme-topic-menu", "menu-thematique", DocsCategory.Navigation,
            "theme-topic-menu", "menu-thematique", "<GcdsTopicMenu Lang=\"en\" Home />", "<GcdsTopicMenu Lang=\"fr\" Home />", [])
    ];

    public static DocsComponentDescriptor? Find(DocsLanguage language, string slug) =>
        All.FirstOrDefault(item => string.Equals(item.SlugFor(language), slug, StringComparison.OrdinalIgnoreCase));

    public static DocsComponentDescriptor? FindByKey(string key) =>
        All.FirstOrDefault(item => item.Key == key);

    public static DocsComponentDescriptor? FindByPath(string relativePath)
    {
        var language = DocsLanguageExtensions.FromPath(relativePath);
        var slug = relativePath.Trim('/').Split('/').LastOrDefault();
        return slug is null ? null : Find(language, slug);
    }

    public static LocalizedText CategoryName(DocsCategory category) => category switch
    {
        DocsCategory.Forms => new("Forms", "Formulaires"),
        DocsCategory.Navigation => new("Navigation", "Navigation"),
        DocsCategory.Layout => new("Layout and content", "Mise en page et contenu"),
        DocsCategory.Feedback => new("Feedback", "Rétroaction"),
        DocsCategory.Branding => new("Page and branding", "Page et image de marque"),
        DocsCategory.Data => new("Data and progress", "Données et progression"),
        _ => new("Supporting elements", "Éléments de soutien")
    };

    private static DocsComponentDescriptor D<TWrapper, TExample>(
        string key, string enTitle, string frTitle, string enSlug, string frSlug,
        DocsCategory category, string officialEn, string officialFr,
        string snippetEn, string snippetFr, IReadOnlyList<string> events,
        bool bind = false, bool asset = false)
        where TWrapper : IComponent
        where TExample : IComponent
    {
        var notes = asset
            ? new LocalizedText(
                "This utility renders no UI. Place it once in App.razor to load the pinned GCDS stylesheet and module.",
                "Cet utilitaire ne produit aucune interface. Placez-le une fois dans App.razor pour charger la feuille de style et le module GCDS épinglés.")
            : bind
                ? new LocalizedText(
                    "This wrapper derives from InputBase and participates in EditForm validation.",
                    "Cet adaptateur dérive d’InputBase et participe à la validation EditForm.")
                : new LocalizedText(
                    "Use AdditionalAttributes for upstream attributes that do not yet have a typed parameter.",
                    "Utilisez AdditionalAttributes pour les attributs en amont qui n’ont pas encore de paramètre typé.");

        return new(
            key, typeof(TWrapper), typeof(TExample), new(enTitle, frTitle), new(enSlug, frSlug),
            category, officialEn, officialFr, snippetEn, snippetFr, notes,
            ReadDefaults(typeof(TWrapper)), events, bind, asset);
    }

    private static IReadOnlyDictionary<string, string> ReadDefaults(Type wrapperType)
    {
        var instance = Activator.CreateInstance(wrapperType);
        if (instance is null) return new Dictionary<string, string>();

        return wrapperType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.GetCustomAttribute<ParameterAttribute>() is not null)
            .Where(property => property.PropertyType != typeof(RenderFragment))
            .Where(property => !property.PropertyType.IsGenericType ||
                property.PropertyType.GetGenericTypeDefinition() != typeof(EventCallback<>))
            .Select(property => (property.Name, Value: property.GetValue(instance)))
            .Where(item => item.Value is not null)
            .ToDictionary(
                item => item.Name,
                item => item.Value is IFormattable formattable
                    ? formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty
                    : item.Value!.ToString() ?? string.Empty);
    }
}
