using ERPSystem.Models;
using ERPSystem_Dtos;
using ERPSystem_Services.Implementations;
using ERPSystem_Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyCon"));
});
builder.Services.AddIdentity<
    ApplicationUser,
    IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.Configure<EmailSettingDto>(
    builder.Configuration.GetSection("EmailSetting"));
builder.Services.AddScoped<IAccountService,AccountService>();
builder.Services.AddScoped<IStateService,StateService>();
builder.Services.AddScoped<ICityService,CityService>();
builder.Services.AddScoped<IQualificationService,QualificationService>();
builder.Services.AddScoped<IHobbyService, HobbyService>();
builder.Services.AddScoped<ILeadSourceService,LeadSourceService> ();
builder.Services.AddScoped<IEnquiryForsService , EnquiryForsService>();
builder.Services.AddScoped<IOragnizationDetailsService, OragnizationDetailsService>();
builder.Services.AddScoped<IBranchTypeService, BranchTypeService>();
builder.Services.AddScoped<IBrancheService, BrancheService>();
builder.Services.AddScoped<ICourseStatusService, CourseStatusService>();
builder.Services.AddScoped<IEmployeeEmailService, EmployeeEmailService>();
builder.Services.AddScoped<IExtraServices, ExtraServices>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<ITrainingCoursesService, TrainingCoursesService>();
builder.Services.AddScoped<ITrainingTopicsService, TrainingTopicsService>();
builder.Services.AddScoped<ITopicContentsService, TopicContentsService>();
builder.Services.AddScoped<IContentQuestionService, ContentQuestionService>();
builder.Services.AddScoped<ICourseTopicsService, CourseTopicsService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IStudentdetailsService, StudentdetailsService>();
builder.Services.AddScoped<IStudentQualificationsService, StudentQualificationsService> ();
builder.Services.AddScoped<IStudentRegistrationsService, StudentRegistrationsService>();
builder.Services.AddScoped<IStudentPaymentService, StudentPaymentService>   ();
builder.Services.AddScoped<IBatchServices, BatchServices>();
builder.Services.AddScoped<IBatchStudents,BatchStudentsServices>();

builder.Services.AddSession(option =>
{
    option.IdleTimeout = TimeSpan.FromMinutes(10);
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager =
        services.GetRequiredService<
            RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<
            UserManager<ApplicationUser>>();

    // Create SuperUser Role
    if (!await roleManager.RoleExistsAsync("SuperUser"))
    {
        await roleManager.CreateAsync(new IdentityRole("SuperUser"));
    }

    ApplicationUser user =await userManager.FindByEmailAsync("admin@gmail.com");

    
    if (user != null &&!await userManager.IsInRoleAsync(user,"SuperUser"))
    {
        await userManager.AddToRoleAsync(user,"SuperUser");
    }
}



if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.MapStaticAssets();
app.UseStaticFiles();
app.MapControllerRoute(
    name: "default",
    pattern: "{area:exists}/{controller=exists}/{action=Index}/{id?}");
    

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
