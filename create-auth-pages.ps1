$root = $PSScriptRoot

function Write-File($path, $content) {
    $fullPath = Join-Path $root $path
    $dir = Split-Path $fullPath -Parent
    if (!(Test-Path $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($fullPath, $content, [System.Text.UTF8Encoding]::new($false))
    Write-Host "OK: $path" -ForegroundColor Green
}

Write-File "src\NasimHesab.Web\Components\Pages\Auth\Login.razor" @'
@page "/login"
@layout EmptyLayout
@inject AuthService AuthService
@inject NavigationManager Nav

<PageTitle>ورود - نسیم حساب</PageTitle>

<MudContainer MaxWidth="MaxWidth.Small" Class="d-flex align-center justify-center" Style="min-height:100vh">
    <MudPaper Class="pa-8 rounded-xl" Elevation="3" Style="width:100%;max-width:420px">

        <MudStack AlignItems="AlignItems.Center" Spacing="1" Class="mb-6">
            <MudIcon Icon="@Icons.Material.Filled.AccountBalanceWallet"
                     Color="Color.Primary" Style="font-size:2.5rem" />
            <MudText Typo="Typo.h5" Class="nh-brand">نسیم حساب</MudText>
            <MudText Typo="Typo.body2" Color="Color.Secondary">ورود به حساب کاربری</MudText>
        </MudStack>

        @if (!string.IsNullOrEmpty(_error))
        {
            <MudAlert Severity="Severity.Error" Class="mb-4" Dense="true">@_error</MudAlert>
        }

        <MudTextField @bind-Value="_email"
                      Label="ایمیل"
                      InputType="InputType.Email"
                      Variant="Variant.Outlined"
                      Class="mb-4"
                      Disabled="_loading" />

        <MudTextField @bind-Value="_password"
                      Label="رمز عبور"
                      InputType="InputType.Password"
                      Variant="Variant.Outlined"
                      Class="mb-6"
                      Disabled="_loading" />

        <MudButton Variant="Variant.Filled"
                   Color="Color.Primary"
                   FullWidth="true"
                   Size="Size.Large"
                   OnClick="HandleLogin"
                   Disabled="_loading">
            @if (_loading)
            {
                <MudProgressCircular Size="Size.Small" Indeterminate="true" Class="ml-2" />
            }
            ورود
        </MudButton>

        <MudDivider Class="my-4" />

        <MudText Typo="Typo.body2" Align="Align.Center">
            حساب کاربری ندارید؟
            <MudLink Href="/register">ثبت‌نام</MudLink>
        </MudText>

    </MudPaper>
</MudContainer>

@code {
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _error = string.Empty;
    private bool _loading;

    private async Task HandleLogin()
    {
        _error = string.Empty;
        _loading = true;
        var (success, error) = await AuthService.LoginAsync(_email, _password);
        _loading = false;
        if (success)
            Nav.NavigateTo("/");
        else
            _error = error ?? "خطای ناشناخته";
    }
}
'@

Write-File "src\NasimHesab.Web\Components\Pages\Auth\Register.razor" @'
@page "/register"
@layout EmptyLayout
@inject AuthService AuthService
@inject NavigationManager Nav

<PageTitle>ثبت‌نام - نسیم حساب</PageTitle>

<MudContainer MaxWidth="MaxWidth.Small" Class="d-flex align-center justify-center" Style="min-height:100vh">
    <MudPaper Class="pa-8 rounded-xl" Elevation="3" Style="width:100%;max-width:460px">

        <MudStack AlignItems="AlignItems.Center" Spacing="1" Class="mb-6">
            <MudIcon Icon="@Icons.Material.Filled.AccountBalanceWallet"
                     Color="Color.Primary" Style="font-size:2.5rem" />
            <MudText Typo="Typo.h5" Class="nh-brand">نسیم حساب</MudText>
            <MudText Typo="Typo.body2" Color="Color.Secondary">ایجاد حساب جدید</MudText>
        </MudStack>

        @if (!string.IsNullOrEmpty(_error))
        {
            <MudAlert Severity="Severity.Error" Class="mb-4" Dense="true">@_error</MudAlert>
        }

        <MudTextField @bind-Value="_fullName"
                      Label="نام و نام خانوادگی"
                      Variant="Variant.Outlined"
                      Class="mb-3"
                      Disabled="_loading" />

        <MudTextField @bind-Value="_companyName"
                      Label="نام شرکت / کسب‌وکار"
                      Variant="Variant.Outlined"
                      Class="mb-3"
                      Disabled="_loading" />

        <MudTextField @bind-Value="_email"
                      Label="ایمیل"
                      InputType="InputType.Email"
                      Variant="Variant.Outlined"
                      Class="mb-3"
                      Disabled="_loading" />

        <MudTextField @bind-Value="_phoneNumber"
                      Label="شماره تلفن (09123456789)"
                      Variant="Variant.Outlined"
                      Class="mb-3"
                      Disabled="_loading" />

        <MudTextField @bind-Value="_password"
                      Label="رمز عبور (حداقل 6 کاراکتر)"
                      InputType="InputType.Password"
                      Variant="Variant.Outlined"
                      Class="mb-6"
                      Disabled="_loading" />

        <MudButton Variant="Variant.Filled"
                   Color="Color.Primary"
                   FullWidth="true"
                   Size="Size.Large"
                   OnClick="HandleRegister"
                   Disabled="_loading">
            @if (_loading)
            {
                <MudProgressCircular Size="Size.Small" Indeterminate="true" Class="ml-2" />
            }
            ثبت‌نام
        </MudButton>

        <MudDivider Class="my-4" />

        <MudText Typo="Typo.body2" Align="Align.Center">
            قبلاً ثبت‌نام کرده‌اید؟
            <MudLink Href="/login">ورود</MudLink>
        </MudText>

    </MudPaper>
</MudContainer>

@code {
    private string _fullName = string.Empty;
    private string _companyName = string.Empty;
    private string _email = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _password = string.Empty;
    private string _error = string.Empty;
    private bool _loading;

    private async Task HandleRegister()
    {
        _error = string.Empty;
        _loading = true;
        var (success, error) = await AuthService.RegisterAsync(
            _fullName, _email, _phoneNumber, _password, _companyName);
        _loading = false;
        if (success)
            Nav.NavigateTo("/");
        else
            _error = error ?? "خطای ناشناخته";
    }
}
'@

Write-File "src\NasimHesab.Web\Components\Layout\EmptyLayout.razor" @'
@inherits LayoutComponentBase

<MudThemeProvider />
<MudPopoverProvider />
<MudDialogProvider />
<MudSnackbarProvider />

@Body
'@

Write-Host "Done." -ForegroundColor Cyan
