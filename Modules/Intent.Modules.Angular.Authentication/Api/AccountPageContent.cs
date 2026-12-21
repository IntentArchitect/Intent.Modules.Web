using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Intent.Modules.Angular.Authentication.Api
{
    public record AccountMember(string Name, string Type, string Body, bool IsMethod, bool IsPrivateReadOnly)
    {
        public static AccountMember Inject(string name, string type) => new(name, type, $"inject({type})", false, true);
        public static AccountMember Field(string name, string type, string value) => new(name, type, value, false, false);
        public static AccountMember Method(string name, string body) => new(name, "void", body, true, false);
    }

    public record AccountField(string Name, string Label, string InputType, string Autocomplete, string Validators, string Error, string Initial = "''");

    public record AccountLink(string Route, string Text);

    /// <summary>The content of one account Page: its form, links, messages and the code-behind behind them.</summary>
    public class AccountPageContent
    {
        private string _heading;
        private string _intro;
        private AccountField[] _fields = [];
        private string _submitLabel;
        private AccountLink[] _links = [];
        private string _bodyHtml;

        public List<AccountMember> Members { get; } = [];
        public List<(string Name, string ModuleSpecifier)> CodeImports { get; } = [];
        public bool UsesAuthService { get; private set; }

        /// <summary>The code-behind injects the IdentityApi Proxy's service (<see cref="IdentityApi"/>) as <c>identityApi</c>.</summary>
        public bool UsesIdentityApi { get; private set; }

        /// <param name="pageId">The account page id.</param>
        /// <param name="mode">The Authentication mode.</param>
        /// <param name="routeOf">The route of an account page, by its page id, or null when it isn't modelled.</param>
        /// <param name="identityApi">The IdentityApi Proxy's service class name and, by operation id, its method names
        /// (Intent.Angular.HttpClients names a method after its Proxy Operation).</param>
        public static AccountPageContent For(string pageId, AuthenticationMode mode, Func<string, string> routeOf, IdentityApiNames identityApi)
        {
            string Call(string operationId) => $"this.identityApi.{identityApi.MethodOf(operationId)}";
            var login = routeOf(AngularAuthentication.JwtLoginPageId);
            var register = routeOf(AngularAuthentication.JwtRegisterPageId);
            var forgot = routeOf(AngularAuthentication.JwtForgotPasswordPageId);
            var resend = routeOf(AngularAuthentication.JwtResendEmailConfirmationPageId);
            AccountLink Link(string route, string text) => route is null ? null : new AccountLink(route, text);

            var email = new AccountField("email", "Email", "email", "username", "[Validators.required, Validators.email]", "Enter a valid email address.");
            var password = new AccountField("password", "Password", "password", "current-password", "[Validators.required]", "Enter your password.");
            var newPassword = new AccountField("password", "Password", "password", "new-password", "[Validators.required, Validators.minLength(6)]", "Use at least 6 characters.");

            switch (pageId)
            {
                case AngularAuthentication.JwtLoginPageId:
                    return new AccountPageContent
                        {
                            _heading = "Sign in",
                            _intro = "Use your email and password to sign in.",
                            _fields = [email, password],
                            _submitLabel = "Sign in",
                            _links = [Link(forgot, "Forgot your password?"), Link(register, "Create an account"), Link(resend, "Resend email confirmation")]
                        }
                        .WithForm(withSuccess: false)
                        .WithRouting()
                        .WithAuthService()
                        .WithIdentityApi(identityApi.ClassName)
                        .WithSubmit($$"""
                            if (this.form.invalid) {
                              this.form.markAllAsTouched();
                              return;
                            }
                            this.isSubmitting = true;
                            this.errorMessage = null;
                            const { email, password } = this.form.getRawValue();
                            {{Call(IdentityApi.Login)}}({ email, password, twoFactorCode: null, twoFactorRecoveryCode: null }, null, null)
                              .pipe(finalize(() => this.isSubmitting = false))
                              .subscribe({
                                next: response => {
                                  this.auth.startSession(response, email);
                                  this.accountRouter.navigateByUrl(this.accountRoute.snapshot.queryParamMap.get('returnUrl') || '/');
                                },
                                error: () => this.errorMessage = 'Invalid email or password.'
                              });
                            """);

                case AngularAuthentication.JwtRegisterPageId:
                    return new AccountPageContent
                        {
                            _heading = "Create an account",
                            _intro = "Register with your email address. We'll send you a link to confirm it.",
                            _fields = [email, newPassword],
                            _submitLabel = "Register",
                            _links = [Link(login, "Already have an account? Sign in")]
                        }
                        .WithForm(withSuccess: true)
                        .WithIdentityApi(identityApi.ClassName)
                        .WithSubmit(SubmitCall($$"""{{Call(IdentityApi.Register)}}({ email: value.email, password: value.password })""", "'Your account has been created. Check your email to confirm it, then sign in.'", "'Registration failed. The email may already be in use, or the password may not meet the requirements.'"));

                case AngularAuthentication.JwtForgotPasswordPageId:
                    return new AccountPageContent
                        {
                            _heading = "Forgot your password?",
                            _intro = "Enter your email and we'll send you a code to reset your password.",
                            _fields = [email],
                            _submitLabel = "Send reset code",
                            _links = [Link(login, "Back to sign in")]
                        }
                        .WithForm(withSuccess: true)
                        .WithIdentityApi(identityApi.ClassName)
                        .WithSubmit(SubmitCall($$"""{{Call(IdentityApi.ForgotPassword)}}({ email: value.email })""", "'If that email has an account, a reset code is on its way.'", "'The reset code could not be sent. Try again.'"));

                case AngularAuthentication.JwtResetPasswordPageId:
                    return new AccountPageContent
                        {
                            _heading = "Reset your password",
                            _intro = "Enter the code from the email and choose a new password.",
                            _fields =
                            [
                                email with { Initial = "this.accountRoute.snapshot.queryParamMap.get('email') ?? ''" },
                                new AccountField("resetCode", "Reset code", "text", "one-time-code", "[Validators.required]", "Enter the code from the email.", "this.accountRoute.snapshot.queryParamMap.get('code') ?? ''"),
                                newPassword
                            ],
                            _submitLabel = "Reset password",
                            _links = [Link(login, "Back to sign in")]
                        }
                        .WithRouting()
                        .WithForm(withSuccess: true)
                        .WithIdentityApi(identityApi.ClassName)
                        .WithSubmit(SubmitCall($$"""{{Call(IdentityApi.ResetPassword)}}({ email: value.email, resetCode: value.resetCode, newPassword: value.password })""", "'Your password has been reset. You can now sign in.'", "'The password could not be reset. The code may have expired.'"));

                case AngularAuthentication.JwtResendEmailConfirmationPageId:
                    return new AccountPageContent
                        {
                            _heading = "Resend email confirmation",
                            _intro = "Enter your email and we'll send the confirmation link again.",
                            _fields = [email],
                            _submitLabel = "Resend",
                            _links = [Link(login, "Back to sign in")]
                        }
                        .WithForm(withSuccess: true)
                        .WithIdentityApi(identityApi.ClassName)
                        .WithSubmit(SubmitCall($$"""{{Call(IdentityApi.ResendConfirmationEmail)}}({ email: value.email })""", "'If that email has an account, the confirmation link is on its way.'", "'The confirmation email could not be sent. Try again.'"));

                case AngularAuthentication.JwtConfirmEmailPageId:
                    return new AccountPageContent
                        {
                            _heading = "Confirm email",
                            _links = [Link(login, "Sign in")],
                            _bodyHtml = "@if (successMessage) {\n  <p class=\"account-success\" role=\"status\">{{ successMessage }}</p>\n}\n@if (errorMessage) {\n  <p class=\"account-error\" role=\"alert\">{{ errorMessage }}</p>\n}\n@if (!successMessage && !errorMessage) {\n  <p>Confirming your email...</p>\n}"
                        }
                        .WithRouting()
                        .WithMessages(withSuccess: true)
                        .WithIdentityApi(identityApi.ClassName)
                        .WithMethod("ngOnInit", $$"""
                            const userId = this.accountRoute.snapshot.queryParamMap.get('userId');
                            const code = this.accountRoute.snapshot.queryParamMap.get('code');
                            if (!userId || !code) {
                              this.errorMessage = 'The confirmation link is incomplete.';
                              return;
                            }
                            {{Call(IdentityApi.ConfirmEmail)}}(userId, code, this.accountRoute.snapshot.queryParamMap.get('changedEmail'))
                              .subscribe({
                                next: () => this.successMessage = 'Thank you for confirming your email.',
                                error: () => this.errorMessage = 'Your email could not be confirmed. The link may have expired.'
                              });
                            """);

                case AngularAuthentication.AccessDeniedPageId:
                    return new AccountPageContent
                    {
                        _heading = "Access denied",
                        _bodyHtml = "<p>You don't have permission to view this page.</p>",
                        _links = [new AccountLink("/", "Go to the home page")]
                    };

                default:
                    return null;
            }
        }

        private static string SubmitCall(string call, string success, string failure) => $$"""
            if (this.form.invalid) {
              this.form.markAllAsTouched();
              return;
            }
            this.isSubmitting = true;
            this.errorMessage = null;
            this.successMessage = null;
            const value = this.form.getRawValue();
            {{call}}
              .pipe(finalize(() => this.isSubmitting = false))
              .subscribe({
                next: () => this.successMessage = {{success}},
                error: () => this.errorMessage = {{failure}}
              });
            """;

        private AccountPageContent WithRouting()
        {
            CodeImports.Add(("inject", "@angular/core"));
            CodeImports.Add(("Router", "@angular/router"));
            CodeImports.Add(("ActivatedRoute", "@angular/router"));
            Members.Insert(0, AccountMember.Inject("accountRoute", "ActivatedRoute"));
            Members.Insert(0, AccountMember.Inject("accountRouter", "Router"));
            return this;
        }

        /// <summary>Injects AuthService as <c>auth</c>, for a page that starts the session.</summary>
        private AccountPageContent WithAuthService()
        {
            UsesAuthService = true;
            CodeImports.Add(("inject", "@angular/core"));
            Members.Insert(0, AccountMember.Inject("auth", "AuthService"));
            return this;
        }

        /// <summary>Injects the IdentityApi Proxy's service as <c>identityApi</c>, for a page that calls the Identity API.</summary>
        private AccountPageContent WithIdentityApi(string className)
        {
            UsesIdentityApi = true;
            CodeImports.Add(("inject", "@angular/core"));
            Members.Insert(0, AccountMember.Inject("identityApi", className));
            return this;
        }

        private AccountPageContent WithMessages(bool withSuccess)
        {
            Members.Add(AccountMember.Field("errorMessage", "string | null", "null"));
            if (withSuccess)
            {
                Members.Add(AccountMember.Field("successMessage", "string | null", "null"));
            }

            return this;
        }

        private AccountPageContent WithForm(bool withSuccess)
        {
            WithMessages(withSuccess);
            CodeImports.Add(("FormControl", "@angular/forms"));
            CodeImports.Add(("FormGroup", "@angular/forms"));
            CodeImports.Add(("Validators", "@angular/forms"));
            CodeImports.Add(("finalize", "rxjs"));
            var type = $"FormGroup<{{ {string.Join("; ", _fields.Select(f => $"{f.Name}: FormControl<string>"))} }}>";
            var controls = string.Join($",{Environment.NewLine}", _fields.Select(f => $"  {f.Name}: new FormControl({f.Initial}, {{ nonNullable: true, validators: {f.Validators} }})"));
            Members.Add(AccountMember.Field("form", type, $"new FormGroup({{{Environment.NewLine}{controls}{Environment.NewLine}}})"));
            Members.Add(AccountMember.Field("isSubmitting", "boolean", "false"));
            return this;
        }

        private AccountPageContent WithSubmit(string body) => WithMethod("submit", body);

        private AccountPageContent WithMethod(string name, string body)
        {
            Members.Add(AccountMember.Method(name, body));
            return this;
        }

        public IEnumerable<(string Name, string ModuleSpecifier)> ComponentImports(bool material)
        {
            if (_fields.Length > 0)
            {
                yield return ("ReactiveFormsModule", "@angular/forms");
            }

            if (_links.Any(l => l is not null))
            {
                yield return ("RouterLink", "@angular/router");
            }

            if (!material)
            {
                yield break;
            }

            yield return ("MatCardModule", "@angular/material/card");
            yield return ("MatButtonModule", "@angular/material/button");
            if (_fields.Length > 0)
            {
                yield return ("MatFormFieldModule", "@angular/material/form-field");
                yield return ("MatInputModule", "@angular/material/input");
            }
        }

        public string Html(bool material)
        {
            var links = _links.Where(l => l is not null).ToList();
            var body = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(_intro))
            {
                body.AppendLine($"<p class=\"account-intro\">{_intro}</p>");
            }

            if (_bodyHtml is not null)
            {
                body.AppendLine(_bodyHtml);
            }

            if (_fields.Length > 0)
            {
                body.AppendLine("<form [formGroup]=\"form\" (ngSubmit)=\"submit()\" novalidate>");
                foreach (var field in _fields)
                {
                    body.AppendLine(Indent(material ? MaterialField(field) : PlainField(field), 1));
                }

                body.AppendLine("  @if (errorMessage) {");
                body.AppendLine("    <p class=\"account-error\" role=\"alert\">{{ errorMessage }}</p>");
                body.AppendLine("  }");
                if (Members.Any(m => m.Name == "successMessage"))
                {
                    body.AppendLine("  @if (successMessage) {");
                    body.AppendLine("    <p class=\"account-success\" role=\"status\">{{ successMessage }}</p>");
                    body.AppendLine("  }");
                }

                body.AppendLine(material
                    ? $"  <button mat-flat-button color=\"primary\" type=\"submit\" [disabled]=\"isSubmitting\">{_submitLabel}</button>"
                    : $"  <button type=\"submit\" [disabled]=\"isSubmitting\">{_submitLabel}</button>");
                body.AppendLine("</form>");
            }

            var linkHtml = string.Join(Environment.NewLine, links.Select(l => material
                ? $"<a mat-button routerLink=\"{l.Route}\">{l.Text}</a>"
                : $"<a routerLink=\"{l.Route}\">{l.Text}</a>"));

            if (material)
            {
                var result = new StringBuilder();
                result.AppendLine("<mat-card class=\"account-page\">");
                result.AppendLine("  <mat-card-header>");
                result.AppendLine($"    <mat-card-title>{_heading}</mat-card-title>");
                result.AppendLine("  </mat-card-header>");
                result.AppendLine("  <mat-card-content>");
                result.AppendLine(Indent(body.ToString().TrimEnd(), 2));
                result.AppendLine("  </mat-card-content>");
                if (links.Count > 0)
                {
                    result.AppendLine("  <mat-card-actions class=\"account-links\">");
                    result.AppendLine(Indent(linkHtml, 2));
                    result.AppendLine("  </mat-card-actions>");
                }

                result.AppendLine("</mat-card>");
                return result.ToString();
            }

            var plain = new StringBuilder();
            plain.AppendLine("<section class=\"account-page\">");
            plain.AppendLine($"  <h1>{_heading}</h1>");
            plain.AppendLine(Indent(body.ToString().TrimEnd(), 1));
            if (links.Count > 0)
            {
                plain.AppendLine("  <nav class=\"account-links\">");
                plain.AppendLine(Indent(linkHtml, 2));
                plain.AppendLine("  </nav>");
            }

            plain.AppendLine("</section>");
            return plain.ToString();
        }

        private static string PlainField(AccountField field) => $$$"""
            <label class="account-field">
              <span>{{{field.Label}}}</span>
              <input type="{{{field.InputType}}}" formControlName="{{{field.Name}}}" autocomplete="{{{field.Autocomplete}}}" />
            </label>
            @if (form.controls.{{{field.Name}}}.touched && form.controls.{{{field.Name}}}.invalid) {
              <small class="account-error">{{{field.Error}}}</small>
            }
            """;

        private static string MaterialField(AccountField field) => $$$"""
            <mat-form-field appearance="outline" class="account-field">
              <mat-label>{{{field.Label}}}</mat-label>
              <input matInput type="{{{field.InputType}}}" formControlName="{{{field.Name}}}" autocomplete="{{{field.Autocomplete}}}" />
              @if (form.controls.{{{field.Name}}}.invalid) {
                <mat-error>{{{field.Error}}}</mat-error>
              }
            </mat-form-field>
            """;

        private static string Indent(string text, int levels)
        {
            var prefix = new string(' ', levels * 2);
            return string.Join(Environment.NewLine, text.Replace("\r\n", "\n").Split('\n').Select(line => line.Length == 0 ? line : prefix + line));
        }

        public const string Style = """
            .account-page {
              max-width: 420px;
              margin: 3rem auto;
              display: flex;
              flex-direction: column;
              gap: 1rem;
            }

            form {
              display: flex;
              flex-direction: column;
              gap: 0.75rem;
            }

            .account-field {
              display: flex;
              flex-direction: column;
              gap: 0.25rem;
              width: 100%;
            }

            .account-links {
              display: flex;
              flex-wrap: wrap;
              gap: 0.75rem;
            }

            .account-error {
              color: #b3261e;
            }

            .account-success {
              color: #1f7a4d;
            }

            """;
    }

    /// <summary>The Profile region's user menu.</summary>
    public static class ProfileMenuContent
    {
        public static IEnumerable<(string Name, string ModuleSpecifier)> ComponentImports(bool material, bool showRegister)
        {
            if (showRegister)
            {
                yield return ("RouterLink", "@angular/router");
            }

            if (material)
            {
                yield return ("MatButtonModule", "@angular/material/button");
                yield return ("MatMenuModule", "@angular/material/menu");
                yield return ("MatIconModule", "@angular/material/icon");
            }
        }

        public static string Html(bool material, string registerRoute)
        {
            if (material)
            {
                var register = registerRoute is null ? string.Empty : $"\n    <a mat-button routerLink=\"{registerRoute}\">Register</a>";
                return $$$"""
                    <div class="layout-profile">
                      @if (auth.user(); as user) {
                        <button mat-button [matMenuTriggerFor]="userMenu" aria-label="User menu">
                          <mat-icon>account_circle</mat-icon>
                          {{ user.name }}
                        </button>
                        <mat-menu #userMenu="matMenu">
                          <button mat-menu-item (click)="logout()">
                            <mat-icon>logout</mat-icon>
                            <span>Sign out</span>
                          </button>
                        </mat-menu>
                      } @else {
                        <button mat-button (click)="login()">Sign in</button>{{{register}}}
                      }
                    </div>
                    """;
            }

            var plainRegister = registerRoute is null ? string.Empty : $"\n    <a routerLink=\"{registerRoute}\">Register</a>";
            return $$$"""
                <div class="layout-profile">
                  @if (auth.user(); as user) {
                    <span class="profile-name">{{ user.name }}</span>
                    <button type="button" (click)="logout()">Sign out</button>
                  } @else {
                    <button type="button" (click)="login()">Sign in</button>{{{plainRegister}}}
                  }
                </div>
                """;
        }
    }
}
