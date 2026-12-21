using Inventory_System.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory_System.ViewComponents;

public sealed class HeaderUserViewComponent : ViewComponent
{
    private readonly HeaderUserFactory _factory;

    public HeaderUserViewComponent(HeaderUserFactory factory) => _factory = factory;

    public async Task<IViewComponentResult> InvokeAsync() => View(await _factory.CreateAsync(HttpContext.User));
}
