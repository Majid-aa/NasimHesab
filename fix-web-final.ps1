$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

# 1. Routes.razor - add CascadingAuthenticationState
Write-File "src\NasimHesab.Web\Components\Routes.razor" @'
@rendermode InteractiveServer
@using Microsoft.AspNetCore.Components.Authorization

<CascadingAuthenticationState>
    <Router AppAssembly="typeof(Program).Assembly" NotFoundPage="typeof(Pages.NotFound)">
        <Found Context="routeData">
            <AuthorizeRouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)">
                <NotAuthorized>
                    <RedirectToLogin />
                </NotAuthorized>
            </AuthorizeRouteView>
            <FocusOnNavigate RouteData="routeData" Selector="h1" />
        </Found>
    </Router>
</CascadingAuthenticationState>
'@

# 2. RedirectToLogin component
Write-File "src\NasimHesab.Web\Components\RedirectToLogin.razor" @'
@inject NavigationManager Nav

@code {
    protected override void OnInitialized()
    {
        Nav.NavigateTo("/login", forceLoad: false);
    }
}
'@

# 3. _Imports.razor - add Authorization using
Write-File "src\NasimHesab.Web\Components\_Imports.razor" @'
@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Authorization
@using Microsoft.AspNetCore.Components.Authorization
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using static Microsoft.AspNetCore.Components.Web.RenderMode
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.JSInterop
@using MudBlazor
@using NasimHesab.Web
@using NasimHesab.Web.Components
@using NasimHesab.Web.Components.Layout
@using NasimHesab.Web.Services
'@

# 4. MainLayout.razor - add user menu (name + role + logout)
Write-File "src\NasimHesab.Web\Components\Layout\MainLayout.razor" @'
@inherits LayoutComponentBase
@inject AuthService AuthService
@inject NavigationManager Nav

<MudThemeProvider Theme="@_theme" />
<MudPopoverProvider />
<MudDialogProvider />
<MudSnackbarProvider />

<MudLayout>
    <MudAppBar Elevation="0" Color="Color.Surface" Class="nh-appbar">
        <MudIconButton Icon="@Icons.Material.Filled.Menu" Color="Color.Inherit" Edge="Edge.Start"
                       OnClick="@ToggleDrawer" />
        <MudStack Row="true" AlignItems="AlignItems.Center" Spacing="2" Class="mr-4">
            <MudIcon Icon="@Icons.Material.Filled.AccountBalanceWallet" Color="Color.Primary" Size="Size.Medium" />
            <MudText Typo="Typo.h6" Class="nh-brand">نسیم حساب</MudText>
        </MudStack>
        <MudSpacer />
        <AuthorizeView>
            <Authorized>
                <MudStack Row="true" AlignItems="AlignItems.Center" Spacing="2">
                    <MudIcon Icon="@Icons.Material.Filled.Person" Color="Color.Primary" Size="Size.Small" />
                    <MudText Typo="Typo.body2">@context.User.Identity?.Name</MudText>
                    <MudChip T="string" Size="Size.Small" Color="Color.Primary" Variant="Variant.Outlined">
                        @context.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
                    </MudChip>
                    <MudIconButton Icon="@Icons.Material.Filled.Logout"
                                   Color="Color.Default"
                                   Size="Size.Small"
                                   OnClick="HandleLogout"
                                   Title="خروج" />
                </MudStack>
            </Authorized>
        </AuthorizeView>
    </MudAppBar>

    <MudDrawer @bind-Open="_drawerOpen" Elevation="0" Variant="DrawerVariant.Responsive" Anchor="Anchor.End" Class="nh-drawer">
        <MudDrawerHeader Class="nh-drawer-header">
            <MudText Typo="Typo.subtitle1" Class="nh-drawer-title">منوی اصلی</MudText>
        </MudDrawerHeader>
        <MudNavMenu Class="nh-nav-menu">
            <MudNavLink Href="/" Match="NavLinkMatch.All" Icon="@Icons.Material.Filled.Dashboard">
                داشبورد
            </MudNavLink>
            <MudNavGroup Title="حسابداری مالی" Icon="@Icons.Material.Filled.AccountBalance" Expanded="true">
                <MudNavLink Href="/accounts" Icon="@Icons.Material.Filled.AccountTree">
                    درخت حساب‌ها
                </MudNavLink>
                <MudNavLink Href="/journal-entries" Icon="@Icons.Material.Filled.Receipt">
                    اسناد حسابداری
                </MudNavLink>
                <MudNavLink Href="/fiscal-years" Icon="@Icons.Material.Filled.CalendarMonth">
                    سال‌های مالی
                </MudNavLink>
            </MudNavGroup>
            <MudNavGroup Title="بازرگانی" Icon="@Icons.Material.Filled.ShoppingCart" Expanded="true">
                <MudNavLink Href="/invoices" Icon="@Icons.Material.Filled.Receipt">
                    فاکتورها
                </MudNavLink>
            </MudNavGroup>
        </MudNavMenu>
    </MudDrawer>

    <MudMainContent Class="nh-main-content">
        <MudContainer MaxWidth="MaxWidth.ExtraLarge" Class="mt-6 mb-6">
            @Body
        </MudContainer>
    </MudMainContent>
</MudLayout>

@code {
    private bool _drawerOpen = true;

    private async Task HandleLogout()
    {
        await AuthService.LogoutAsync();
        Nav.NavigateTo("/login", forceLoad: true);
    }

    private MudTheme _theme = new MudTheme
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#3B4DE0",
            PrimaryDarken = "#2E3CB8",
            PrimaryLighten = "#5C6BEF",
            Secondary = "#00B8A9",
            Tertiary = "#FF7849",
            Background = "#F4F6FB",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#1F2330",
            DrawerBackground = "#FFFFFF",
            DrawerText = "#3A3F52",
            DrawerIcon = "#6B7280",
            TextPrimary = "#1F2330",
            TextSecondary = "#6B7280",
            Success = "#1FA97A",
            Error = "#E5484D",
            Warning = "#F5A524",
            Info = "#3B82F6",
            LinesDefault = "#E5E7EB",
            TableLines = "#EEF0F4",
            BackgroundGray = "#F4F6FB"
        },
        Typography = new Typography
        {
            Default = new DefaultTypography
            {
                FontFamily = new[] { "Vazirmatn", "Tahoma", "Arial", "sans-serif" }
            },
            H4 = new H4Typography
            {
                FontFamily = new[] { "Vazirmatn", "Tahoma", "Arial", "sans-serif" },
                FontWeight = "700"
            },
            H6 = new H6Typography
            {
                FontFamily = new[] { "Vazirmatn", "Tahoma", "Arial", "sans-serif" },
                FontWeight = "600"
            }
        },
        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "10px",
            DrawerWidthLeft = "280px",
            DrawerWidthRight = "280px"
        }
    };

    private void ToggleDrawer()
    {
        _drawerOpen = !_drawerOpen;
    }
}
'@

Write-Host "Done. Run: dotnet build" -ForegroundColor Cyan
