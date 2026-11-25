# Third-party notices

PAP is licensed under the [Apache License 2.0](LICENSE). It includes or depends on the third-party components listed below, which are licensed under their own terms. The licence texts are available at the linked project sites and, for bundled client libraries, in `PAPWeb/wwwroot/lib` where provided by the project.

## Client-side libraries bundled in `PAPWeb/wwwroot/lib`

Managed via [`PAPWeb/libman.json`](PAPWeb/libman.json).

| Library | Version | Licence | Project |
|---|---|---|---|
| Bootstrap | 5.2.3 | MIT | <https://getbootstrap.com> |
| Bootstrap Icons | 1.13.1 | MIT | <https://icons.getbootstrap.com> |
| bootstrap-datepicker | 1.10.0 | Apache-2.0 | <https://github.com/uxsolutions/bootstrap-datepicker> |
| bootstrap-suggest | – | Apache-2.0 | <https://github.com/lodev09/bootstrap-suggest> |
| bootstrap-toaster | 5.1.0 | MIT | <https://github.com/PeytonRG/Bootstrap-Toaster> |
| DataTables (core, Bootstrap 5 styling) | 2.1.1 / 1.13.4 | MIT | <https://datatables.net> |
| DataTables Buttons | 2.3.6 | MIT | <https://datatables.net/extensions/buttons/> |
| DataTables DateTime | 1.4.1 | MIT | <https://datatables.net/extensions/datetime/> |
| DataTables FixedHeader | 3.3.2 | MIT | <https://datatables.net/extensions/fixedheader/> |
| DataTables Responsive | 2.4.1 | MIT | <https://datatables.net/extensions/responsive/> |
| DataTables Scroller | 2.1.1 | MIT | <https://datatables.net/extensions/scroller/> |
| DataTables plug-ins | 2.0.2 | MIT | <https://github.com/DataTables/Plugins> |
| jQuery | 3.6.3 | MIT | <https://jquery.com> |
| jQuery Validation | 1.21.0 | MIT | <https://jqueryvalidation.org> |
| jQuery Validation Unobtrusive | 4.0.0 | Apache-2.0 | <https://github.com/aspnet/jquery-validation-unobtrusive> |
| JSZip | 3.10.1 | MIT (dual-licensed MIT or GPLv3; used under MIT) | <https://stuk.github.io/jszip/> |
| Moment.js | 2.30.1 | MIT | <https://momentjs.com> |
| pdfmake | 0.2.7 | MIT | <http://pdfmake.org> |
| QRCode.js | – | MIT | <https://github.com/davidshimjs/qrcodejs> |
| Select2 | 4.1.0-rc.0 | MIT | <https://select2.org> |
| Select2 Bootstrap 5 theme | 1.3.0 | MIT | <https://github.com/apalfrey/select2-bootstrap-5-theme> |

## .NET packages (NuGet)

Runtime dependencies of `PAPWeb`, `PAPWorker`, `PAPDomain`, `PAPIntegration` and `PAPResources`:

| Package | Version | Licence |
|---|---|---|
| AutoMapper | 16.3.0 | RPL-1.5 or commercial licence (Lucky Penny Software), see note below |
| EFCore.BulkExtensions.PostgreSql | 8.1.3 | Dual licence (CODIS LLC); free community licence for use in software under a free open-source licence |
| FluentEmail.Razor | 3.0.2 | MIT |
| FluentValidation.AspNetCore | 11.3.1 | Apache-2.0 |
| FluentValidation.DependencyInjectionExtensions | 12.2.0 | Apache-2.0 |
| HtmlSanitizer | 9.2.1039 | MIT |
| Humanizer | 2.14.1 | MIT |
| MailKit / MimeKit | 4.18.1 | MIT |
| Microsoft.AspNetCore.* (Identity, Diagnostics, WebUtilities) | 8.0.x | MIT |
| Microsoft.EntityFrameworkCore.* | 9.0.x | MIT |
| Microsoft.Extensions.* | 10.0.x | MIT |
| Microsoft.Identity.Client | 4.82.1 | MIT |
| Npgsql.EntityFrameworkCore.PostgreSQL | 9.0.4 | PostgreSQL Licence |
| NuGet.Packaging / NuGet.Protocol | 7.9.0 | Apache-2.0 |
| Serilog and Serilog extensions | 4.4.0 and others | Apache-2.0 |
| Slugify.Core | 5.1.1 | MIT |
| Stateless | 5.16.0 | Apache-2.0 |
| System.DirectoryServices.Protocols, System.Formats.Asn1, System.Security.Cryptography.Pkcs, System.Text.Json | 9.0.x / 10.0.x | MIT |

Build, development and test-only packages (not part of the deployed application): AngleSharp (MIT), coverlet.collector (MIT), JunitXml.TestLogger (MIT), Microsoft.AspNetCore.Mvc.Testing (MIT), Microsoft.Build (MIT), Microsoft.NET.Test.Sdk (MIT), Microsoft.VisualStudio.Azure.Containers.Tools.Targets (Microsoft EULA), Microsoft.VisualStudio.Web.CodeGeneration.Design (MIT), Moq (BSD-3-Clause), SQLitePCLRaw.bundle_e_sqlite3 (Apache-2.0), SSH.NET (MIT), Testcontainers.PostgreSql (MIT), xunit and xunit.runner.visualstudio (Apache-2.0).

## Notes

- **AutoMapper:** versions 15.0.0 and later are licensed under the Reciprocal Public License 1.5 or, alternatively, under a commercial licence from Lucky Penny Software. Operators should check which licence applies to their use; see <https://automapper.io>.
- **DataTables:** the bundled `jquery.dataTables.js` reports version 1.10.13 in its header, while `libman.json` lists 2.1.1; both versions are MIT-licensed.

## Trademarks

GitLab and the GitLab logo are trademarks of GitLab Inc. REDCap and the REDCap logo are trademarks of Vanderbilt University. They are used only to identify the integrations with these products. PAP is not affiliated with, sponsored or endorsed by GitLab Inc. or Vanderbilt University.
