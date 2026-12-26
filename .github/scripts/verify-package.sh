#!/usr/bin/env bash
set -euo pipefail

package="$1"
version="$2"
core_version="$(tr -d '\r\n' < "$GITHUB_WORKSPACE/version.txt")"
for framework in net10.0 net11.0; do
    smoke="$RUNNER_TEMP/$package.PackageSmokeTest/$framework"
    project="$smoke/PackageSmokeTest.csproj"
    unzip -Z1 "artifacts/$package.$version.nupkg" | grep -Fx "lib/$framework/$package.dll"
    dotnet new blazorwasm --name PackageSmokeTest --output "$smoke" --framework "$framework" --no-restore
    dotnet add "$project" package "$package" --version "$version" --no-restore
    printf '\n@using GcdsWrapper.Blazor\n' >> "$smoke/_Imports.razor"
    printf '@page "/"\n<GcdsAssets />\n' > "$smoke/Pages/Home.razor"
    if [[ "$package" == GcdsWrapper.Blazor.Markdown ]]; then
        echo '@using GcdsWrapper.Blazor.Markdown' >> "$smoke/_Imports.razor"
        echo '<GcdsMarkdown Value="# Package smoke test" HeadingLevelOffset="1" />' >> "$smoke/Pages/Home.razor"
    fi

    dotnet restore "$project" -p:RestoreAdditionalProjectSources="$GITHUB_WORKSPACE/artifacts"
    assets="$smoke/obj/project.assets.json"
    grep -Fq "\"lib/$framework/$package.dll\":" "$assets"
    if [[ "$package" == GcdsWrapper.Blazor.Markdown ]]; then
        grep -Fq "\"GcdsWrapper.Blazor\": \"$core_version\"" "$assets"
        grep -Fq "\"lib/$framework/GcdsWrapper.Blazor.dll\":" "$assets"
    fi
    dotnet publish "$project" -c Release --no-restore
    test -f "$smoke/bin/Release/$framework/publish/wwwroot/_content/GcdsWrapper.Blazor/gcdsInterop.js"
done
