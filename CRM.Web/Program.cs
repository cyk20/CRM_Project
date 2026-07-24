using CRM.DTO.Activity;
using CRM.DTO.Company;
using CRM.DTO.Customer;
using CRM.DTO.Opportunity;
using CRM.DTO.Product;
using CRM.DTO.Quote;
using CRM.DTO.Sale;
using CRM.DTO.SupportTicket;
using CRM.DTO.User;
using CRM.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("CrmApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5133/");
});

builder.Services.AddScoped(sp =>
    new ApiClient<CustomerReadDto, CustomerCreateDto, CustomerUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/customer"));

builder.Services.AddScoped(sp =>
    new ApiClient<OpportunityReadDto, OpportunityCreateDto, OpportunityUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/opportunity"));

builder.Services.AddScoped(sp =>
    new ApiClient<QuoteReadDto, QuoteCreateDto, QuoteUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/quote"));

builder.Services.AddScoped(sp =>
    new ApiClient<SaleReadDto, SaleCreateDto, SaleUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/sale"));

builder.Services.AddScoped(sp =>
    new ApiClient<CompanyReadDto, CompanyCreateDto, CompanyUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/company"));

builder.Services.AddScoped(sp =>
    new ApiClient<UserReadDto, UserCreateDto, UserUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/user"));

builder.Services.AddScoped(sp =>
    new ApiClient<ProductReadDto, ProductCreateDto, ProductUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/product"));

builder.Services.AddScoped(sp =>
    new ApiClient<ActivityReadDto, ActivityCreateDto, ActivityUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/activity"));

builder.Services.AddScoped(sp =>
    new ApiClient<SupportTicketReadDto, SupportTicketCreateDto, SupportTicketUpdateDto>(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient("CrmApi"), "api/supportticket"));

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
