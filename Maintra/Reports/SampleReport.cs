
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Collections.Generic;
using Maintra.Models;

namespace Maintra.API.Reports
{
    public class SampleReport : IDocument
    {
        private readonly List<ApplicationUser> _users;

        public SampleReport(List<ApplicationUser> users)
        {
            _users = users;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(50);

                page.Header()
                    .Text("User Report")
                    .FontSize(20)
                    .Bold();

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(); // ID
                        columns.RelativeColumn();   // Name
                        columns.RelativeColumn();   // Email
                    });

                    table.Header(header =>
                    {
                        header.Cell().Text("ID").Bold();
                        header.Cell().Text("Name").Bold();
                        header.Cell().Text("Email").Bold();
                    });

                    foreach (var user in _users)
                    {
                        table.Cell().Text(user.Id.ToString());
                        table.Cell().Text(user.UserName);
                        table.Cell().Text(user.Email );
                    }
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
            });
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
    }
}