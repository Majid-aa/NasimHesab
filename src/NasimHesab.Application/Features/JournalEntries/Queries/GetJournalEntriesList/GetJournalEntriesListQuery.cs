using MediatR;
using NasimHesab.Application.DTOs;

namespace NasimHesab.Application.Features.JournalEntries.Queries.GetJournalEntriesList;

public class GetJournalEntriesListQuery : IRequest<IReadOnlyList<JournalEntryDto>>
{
}
