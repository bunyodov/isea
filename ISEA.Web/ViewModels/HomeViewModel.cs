using ISEA.Application.DTOs.Events;
using ISEA.Application.DTOs.News;

namespace ISEA.Web.ViewModels;

public class HomeViewModel
{
    public List<NewsListDto> FeaturedNews { get; set; } = new();
    public List<EventListDto> UpcomingEvents { get; set; } = new();
}
