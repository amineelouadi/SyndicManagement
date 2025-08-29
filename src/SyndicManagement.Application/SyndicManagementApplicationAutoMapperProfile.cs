using AutoMapper;
using SyndicManagement.Books;

namespace SyndicManagement;

public class SyndicManagementApplicationAutoMapperProfile : Profile
{
    public SyndicManagementApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
    }
}
