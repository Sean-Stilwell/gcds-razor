#!/usr/bin/env bash
set -euo pipefail

template_package="$(find artifacts -maxdepth 1 -name 'GcdsWrapper.Blazor.Templates.*.nupkg' -print -quit)"
test -n "$template_package"
unzip -Z1 "$template_package" | grep -Fx 'content/gcds-blazor-basic/.template.config/template.json'
unzip -Z1 "$template_package" | grep -Fx 'content/gcds-blazor-basic/THIRD-PARTY-NOTICES.md'
dotnet new install "$template_package"
dotnet new list gcds-blazor-basic | grep 'gcds-blazor-basic'

root="$RUNNER_TEMP/GcdsWrapper.TemplateSmokeTest"
core_version="$(dotnet msbuild GcdsWrapper.Blazor/GcdsWrapper.Blazor.csproj -getProperty:Version -nologo)"
dotnet new gcds-blazor-basic --name DefaultApp --output "$root/default"
grep -Fq '<TargetFramework>net10.0</TargetFramework>' "$root/default/DefaultApp.csproj"

verify_routes() (
    local smoke="$1" url="$2"
    dotnet run --project "$smoke/RenamedBasicPage.csproj" \
      -c Release --no-build --urls "$url" \
      >"$RUNNER_TEMP/gcds-template-server.log" 2>&1 &
    server_pid=$!
    trap 'kill "$server_pid" 2>/dev/null || true' EXIT

    ready=false
    for attempt in {1..30}; do
      if curl --fail --silent "$url/en" >/dev/null; then
        ready=true
        break
      fi
      sleep 1
    done
    if [[ "$ready" != "true" ]]; then
      cat "$RUNNER_TEMP/gcds-template-server.log"
      exit 1
    fi

    english="$(google-chrome --headless --disable-gpu --no-sandbox \
      --virtual-time-budget=12000 --dump-dom "$url/en" 2>/dev/null)"
    french="$(google-chrome --headless --disable-gpu --no-sandbox \
      --virtual-time-budget=12000 --dump-dom "$url/fr" 2>/dev/null)"

    grep -q '<html lang="en"' <<<"$english"
    grep -q '<title>Basic page</title>' <<<"$english"
    grep -q '<gcds-header' <<<"$english"
    grep -q 'skip-to-href="#main-content"' <<<"$english"
    grep -q '<html lang="fr"' <<<"$french"
    grep -q '<title>Page de base</title>' <<<"$french"
    grep -q '<gcds-footer' <<<"$french"
    grep -q 'id="main-content"' <<<"$french"
)

for framework in net10.0 net11.0; do
    smoke="$root/$framework"
    project="$smoke/RenamedBasicPage.csproj"
    dotnet new gcds-blazor-basic --framework "$framework" --name RenamedBasicPage --output "$smoke"
    test -f "$smoke/THIRD-PARTY-NOTICES.md"
    if grep -R -n 'GcdsBasicPage' "$smoke"; then exit 1; fi
    grep -Fq "<TargetFramework>$framework</TargetFramework>" "$project"
    grep -Fq "PackageReference Include=\"GcdsWrapper.Blazor\" Version=\"$core_version\"" "$project"
    grep -q '@page "/en"' "$smoke/Pages/BasicPageEnglish.razor"
    grep -q '@page "/fr"' "$smoke/Pages/BasicPageFrench.razor"

    dotnet restore "$project" -p:RestoreAdditionalProjectSources="$GITHUB_WORKSPACE/artifacts"
    grep -Fq "\"lib/$framework/GcdsWrapper.Blazor.dll\":" "$smoke/obj/project.assets.json"
    dotnet publish "$project" -c Release --no-restore --property:TreatWarningsAsErrors=true
    test -f "$smoke/bin/Release/$framework/publish/wwwroot/_content/GcdsWrapper.Blazor/gcdsInterop.js"
    if [[ "$framework" == net10.0 ]]; then
        verify_routes "$smoke" http://127.0.0.1:5147
    else
        verify_routes "$smoke" http://127.0.0.1:5148
    fi
done
